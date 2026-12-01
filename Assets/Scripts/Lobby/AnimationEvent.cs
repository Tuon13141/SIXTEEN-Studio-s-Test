using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationEvent : MonoBehaviour
{
    [SerializeField] private GameObject[] objectsToActivate;

    public void PlayAudioSingle(string param) { }
    public void PlayAudioOverlap(string param) { }
    public void PlayAudioOverlap3D(string param) { }
    public void OnActivateObjects(int isActivate)
    {
        if (objectsToActivate == null) return;
        bool active = isActivate != 0;
        for (int i = 0; i < objectsToActivate.Length; i++)
        {
            if (objectsToActivate[i] != null) objectsToActivate[i].SetActive(active);
        }
    }
}
