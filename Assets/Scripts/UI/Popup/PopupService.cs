using System;
using System.Collections;
using System.Collections.Generic;
using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.UI.Popup
{
    /// <summary>
    /// Central manager for UI popups, managing the LIFO modal stack, dimming background,
    /// transition synchronization, and prefab instantiation.
    /// </summary>
    public class PopupService : MonoBehaviour
    {
        [Serializable]
        public sealed class PopupEntry
        {
            public string key;
            public GameObject prefab;
        }

        public static PopupService Ins { get; private set; }

        [Header("Configuration")]
        [SerializeField] private PopupConfigSO _config;
        [SerializeField] private Transform popupRoot;
        [SerializeField] private GameObject bgShadow;
        [SerializeField] private List<PopupEntry> popupPrefabs = new List<PopupEntry>();

        private CanvasGroup _bgShadowCanvasGroup;
        private Coroutine _shadowFadeRoutine;
        private readonly Stack<PopupBase> _stack = new Stack<PopupBase>();

        private bool _isTransitioning;
        private string _pendingPopupKey;
        private object _pendingPopupData;
        private string _loadingPopupKey;

        public PopupConfigSO Config => _config;
        public bool IsCloseAll { get; private set; }
        public bool IsTransitioning => _isTransitioning;
        public PopupBase Current => _stack.Count > 0 ? _stack.Peek() : null;

        public bool IsPopupOpen(string popupKey)
        {
            if (string.IsNullOrEmpty(popupKey)) return false;

            foreach (PopupBase popup in _stack)
            {
                if (popup != null && popup.PopupId == popupKey)
                {
                    return true;
                }
            }

            return _loadingPopupKey == popupKey || _pendingPopupKey == popupKey;
        }

        private void Awake()
        {
            if (Ins != null && Ins != this)
            {
                Destroy(gameObject);
                return;
            }

            Ins = this;

            if (popupRoot == null)
            {
                popupRoot = transform;
            }

            if (bgShadow != null)
            {
                _bgShadowCanvasGroup = bgShadow.GetComponent<CanvasGroup>();
                if (_bgShadowCanvasGroup == null)
                {
                    _bgShadowCanvasGroup = bgShadow.AddComponent<CanvasGroup>();
                }

                _bgShadowCanvasGroup.alpha = 0f;
                _bgShadowCanvasGroup.interactable = false;
                _bgShadowCanvasGroup.blocksRaycasts = false;
                bgShadow.SetActive(false);
            }
        }

        public void Show(string popupKey, object data = null)
        {
            if (string.IsNullOrEmpty(popupKey) || IsPopupOpen(popupKey))
            {
                return;
            }

            if (_isTransitioning || !string.IsNullOrEmpty(_loadingPopupKey))
            {
                _pendingPopupKey = popupKey;
                _pendingPopupData = data;
                return;
            }

            _isTransitioning = true;
            StartCoroutine(ShowRoutine(popupKey, data));
        }

        public void CloseTop()
        {
            if (!_isTransitioning && Current != null)
            {
                _isTransitioning = true;
                StartCoroutine(CloseTopRoutine());
            }
        }

        public void Close(PopupBase popup)
        {
            if (popup != null && popup == Current)
            {
                CloseTop();
            }
        }

        public void CloseAll()
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                StartCoroutine(CloseAllRoutine(true));
            }
        }

        public void CloseAllAndClearPending()
        {
            ClearPending();
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                StartCoroutine(CloseAllRoutine(false));
            }
        }

        private IEnumerator ShowRoutine(string popupKey, object data)
        {
            _isTransitioning = true;
            _loadingPopupKey = popupKey;
            GameObject instance = null;

            PopupEntry entry = popupPrefabs.Find(item => item != null && item.key == popupKey && item.prefab != null);
            if (entry != null)
            {
                instance = Instantiate(entry.prefab, popupRoot, false);
            }
            else
            {
                // Fallback to Resources
                GameObject resourcePrefab = Resources.Load<GameObject>("Popups/" + popupKey) ??
                                            Resources.Load<GameObject>(popupKey);
                if (resourcePrefab != null)
                {
                    instance = Instantiate(resourcePrefab, popupRoot, false);
                }
                else
                {
                    Debug.LogError($"[PopupService] Cannot find popup prefab for '{popupKey}'. Add it to popupPrefabs or place in Resources/Popups/.");
                }
            }

            _loadingPopupKey = null;

            if (instance == null)
            {
                _isTransitioning = false;
                TryShowPending();
                yield break;
            }

            PopupBase popup = instance.GetComponent<PopupBase>();
            if (popup == null)
            {
                Debug.LogError($"[PopupService] Prefab '{popupKey}' has no PopupBase component.", instance);
                Destroy(instance);
                _isTransitioning = false;
                TryShowPending();
                yield break;
            }

            PopupBase previous = Current;
            if (previous != null)
            {
                previous.CoveredInternal();
            }

            popup.InitializeInternal(this, popupKey);
            _stack.Push(popup);

            // Notify user data tracker
            UserDataService.MarkPopupShown(popupKey);

            UpdateBgShadow();
            yield return popup.OpenInternal(data);

            _isTransitioning = false;
            TryShowPending();
        }

        private IEnumerator CloseTopRoutine()
        {
            _isTransitioning = true;
            PopupBase top = Current;
            if (top != null)
            {
                yield return top.CloseInternal();
                if (_stack.Count > 0 && _stack.Peek() == top)
                {
                    _stack.Pop();
                }

                if (top.gameObject != null)
                {
                    Destroy(top.gameObject);
                }
            }

            RevealPreviousIfAny();
            UpdateBgShadow();
            _isTransitioning = false;
            TryShowPending();
        }

        private IEnumerator CloseAllRoutine(bool showPendingAfterClose)
        {
            _isTransitioning = true;
            IsCloseAll = true;

            while (_stack.Count > 0)
            {
                PopupBase top = _stack.Pop();
                if (top == null) continue;

                yield return top.CloseInternal();
                if (top.gameObject != null)
                {
                    Destroy(top.gameObject);
                }
            }

            UpdateBgShadow();
            IsCloseAll = false;
            _isTransitioning = false;

            if (showPendingAfterClose)
            {
                TryShowPending();
            }
            else
            {
                ClearPending();
            }
        }

        private void RevealPreviousIfAny()
        {
            PopupBase previous = Current;
            if (previous != null)
            {
                previous.RevealedInternal();
            }
        }

        public void FadeBgShadow(float alpha, float duration = 0.3f)
        {
            if (_bgShadowCanvasGroup == null) return;

            float targetAlpha = Mathf.Clamp01(alpha);

            if (_shadowFadeRoutine != null)
            {
                StopCoroutine(_shadowFadeRoutine);
            }

            if (targetAlpha > 0f && bgShadow != null)
            {
                bgShadow.SetActive(true);
                bgShadow.transform.SetAsFirstSibling();
                _bgShadowCanvasGroup.blocksRaycasts = true;
            }

            _shadowFadeRoutine = StartCoroutine(FadeBgShadowRoutine(targetAlpha, duration));
        }

        private void UpdateBgShadow()
        {
            while (_stack.Count > 0 && _stack.Peek() == null)
            {
                _stack.Pop();
            }

            bool visible = _stack.Count > 0 && _stack.Peek() != null;
            if (bgShadow == null || _bgShadowCanvasGroup == null) return;

            if (!visible)
            {
                if (_shadowFadeRoutine != null)
                {
                    StopCoroutine(_shadowFadeRoutine);
                    _shadowFadeRoutine = null;
                }
                _bgShadowCanvasGroup.alpha = 0f;
                _bgShadowCanvasGroup.interactable = false;
                _bgShadowCanvasGroup.blocksRaycasts = false;
                bgShadow.SetActive(false);
                return;
            }

            bgShadow.SetActive(true);
            bgShadow.transform.SetAsFirstSibling();
            _bgShadowCanvasGroup.interactable = false;
            _bgShadowCanvasGroup.blocksRaycasts = true;
            FadeBgShadow(1f);
        }

        private void TryShowPending()
        {
            if (_isTransitioning || string.IsNullOrEmpty(_pendingPopupKey)) return;

            string key = _pendingPopupKey;
            object data = _pendingPopupData;
            ClearPending();
            Show(key, data);
        }

        public void ClearPending()
        {
            _pendingPopupKey = null;
            _pendingPopupData = null;
        }

        private void OnDestroy()
        {
            if (Ins == this)
            {
                Ins = null;
            }
        }

        private IEnumerator FadeBgShadowRoutine(float targetAlpha, float duration)
        {
            float startAlpha = _bgShadowCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _bgShadowCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, duration <= 0f ? 1f : elapsed / duration);
                yield return null;
            }

            _bgShadowCanvasGroup.alpha = targetAlpha;
            _shadowFadeRoutine = null;

            if (targetAlpha <= 0f && bgShadow != null)
            {
                _bgShadowCanvasGroup.blocksRaycasts = false;
                bgShadow.SetActive(false);
            }
        }
    }
}
