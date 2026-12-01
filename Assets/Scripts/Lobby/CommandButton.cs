using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class CommandButton : MonoBehaviour, IPointerDownHandler
{
    public enum ClickMode
    {
        Default = 0,
        OneShot = 1,
        Cooldown = 2
    }

    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private RectTransform buttonTarget;
    [SerializeField] private RectTransform iconTarget;

    [Header("Behavior")]
    [SerializeField] private ClickMode clickMode;
    [SerializeField] private float reenableDelay = 0.2f;
    [SerializeField] private bool resetStateOnEnable = true;

    [Header("Press Animation (Local Override)")]
    [SerializeField] private bool useLocalPressOverride;
    [SerializeField, Range(0.5f, 1f)] private float buttonPressedScale = 0.92f;
    [SerializeField, Range(0.5f, 1f)] private float iconPressedScale = 0.9f;
    [SerializeField] private float pressDuration = 0.06f;
    [SerializeField] private float releaseDuration = 0.1f;
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private AnimationCurve pressCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private AnimationCurve releaseCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private bool _isPlaySound = true;

    private Vector3 _buttonBaseScale = Vector3.one;
    private Vector3 _iconBaseScale = Vector3.one;
    private Coroutine _bounceRoutine;
    private Coroutine _cooldownRoutine;
    private bool _clickedOnce;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (buttonTarget == null) buttonTarget = transform as RectTransform;
        CaptureBaseScale();
    }

    private void OnEnable()
    {
        if (button == null) button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
            button.onClick.AddListener(OnClicked);
        }
        if (resetStateOnEnable) ResetCommandState();
    }

    private void OnDisable()
    {
        if (button != null) button.onClick.RemoveListener(OnClicked);
        StopAllCoroutines();
        _bounceRoutine = null;
        _cooldownRoutine = null;
        if (buttonTarget != null) buttonTarget.localScale = _buttonBaseScale;
        if (iconTarget != null) iconTarget.localScale = _iconBaseScale;
    }

    public void ResetCommandState()
    {
        _clickedOnce = false;
        if (button != null) button.interactable = true;
    }

    public void CaptureBaseScale()
    {
        if (buttonTarget != null)
        {
            _buttonBaseScale = buttonTarget.localScale == Vector3.zero ? Vector3.one : buttonTarget.localScale;
        }
        if (iconTarget != null)
        {
            _iconBaseScale = iconTarget.localScale == Vector3.zero ? Vector3.one : iconTarget.localScale;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        PlayPressAnimation();
    }

    private void OnClicked()
    {
        if (clickMode == ClickMode.OneShot)
        {
            if (_clickedOnce) return;
            _clickedOnce = true;
            if (button != null) button.interactable = false;
        }
        else if (clickMode == ClickMode.Cooldown && reenableDelay > 0f && gameObject.activeInHierarchy)
        {
            if (_cooldownRoutine != null) StopCoroutine(_cooldownRoutine);
            _cooldownRoutine = StartCoroutine(CoCooldown());
        }

        if (_isPlaySound)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySound(TypeSound.ClickButton);
            }
        }
        GameHaptics.PlayPreset(HapticPreset.ButtonClick);
    }

    private void PlayPressAnimation()
    {
        if (!gameObject.activeInHierarchy) return;
        if (_bounceRoutine != null) StopCoroutine(_bounceRoutine);
        _bounceRoutine = StartCoroutine(CoBounce());
    }

    private IEnumerator CoBounce()
    {
        float bScale = useLocalPressOverride ? buttonPressedScale : 0.92f;
        float iScale = useLocalPressOverride ? iconPressedScale : 0.9f;
        float pDur = Mathf.Max(0.01f, pressDuration);
        float rDur = Mathf.Max(0.01f, releaseDuration);

        Vector3 bDown = _buttonBaseScale * bScale;
        Vector3 iDown = _iconBaseScale * iScale;

        yield return CoScale(_buttonBaseScale, bDown, _iconBaseScale, iDown, pDur, pressCurve);
        yield return CoScale(bDown, _buttonBaseScale, iDown, _iconBaseScale, rDur, releaseCurve);
        _bounceRoutine = null;
    }

    private IEnumerator CoScale(Vector3 bFrom, Vector3 bTo, Vector3 iFrom, Vector3 iTo, float dur, AnimationCurve curve)
    {
        float elapsed = 0f;
        while (elapsed < dur)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dur);
            float eval = curve != null && curve.length > 0 ? curve.Evaluate(t) : t;
            if (buttonTarget != null) buttonTarget.localScale = Vector3.LerpUnclamped(bFrom, bTo, eval);
            if (iconTarget != null) iconTarget.localScale = Vector3.LerpUnclamped(iFrom, iTo, eval);
            yield return null;
        }
        if (buttonTarget != null) buttonTarget.localScale = bTo;
        if (iconTarget != null) iconTarget.localScale = iTo;
    }

    private IEnumerator CoCooldown()
    {
        if (button != null) button.interactable = false;
        yield return new WaitForSecondsRealtime(reenableDelay);
        if (button != null) button.interactable = true;
        _cooldownRoutine = null;
    }
}
