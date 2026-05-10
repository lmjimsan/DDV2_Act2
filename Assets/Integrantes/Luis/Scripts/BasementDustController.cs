using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class BasementDustController : MonoBehaviour
{
    [Header("Emission")]
    [Min(0f)] public float baseEmissionRate = 35f;
    [Min(0f)] public float maxExtraEmissionFromLights = 80f;
    [Min(0.1f)] public float maxLightDistance = 12f;
    [Min(0f)] public float distanceFalloff = 1.5f;

    [Header("Light Influence")]
    public Light[] influencingLights;

    [Header("Optional Visual Boost")]
    public bool boostStartColorWithLight = true;
    [ColorUsage(false, true)] public Color darkDustColor = new Color(0.5f, 0.5f, 0.5f, 0.07f);
    [ColorUsage(false, true)] public Color litDustColor = new Color(0.62f, 0.62f, 0.62f, 0.16f);

    [Header("Renderer Safety")]
    public bool autoFixRenderer = true;
    public Material dustMaterialOverride;
    public bool forceNeutralUnlitMaterial = true;

    private ParticleSystem _ps;
    private ParticleSystem.EmissionModule _emission;
    private ParticleSystem.MainModule _main;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
        _emission = _ps.emission;
        _main = _ps.main;

        if (autoFixRenderer)
        {
            EnsureRendererSetup();
        }
    }

    private void OnEnable()
    {
        ApplyEmission(baseEmissionRate);
    }

    private void Update()
    {
        float normalizedLight = ComputeLightFactor();
        float emissionRate = baseEmissionRate + normalizedLight * maxExtraEmissionFromLights;
        ApplyEmission(emissionRate);

        if (boostStartColorWithLight)
        {
            _main.startColor = Color.Lerp(darkDustColor, litDustColor, normalizedLight);
        }
    }

    private void ApplyEmission(float rate)
    {
        _emission.rateOverTime = new ParticleSystem.MinMaxCurve(rate);
    }

    private float ComputeLightFactor()
    {
        if (influencingLights == null || influencingLights.Length == 0)
            return 0f;

        float total = 0f;
        Vector3 p = transform.position;

        for (int i = 0; i < influencingLights.Length; i++)
        {
            Light l = influencingLights[i];
            if (l == null || !l.enabled || l.intensity <= 0f)
                continue;

            float dist = Vector3.Distance(p, l.transform.position);
            if (dist > maxLightDistance)
                continue;

            float proximity = 1f - Mathf.Clamp01(dist / maxLightDistance);
            float weighted = (l.intensity * proximity) / (1f + dist * distanceFalloff);
            total += weighted;
        }

        // Convert to a stable 0..1 factor so it behaves nicely with different light intensities.
        return Mathf.Clamp01(total);
    }

    private void EnsureRendererSetup()
    {
        var psRenderer = GetComponent<ParticleSystemRenderer>();
        if (psRenderer == null)
            return;

        psRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        psRenderer.maxParticleSize = 0.03f;

        if (dustMaterialOverride != null)
        {
            psRenderer.sharedMaterial = dustMaterialOverride;
            return;
        }

        bool hasValidUnlitMaterial = false;
        if (psRenderer.sharedMaterial != null && psRenderer.sharedMaterial.shader != null)
        {
            string shaderName = psRenderer.sharedMaterial.shader.name;
            hasValidUnlitMaterial = shaderName.Contains("Unlit");
        }

        if (hasValidUnlitMaterial && !forceNeutralUnlitMaterial)
            return;

        Shader shader =
            Shader.Find("Universal Render Pipeline/Particles/Unlit") ??
            Shader.Find("Particles/Standard Unlit") ??
            Shader.Find("Legacy Shaders/Particles/Alpha Blended");

        if (shader == null)
            return;

        Material autoMaterial = new Material(shader);
        autoMaterial.name = "Auto_DustParticleMaterial";
        Color neutral = new Color(0.55f, 0.55f, 0.55f, 0.18f);

        if (autoMaterial.HasProperty("_BaseColor"))
            autoMaterial.SetColor("_BaseColor", neutral);
        if (autoMaterial.HasProperty("_Color"))
            autoMaterial.SetColor("_Color", neutral);

        psRenderer.sharedMaterial = autoMaterial;
    }

    [ContextMenu("Apply Recommended Dust Particle Settings")]
    private void ApplyRecommendedSettings()
    {
        if (_ps == null)
        {
            _ps = GetComponent<ParticleSystem>();
            _emission = _ps.emission;
            _main = _ps.main;
        }

        _main.loop = true;
        _main.playOnAwake = true;
        _main.simulationSpace = ParticleSystemSimulationSpace.World;
        _main.scalingMode = ParticleSystemScalingMode.Shape;
        _main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 14f);
        _main.startSpeed = new ParticleSystem.MinMaxCurve(0.01f, 0.06f);
        _main.startSize = new ParticleSystem.MinMaxCurve(0.006f, 0.02f);
        _main.gravityModifier = 0f;
        _main.maxParticles = 1200;

        _emission.enabled = true;
        _emission.rateOverTime = new ParticleSystem.MinMaxCurve(baseEmissionRate);

        var shape = _ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(8f, 4f, 8f);

        var noise = _ps.noise;
        noise.enabled = true;
        noise.strength = 0.05f;
        noise.frequency = 0.2f;
        noise.scrollSpeed = 0.03f;

        EnsureRendererSetup();

        var colorOverLifetime = _ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.52f, 0.52f, 0.52f), 0f),
                new GradientColorKey(new Color(0.6f, 0.6f, 0.6f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.16f, 0.12f),
                new GradientAlphaKey(0.16f, 0.85f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = g;
    }
}
