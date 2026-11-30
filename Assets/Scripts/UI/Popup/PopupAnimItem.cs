using System;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.UI.Popup
{
    /// <summary>
    /// Configuration for individual animated items inside a popup.
    /// </summary>
    [Serializable]
    public class PopupAnimItem
    {
        public RectTransform rect;
        public float atTime;
    }
}
