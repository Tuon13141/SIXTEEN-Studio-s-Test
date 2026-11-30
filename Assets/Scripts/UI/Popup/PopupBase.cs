using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.UI.Popup
{
    /// <summary>
    /// Base class for all managed dialogs and popups in the UI system.
    /// Manages presentation lifecycle (Open, Close, Cover, Reveal), content scaling,
    /// bubble/jelly DOTween animations, and input raycast blocking.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class PopupBase : MonoBehaviour
    {
        public enum BubbleStyle
        {
            SimpleOutBack = 0,
            ASMRJelly = 1
        }

        [Header("Components")]
        [SerializeField] protected Button closeButton;
        [SerializeField] private Image _shadow;
        [SerializeField] private RectTransform _content;
        [SerializeField] private CanvasGroup _canvasGroup;

        [Header("Animation Settings")]
        [SerializeField] protected bool _isUseAnim = true;
        [SerializeField] protected PopupAnimItem[] _animItems;

        [Header("Bubble Animation Settings")]
        [SerializeField] protected bool _isBubbleAnim;
        [SerializeField] protected BubbleStyle _bubbleStyle;
        [SerializeField] protected PopupConfigSO _bubbleConfig;
        [SerializeField] protected float _bubbleDuration = 0.25f;
        [SerializeField] protected float _bubbleCloseDuration = 0.2f;
        [SerializeField] protected float _bubbleStaggerDelay = 0.05f;
        [SerializeField] protected float _bubbleOvershoot = 1.15f;
        [SerializeField] protected RectTransform[] _bubbleItems;

        private bool _initialized;
        private Tween _contentTween;
        private Coroutine _bubbleItemsCoroutine;

        public PopupService PopupService { get; private set; }
        public string PopupId { get; private set; }
        protected CanvasGroup CanvasGroup => _canvasGroup;

        public bool BlocksGameplayInput => isActiveAndEnabled &&
                                           gameObject.activeInHierarchy &&
                                           _canvasGroup != null &&
                                           _canvasGroup.blocksRaycasts &&
                                           _canvasGroup.alpha > 0.001f;

        protected virtual void OnEnable()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.interactable = true;
                _canvasGroup.blocksRaycasts = true;
            }
        }

        internal void InitializeInternal(PopupService popupService, string popupId)
        {
            PopupService = popupService;
            PopupId = popupId;

            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            if (_content == null)
            {
                Transform contentTransform = transform.Find("Content");
                _content = contentTransform as RectTransform;
                if (_content == null)
                {
                    _content = transform as RectTransform;
                }
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(RequestClose);
                closeButton.onClick.AddListener(RequestClose);
            }

            ApplyShadowFromConfig();

            if (!_initialized)
            {
                _initialized = true;
                OnInitialized();
            }
        }

        internal IEnumerator OpenInternal(object data)
        {
            gameObject.SetActive(true);
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = true;
            }

            OnOpen(data);

            PopupConfigSO config = ResolvePopupConfig();
            bool animate = _isUseAnim || _isBubbleAnim || (config != null && config.isBubbleAnim);
            bool animateItems = _isBubbleAnim && _bubbleItems != null && _bubbleItems.Length > 0;

            if (_bubbleItemsCoroutine != null)
            {
                StopCoroutine(_bubbleItemsCoroutine);
                _bubbleItemsCoroutine = null;
            }

            if (animateItems)
            {
                PrepareBubbleItems();
            }

            if (animate && _content != null)
            {
                float duration = _bubbleDuration > 0f ? _bubbleDuration : (config != null ? config.openDuration : 0.25f);
                float fromScale = config != null && config.openFromScale > 0f ? config.openFromScale : 0.8f;
                _content.localScale = Vector3.one * fromScale;

                if (_contentTween != null && _contentTween.IsActive())
                {
                    _contentTween.Kill();
                }

                _contentTween = _content.DOScale(Vector3.one, Mathf.Max(0.01f, duration))
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true);
            }

            if (animateItems)
            {
                _bubbleItemsCoroutine = StartCoroutine(AnimateBubbleItemsRoutine());
            }

            if (_contentTween != null && _contentTween.IsActive())
            {
                yield return _contentTween.WaitForCompletion();
            }

            if (_bubbleItemsCoroutine != null)
            {
                yield return _bubbleItemsCoroutine;
                _bubbleItemsCoroutine = null;
            }

            if (_canvasGroup != null)
            {
                _canvasGroup.interactable = true;
            }
        }

        internal IEnumerator CloseInternal()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }

            PopupConfigSO config = ResolvePopupConfig();
            bool animate = _isUseAnim || _isBubbleAnim || (config != null && config.isBubbleAnim);

            if (animate && _content != null)
            {
                float duration = _bubbleCloseDuration > 0f ? _bubbleCloseDuration : (config != null ? config.closeDuration : 0.2f);
                float toScale = config != null && config.closeToScale > 0f ? config.closeToScale : 0.8f;

                if (_contentTween != null && _contentTween.IsActive())
                {
                    _contentTween.Kill();
                }

                _contentTween = _content.DOScale(Vector3.one * toScale, Mathf.Max(0.01f, duration))
                    .SetEase(Ease.InBack)
                    .SetUpdate(true);

                yield return _contentTween.WaitForCompletion();
            }

            OnClose();
        }

        internal void CoveredInternal()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            OnCovered();
        }

        internal void RevealedInternal()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
                _canvasGroup.interactable = true;
                _canvasGroup.blocksRaycasts = true;
            }
            OnRevealed();
        }

        public virtual void RequestClose()
        {
            if (PopupService != null)
            {
                PopupService.Close(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        protected void OpenPopup(string popupId, object data = null)
        {
            if (PopupService != null)
            {
                PopupService.Show(popupId, data);
            }
        }

        protected virtual void OnInitialized() { }
        protected virtual void OnOpen(object data) { }
        protected virtual void OnClose() { }
        protected virtual void OnCovered() { }
        protected virtual void OnRevealed() { }

        protected virtual void OnDestroy()
        {
            if (_bubbleItemsCoroutine != null)
            {
                StopCoroutine(_bubbleItemsCoroutine);
                _bubbleItemsCoroutine = null;
            }

            if (_bubbleItems != null)
            {
                for (int i = 0; i < _bubbleItems.Length; i++)
                {
                    if (_bubbleItems[i] != null)
                    {
                        _bubbleItems[i].DOKill();
                    }
                }
            }

            if (_contentTween != null && _contentTween.IsActive())
            {
                _contentTween.Kill();
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(RequestClose);
            }
        }

        private IEnumerator AnimateBubbleItemsRoutine()
        {
            if (_bubbleItems == null) yield break;

            for (int i = 0; i < _bubbleItems.Length; i++)
            {
                RectTransform item = _bubbleItems[i];
                if (item == null) continue;

                float duration = Mathf.Max(0.01f, _bubbleDuration * 0.6f);
                if (_bubbleStyle == BubbleStyle.ASMRJelly)
                {
                    CreateJellyTween(item, duration, Mathf.Max(1f, _bubbleOvershoot), 1, 0.45f);
                }
                else
                {
                    item.DOScale(Vector3.one, duration)
                        .SetEase(Ease.OutBack, Mathf.Max(1f, _bubbleOvershoot))
                        .SetUpdate(true);
                }

                if (_bubbleStaggerDelay > 0f)
                {
                    yield return new WaitForSecondsRealtime(_bubbleStaggerDelay);
                }
            }
        }

        private void PrepareBubbleItems()
        {
            if (_bubbleItems == null) return;
            for (int i = 0; i < _bubbleItems.Length; i++)
            {
                RectTransform item = _bubbleItems[i];
                if (item == null) continue;
                item.DOKill();
                item.localScale = Vector3.zero;
            }
        }

        private Tween CreateJellyTween(Transform target, float duration, float bounciness, int bounces, float damping, float delay = 0f)
        {
            if (target == null) return null;
            target.DOKill();
            target.localScale = Vector3.zero;
            return target.DOScale(Vector3.one, Mathf.Max(0.01f, duration))
                .SetDelay(Mathf.Max(0f, delay))
                .SetEase(Ease.OutElastic, Mathf.Max(0.01f, bounciness), Mathf.Max(0.01f, damping))
                .SetUpdate(true);
        }

        private void ApplyShadowFromConfig()
        {
            if (_shadow == null) return;
            PopupConfigSO config = ResolvePopupConfig();
            Color color = _shadow.color;
            color.a = config != null ? Mathf.Clamp01(config.shadowAlphaValue / 255f) : color.a;
            _shadow.color = color;
        }

        private PopupConfigSO ResolvePopupConfig()
        {
            if (_bubbleConfig != null) return _bubbleConfig;
            if (PopupService != null && PopupService.Config != null) return PopupService.Config;
            return Resources.Load<PopupConfigSO>("PopupConfig");
        }
    }
}
