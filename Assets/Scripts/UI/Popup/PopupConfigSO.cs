using UnityEngine;

namespace SixteenStudio.SDKIntegration.UI.Popup
{
    [CreateAssetMenu(fileName = "PopupConfig", menuName = "Sixteen Studio/UI/Popup Config")]
    public class PopupConfigSO : ScriptableObject
    {
        [Header("Shadow / Dimmer")]
        [Range(0, 255)]
        public int shadowAlphaValue = 180;

        [Header("Popup Scale Animation")]
        [Range(0.1f, 1f)]
        public float openFromScale = 0.8f;
        public float openDuration = 0.25f;
        public AnimationCurve openCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Range(0.1f, 1f)]
        public float closeToScale = 0.8f;
        public float closeDuration = 0.2f;
        public AnimationCurve closeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public bool popupUseUnscaledTime = true;

        [Header("Button Press Feedback")]
        [Range(0.5f, 1f)]
        public float buttonPressedScale = 0.92f;
        [Range(0.5f, 1f)]
        public float iconPressedScale = 0.95f;
        public float pressDuration = 0.08f;
        public float releaseDuration = 0.1f;
        public bool useUnscaledTime = true;

        [Header("Bubble / Jelly Animation Settings")]
        public bool isBubbleAnim = false;
        public PopupBase.BubbleStyle bubbleStyle = PopupBase.BubbleStyle.SimpleOutBack;
        public float bubbleDuration = 0.35f;
        public float bubbleCloseDuration = 0.2f;
        public float bubbleStaggerDelay = 0.05f;

        [Range(0.05f, 0.6f)]
        public float bubbleBounciness = 0.2f;
        [Range(1f, 6f)]
        public int bubbleBounces = 2;
        [Range(0.1f, 0.9f)]
        public float bubbleDamping = 0.45f;
        public float bubbleOvershoot = 1.15f;
    }
}
