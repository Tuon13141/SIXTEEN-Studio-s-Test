using System.Collections.Generic;
using UnityEngine;

public class TabLobbyManager : MonoBehaviour
{
    public enum AlignmentType { Left, Middle, Right }
    public float spacing;
    [SerializeField] private AlignmentType alignment = AlignmentType.Middle;

    private void Start() => ApplyLayout();
    public void RebuildLayout() => ApplyLayout();

    private void ApplyLayout()
    {
        Canvas.ForceUpdateCanvases();
        RectTransform[] children = GetActiveChildren();
        if (children.Length == 0) return;

        RectTransform container = transform as RectTransform;
        if (container == null) return;

        float cursor = CalculateStartX(CalculateTotalWidth(children));
        for (int i = 0; i < children.Length; i++)
        {
            RectTransform child = children[i];
            float width = child.rect.width;
            float pivotPosition = cursor + width * child.pivot.x;
            float anchorCenter = (child.anchorMin.x + child.anchorMax.x) * 0.5f;
            float anchorReference = Mathf.Lerp(container.rect.xMin, container.rect.xMax, anchorCenter);

            Vector2 position = child.anchoredPosition;
            position.x = pivotPosition - anchorReference;
            child.anchoredPosition = position;

            cursor += width;
            if (i < children.Length - 1) cursor += spacing;
        }
    }

    private RectTransform[] GetActiveChildren()
    {
        List<RectTransform> list = new List<RectTransform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            RectTransform child = transform.GetChild(i) as RectTransform;
            if (child != null && child.gameObject.activeSelf) list.Add(child);
        }
        return list.ToArray();
    }

    private float CalculateTotalWidth(RectTransform[] children)
    {
        float total = 0f;
        for (int i = 0; i < children.Length; i++) total += children[i].rect.width;
        if (children.Length > 1) total += spacing * (children.Length - 1);
        return total;
    }

    private float CalculateStartX(float totalWidth)
    {
        RectTransform container = transform as RectTransform;
        if (container == null) return 0f;
        switch (alignment)
        {
            case AlignmentType.Left: return container.rect.xMin;
            case AlignmentType.Right: return container.rect.xMax - totalWidth;
            default: return container.rect.center.x - totalWidth * 0.5f;
        }
    }
}
