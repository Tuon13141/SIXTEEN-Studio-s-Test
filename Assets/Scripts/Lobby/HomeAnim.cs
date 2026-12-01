using Spine.Unity;
using UnityEngine;

public class HomeAnim : MonoBehaviour
{
    public SkeletonGraphic skeletonGraphic;
    public string spawnAnimName;
    public string idle1AnimName;
    public string idle2AnimName;

    private void Start()
    {
        if (skeletonGraphic == null) skeletonGraphic = GetComponent<SkeletonGraphic>();
        if (skeletonGraphic != null && skeletonGraphic.AnimationState != null)
        {
            if (!string.IsNullOrEmpty(idle1AnimName))
            {
                skeletonGraphic.AnimationState.SetAnimation(0, idle1AnimName, true);
            }
        }
    }
}
