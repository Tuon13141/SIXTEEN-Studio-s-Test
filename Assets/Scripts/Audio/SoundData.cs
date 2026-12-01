using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SoundEntry
{
    public TypeSound type;
    public AudioClip clip;
}

[CreateAssetMenu(menuName = "Block Merge/SoundData", fileName = "SoundData")]
public class SoundData : ScriptableObject
{
    [SerializeField] private List<SoundEntry> _soundEntries = new List<SoundEntry>();
    private Dictionary<TypeSound, AudioClip> _soundsData;

    public Dictionary<TypeSound, AudioClip> SoundsData
    {
        get
        {
            EnsureCache();
            return _soundsData;
        }
    }

    private void OnEnable()
    {
        EnsureCache();
    }

    private void EnsureCache()
    {
        if (_soundsData == null)
        {
            _soundsData = new Dictionary<TypeSound, AudioClip>();
            if (_soundEntries != null)
            {
                for (int i = 0; i < _soundEntries.Count; i++)
                {
                    _soundsData[_soundEntries[i].type] = _soundEntries[i].clip;
                }
            }
            RepairMissingGameplaySounds();
        }
    }

    public bool TryGetClip(TypeSound type, out AudioClip clip)
    {
        EnsureCache();
        return _soundsData.TryGetValue(type, out clip) && clip != null;
    }

    private void RepairMissingGameplaySounds()
    {
        if (_soundsData == null) _soundsData = new Dictionary<TypeSound, AudioClip>();
        AssignAliasIfMissing(TypeSound.Unlock_Freeze, TypeSound.Booster_Froze);
        AssignAliasIfMissing(TypeSound.LevelStart_Whoosh, TypeSound.Shine);
        AssignAliasIfMissing(TypeSound.LevelStart_Settle, TypeSound.Match_block_done1);
    }

    private bool AssignAliasIfMissing(TypeSound destination, TypeSound source)
    {
        if (_soundsData.TryGetValue(destination, out AudioClip current) && current != null) return false;
        if (!_soundsData.TryGetValue(source, out AudioClip fallback) || fallback == null) return false;
        _soundsData[destination] = fallback;
        return true;
    }
}
