using UnityEngine;
using UnityEngine.UI;

public class JoinGroupFacebookButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _notiPlusCoin;

    private const string FacebookGroupUrl = "https://www.facebook.com/groups/1315328486773494?locale=vi_VN";

    private void Start()
    {
        if (_button == null) _button = GetComponent<Button>();
        if (_button != null) _button.onClick.AddListener(OnClickJoin);
        if (_notiPlusCoin != null) _notiPlusCoin.SetActive(false);
    }

    private void OnClickJoin()
    {
        if (_button != null && _button.GetComponent<CommandButton>() == null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        Application.OpenURL(FacebookGroupUrl);
    }
}
