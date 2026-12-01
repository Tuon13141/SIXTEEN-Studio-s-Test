using System;
using System.Collections.Generic;
using UnityEngine;

public enum Difficulty
{
    Normal = 0,
    Hard = 1,
    SuperHard = 2
}

[Serializable]
public class DataPlayButton
{
    public Difficulty Difficulty;
    public Sprite BaseButton;
    public Sprite SpriteButton;
    public Sprite TextPlay;
    public string description;
}

[CreateAssetMenu(fileName = "DataPlayButton", menuName = "Data/DataPlayButton")]
public class DataPlayButtonTexture : ScriptableObject
{
    public List<DataPlayButton> dataPlayButtons = new List<DataPlayButton>();

    public DataPlayButton GetDataPlayButton(Difficulty difficulty)
    {
        if (dataPlayButtons == null) return null;
        DataPlayButton normal = null;
        for (int i = 0; i < dataPlayButtons.Count; i++)
        {
            DataPlayButton data = dataPlayButtons[i];
            if (data == null) continue;
            if (data.Difficulty == difficulty) return data;
            if (data.Difficulty == Difficulty.Normal) normal = data;
        }
        return normal;
    }
}
