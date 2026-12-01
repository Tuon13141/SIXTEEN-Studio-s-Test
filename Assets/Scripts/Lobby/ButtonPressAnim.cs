using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPressAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private const float PressedScale = 0.92f;
    private const float NormalScale = 1f;
    private const float TweenDuration = 0.08f;

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(PressedScale, TweenDuration).SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(NormalScale, TweenDuration).SetUpdate(true);
    }

    private void OnDestroy() => transform.DOKill();
}
