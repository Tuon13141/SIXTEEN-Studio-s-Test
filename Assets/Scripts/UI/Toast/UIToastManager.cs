using UnityEngine;

namespace SixteenStudio.SDKIntegration.UI.Toast
{
    /// <summary>
    /// Global manager for toast notifications and waiting indicators.
    /// </summary>
    public class UIToastManager : MonoBehaviour
    {
        public static UIToastManager Ins { get; private set; }

        [SerializeField] private UIToastElement _toastElement;
        [SerializeField] private Transform _parentToast;

        private UIToastElement _waitingToast;

        private void Awake()
        {
            if (Ins != null && Ins != this)
            {
                Destroy(gameObject);
                return;
            }

            Ins = this;

            if (_parentToast == null)
            {
                _parentToast = transform;
            }
        }

        public void ShowToast(string content)
        {
            if (string.IsNullOrEmpty(content)) return;

            if (_toastElement == null || _parentToast == null)
            {
                Debug.Log($"[Toast] {content}");
                return;
            }

            UIToastElement toast = Instantiate(_toastElement, _parentToast, false);
            toast.gameObject.SetActive(true);
            toast.InitContent(content);
        }

        public void SetWaiting(bool waiting)
        {
            if (!waiting)
            {
                if (_waitingToast != null)
                {
                    _waitingToast.HideWaiting();
                    _waitingToast = null;
                }
                return;
            }

            if (_waitingToast != null)
            {
                _waitingToast.ShowWaiting();
                return;
            }

            if (_toastElement == null || _parentToast == null) return;

            _waitingToast = Instantiate(_toastElement, _parentToast, false);
            _waitingToast.gameObject.SetActive(true);
            _waitingToast.ShowWaiting();
        }

        private void OnDestroy()
        {
            if (_waitingToast != null)
            {
                _waitingToast.HideWaiting();
                _waitingToast = null;
            }

            if (Ins == this)
            {
                Ins = null;
            }
        }
    }
}
