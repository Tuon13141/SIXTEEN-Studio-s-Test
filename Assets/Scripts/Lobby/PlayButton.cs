using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Image _bgBase;
    [SerializeField] private Image _bgPlay;
    [SerializeField] private Image _textPlay;
    [SerializeField] private TextMeshProUGUI _desc;
    [SerializeField] private GameObject desc;
    [SerializeField] private RectTransform rectBGBase;
    [SerializeField] private DataPlayButtonTexture _playButtonTexture;

    private void Start()
    {
        if (_playButtonTexture != null)
        {
            DataPlayButton normal = _playButtonTexture.GetDataPlayButton(Difficulty.Normal);
            if (normal != null)
            {
                if (_bgBase != null && normal.BaseButton != null) _bgBase.sprite = normal.BaseButton;
                if (_bgPlay != null && normal.SpriteButton != null) _bgPlay.sprite = normal.SpriteButton;
                if (_textPlay != null && normal.TextPlay != null) _textPlay.sprite = normal.TextPlay;
                if (desc != null) desc.SetActive(!string.IsNullOrEmpty(normal.description));
                if (_desc != null) _desc.text = normal.description ?? string.Empty;
            }
        }
        if (_playButton == null) _playButton = GetComponent<Button>();
        if (_playButton != null)
        {
            _playButton.onClick.RemoveListener(OnClick);
            _playButton.onClick.AddListener(OnClick);
        }
    }

    private void OnClick()
    {
        Debug.Log($"[PlayButton] Clicked! Current Selected Level: {GameData.SelectedLevel}. Gameplay scene is not ported yet.");
    }

    private void OnDestroy()
    {
        if (_playButton != null) _playButton.onClick.RemoveListener(OnClick);
    }
}
