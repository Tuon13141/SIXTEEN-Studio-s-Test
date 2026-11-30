using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.UI.Toast
{
    /// <summary>
    /// Individual toast notification element supporting text display,
    /// waiting indicators, and entrance/exit fade animations.
    /// </summary>
    public class UIToastElement : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _content;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private GameObject _waitingIndicator;

        private void Awake()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            if (_waitingIndicator != null)
            {
                _waitingIndicator.SetActive(false);
            }
        }

        public void InitContent(string content)
        {
            if (_waitingIndicator != null)
            {
                _waitingIndicator.SetActive(false);
            }

            SetContentVisible(true);
            if (_content != null)
            {
                _content.text = content ?? string.Empty;
            }

            PlayAnimation();
        }

        public void ShowWaiting()
        {
            transform.DOKill();
            if (_canvasGroup != null)
            {
                _canvasGroup.DOKill();
                _canvasGroup.alpha = 1f;
            }

            transform.localScale = Vector3.one;
            SetContentVisible(false);

            if (_waitingIndicator != null)
            {
                _waitingIndicator.SetActive(true);
            }
        }

        public void HideWaiting()
        {
            if (_waitingIndicator != null)
            {
                _waitingIndicator.SetActive(false);
            }

            Destroy(gameObject);
        }

        private void SetContentVisible(bool visible)
        {
            if (_content == null) return;
            Transform contentRoot = _content.transform.parent;
            if (contentRoot != null && contentRoot != transform)
            {
                contentRoot.gameObject.SetActive(visible);
            }
        }

        private void PlayAnimation()
        {
            transform.DOKill();
            if (_canvasGroup != null)
            {
                _canvasGroup.DOKill();
                _canvasGroup.alpha = 0f;
            }

            transform.localScale = Vector3.one * 0.85f;
            Sequence sequence = DOTween.Sequence().SetUpdate(true);

            if (_canvasGroup != null)
            {
                sequence.Join(_canvasGroup.DOFade(1f, 0.15f));
            }

            sequence.Join(transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
            sequence.AppendInterval(1.5f);

            if (_canvasGroup != null)
            {
                sequence.Append(_canvasGroup.DOFade(0f, 0.25f));
            }

            sequence.OnComplete(() =>
            {
                if (this != null && gameObject != null)
                {
                    Destroy(gameObject);
                }
            });
        }

        private void OnDestroy()
        {
            if (_waitingIndicator != null)
            {
                _waitingIndicator.SetActive(false);
            }

            transform.DOKill();
            if (_canvasGroup != null)
            {
                _canvasGroup.DOKill();
            }
        }
    }
}
