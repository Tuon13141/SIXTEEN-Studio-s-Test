using SixteenStudio.SDKIntegration.UI.Popup;
using Spine.Unity;
using UnityEngine;

public class PopupStarterPack : PopupBase
{
    [SerializeField] private SkeletonGraphic _skeleton;
    [SerializeField] private string _animSpawn;
    [SerializeField] private string _animIdle;

    protected override void OnOpen(object data)
    {
        if (_skeleton != null && _skeleton.AnimationState != null && !string.IsNullOrEmpty(_animIdle))
        {
            _skeleton.AnimationState.SetAnimation(0, _animIdle, true);
        }
    }
}
