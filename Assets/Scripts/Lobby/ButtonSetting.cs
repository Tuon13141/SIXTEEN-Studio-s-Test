using SixteenStudio.SDKIntegration.UI.Popup;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSetting : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Start()
    {
        if (_button == null) _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClick);
            _button.onClick.AddListener(OnClick);
        }
    }

    private void OnClick()
    {
        if (PopupService.Ins != null) PopupService.Ins.Show(PopupIds.PopupSetting);
    }

    private void OnDestroy()
    {
        if (_button != null) _button.onClick.RemoveListener(OnClick);
    }
}
