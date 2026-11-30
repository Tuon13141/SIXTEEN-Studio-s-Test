using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.UI
{
    [DisallowMultipleComponent]
    public class CollapsibleCard : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button headerButton;
        [SerializeField] private GameObject contentArea;
        [SerializeField] private TextMeshProUGUI toggleIndicatorText;

        [Header("Initial State")]
        [SerializeField] private bool startExpanded = true;

        public bool IsExpanded { get; private set; } = true;

        private void Awake()
        {
            if (headerButton != null)
            {
                headerButton.onClick.AddListener(Toggle);
            }

            SetExpanded(startExpanded);
        }

        private void OnDestroy()
        {
            if (headerButton != null)
            {
                headerButton.onClick.RemoveListener(Toggle);
            }
        }

        public void Toggle()
        {
            SetExpanded(!IsExpanded);
        }

        public void SetExpanded(bool expand)
        {
            IsExpanded = expand;

            if (contentArea != null)
            {
                contentArea.SetActive(expand);
            }

            if (toggleIndicatorText != null)
            {
                toggleIndicatorText.text = expand ? "[-]" : "[+]";
            }

            // Request layout recalculation on card and container
            var cardRect = transform as RectTransform;
            if (cardRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(cardRect);
            }

            if (transform.parent != null && transform.parent is RectTransform parentRect)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
            }
        }
    }
}
