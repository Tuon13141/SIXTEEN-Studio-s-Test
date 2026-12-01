using System;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UILevelNew : MonoBehaviour
{
    [SerializeField] private SkeletonGraphic _skeleton;
    [SerializeField] private Text level;

    private void Awake() => RefreshLevel();
    private void OnEnable()
    {
        GameData.LevelChanged -= RefreshLevel;
        GameData.LevelChanged += RefreshLevel;
        RefreshLevel();
    }
    private void OnDisable() => GameData.LevelChanged -= RefreshLevel;

    private void RefreshLevel()
    {
        if (level != null) level.text = GameData.SelectedLevel.ToString();
    }

    private void OnDestroy() => GameData.LevelChanged -= RefreshLevel;
}
