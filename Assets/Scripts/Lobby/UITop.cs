using UnityEngine;

public class UITop : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector2 initialAnchoredPosition;
    private bool isInitialized;

    private void Awake() => Initialize();

    private void Initialize()
    {
        if (isInitialized) return;
        rectTransform = transform as RectTransform;
        if (rectTransform != null) initialAnchoredPosition = rectTransform.anchoredPosition;
        isInitialized = true;
    }

    public void SetActiveState(bool active, bool animate = true)
    {
        Initialize();
        if (gameObject != null) gameObject.SetActive(active);
    }
}
