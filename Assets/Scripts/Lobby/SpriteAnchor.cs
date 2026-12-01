using UnityEngine;

public class SpriteAnchor : MonoBehaviour
{
    public enum AnchorPoint
    {
        TopLeft = 0, TopCenter = 1, TopRight = 2,
        MiddleLeft = 3, Center = 4, MiddleRight = 5,
        BottomLeft = 6, BottomCenter = 7, BottomRight = 8
    }

    public SpriteRenderer parentSprite;
    public AnchorPoint anchor;
    public Vector2 offset;
    public bool stretchWidth;
    public bool stretchHeight;
    public Vector2 sizePadding;
    public bool isAutoUpdate;
}
