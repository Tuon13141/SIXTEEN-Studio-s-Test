using UnityEngine;
using UnityEngine.UI;

namespace AllIn1ShaderNodes
{
    /// <summary>
    /// Runtime compatibility effect for UI created with the legacy All In 1 Sprite Shader.
    /// It gives every Graphic its own material instance and animates the shader shine pass.
    /// </summary>
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public sealed class All1CreateUnifiedOutlineRemapped : MonoBehaviour
    {
        private const string CompatibilityShaderName = "AllIn1ShaderNodes/Compatibility/Sprite UI Shine";
        private static readonly int ShineLocationId = Shader.PropertyToID("_ShineLocation");
        private static readonly int ShineWidthId = Shader.PropertyToID("_ShineWidth");
        private static readonly int ShineRotateId = Shader.PropertyToID("_ShineRotate");

        // Kept so existing exported scenes and prefabs deserialize without losing data.
        [SerializeField] private int shaderTypes;
        [SerializeField] private float normalStrength = 5f;
        [SerializeField] private int normalSmoothing = 1;
        [SerializeField] private int computingNormal;

        [Header("Runtime Shine")]
        [SerializeField, Min(0.05f)] private float shineDuration = 3.2f;
        [SerializeField, Min(0f)] private float interval = 2.4f;
        [SerializeField, Range(0.01f, 1f)] private float shineWidth = 0.14f;
        [SerializeField, Range(0f, 6.2831f)] private float shineRotation = 1.06f;
        [SerializeField] private bool useUnscaledTime = true;

        private Graphic targetGraphic;
        private Material sourceMaterial;
        private Material runtimeMaterial;
        private float elapsed;

        private void OnEnable()
        {
            SetupMaterial();
            RestartEffect();
        }

        private void Update()
        {
            if (runtimeMaterial == null)
            {
                return;
            }

            float deltaTime = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            elapsed += Mathf.Max(0f, deltaTime);

            float duration = Mathf.Max(0.05f, shineDuration);
            float cycleLength = duration + Mathf.Max(0f, interval);
            float cycleTime = Mathf.Repeat(elapsed, cycleLength);
            float startLocation = -0.5f - shineWidth;
            float endLocation = 1.5f + shineWidth;
            float location = startLocation;
            float animatedWidth = shineWidth * 0.9f;
            if (cycleTime <= duration)
            {
                float progress = Mathf.Clamp01(cycleTime / duration);
                // Quintic easing gives the sweep more weight than a linear/cubic pass.
                float easedProgress = progress * progress * progress
                    * (progress * (progress * 6f - 15f) + 10f);
                float centerWeight = Mathf.Sin(progress * Mathf.PI);
                location = Mathf.Lerp(startLocation, endLocation, easedProgress);
                animatedWidth = shineWidth * Mathf.Lerp(0.9f, 1.15f, centerWeight);
            }
            runtimeMaterial.SetFloat(ShineWidthId, animatedWidth);
            runtimeMaterial.SetFloat(ShineLocationId, location);
        }

        private void OnDisable()
        {
            ReleaseMaterial();
        }

        private void OnDestroy()
        {
            ReleaseMaterial();
        }

        public void RestartEffect()
        {
            elapsed = 0f;
            if (runtimeMaterial != null)
            {
                runtimeMaterial.SetFloat(ShineLocationId, -0.5f - shineWidth);
            }
        }

        private void SetupMaterial()
        {
            if (runtimeMaterial != null)
            {
                return;
            }

            targetGraphic = GetComponent<Graphic>();
            if (targetGraphic == null)
            {
                enabled = false;
                return;
            }

            sourceMaterial = targetGraphic.material;
            if (sourceMaterial != null && sourceMaterial.HasProperty(ShineLocationId))
            {
                runtimeMaterial = new Material(sourceMaterial);
            }
            else
            {
                Shader shader = Shader.Find(CompatibilityShaderName);
                if (shader == null)
                {
                    Debug.LogWarning("All In 1 UI shine shader was not found.", this);
                    enabled = false;
                    return;
                }
                runtimeMaterial = new Material(shader);
            }

            runtimeMaterial.name = targetGraphic.gameObject.name + " (Runtime UI Shine)";
            runtimeMaterial.hideFlags = HideFlags.DontSave;
            runtimeMaterial.EnableKeyword("SHINE_ON");
            runtimeMaterial.SetFloat(ShineWidthId, shineWidth);
            runtimeMaterial.SetFloat(ShineRotateId, shineRotation);
            targetGraphic.material = runtimeMaterial;
            targetGraphic.SetMaterialDirty();
        }

        private void ReleaseMaterial()
        {
            if (runtimeMaterial == null)
            {
                return;
            }

            if (targetGraphic != null && targetGraphic.material == runtimeMaterial)
            {
                targetGraphic.material = sourceMaterial;
                targetGraphic.SetMaterialDirty();
            }

            Destroy(runtimeMaterial);
            runtimeMaterial = null;
        }
    }
}
