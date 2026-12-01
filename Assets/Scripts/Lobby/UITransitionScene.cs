using UnityEngine;

public class UITransitionScene : MonoBehaviour
{
    public static UITransitionScene Ins { get; private set; }

    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (Ins != null && Ins != this)
        {
            Destroy(gameObject);
            return;
        }
        Ins = this;
        gameObject.SetActive(false);
    }

    public void ForceHide()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Ins == this) Ins = null;
    }
}
