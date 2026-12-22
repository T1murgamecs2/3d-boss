using UnityEngine;

[RequireComponent(typeof(ParticleSystem), typeof(ParticleSystemRenderer))]
public class FullMagicParticleSetup : MonoBehaviour
{
    [Header("Насыщенный фиолетовый цвет")]
    [SerializeField] private Color primaryViolet = new Color(0.68f, 0.12f, 1.0f, 1f);
    [SerializeField] private Color secondaryViolet = new Color(0.88f, 0.25f, 1.0f, 1f);

    [Header("Размер, плотность и количество")]
    [SerializeField] private float emissionRate = 55f;
    [SerializeField] private float minSize = 0.22f;
    [SerializeField] private float maxSize = 0.45f;
    [SerializeField] private float spawnRadius = 1.25f;
    [SerializeField] private float upwardDrift = 0.28f;
    [SerializeField] private float swirlStrength = 0.42f;
    [SerializeField] private int maxParticles = 240;

    private Texture2D _violetTexture;
    private Material _violetMaterial;

    private void Awake()
    {
        ApplyFullSetup();
    }

    private void Start()
    {
        ApplyFullSetup();
    }

    [ContextMenu("Apply Full Magic Setup Now")]
    public void ApplyFullSetup()
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        ParticleSystemRenderer renderer = GetComponent<ParticleSystemRenderer>();

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (_violetTexture != null) Destroy(_violetTexture);
        if (_violetMaterial != null) Destroy(_violetMaterial);

        // Плотный фиолетовый шар с мягким краем, чтобы не растворялся в воздухе
        _violetTexture = CreateBoldVioletOrbTexture(128, primaryViolet);

        Shader shader = Shader.Find("Sprites/Default")
                      ?? Shader.Find("Universal Render Pipeline/Particles/Unlit")
                      ?? Shader.Find("Particles/Standard Unlit");

        _violetMaterial = new Material(shader)
        {
            name = "Runtime_BoldVioletParticle_Mat"
        };

        if (_violetMaterial.HasProperty("_MainTex"))
            _violetMaterial.SetTexture("_MainTex", _violetTexture);
        if (_violetMaterial.HasProperty("_BaseMap"))
            _violetMaterial.SetTexture("_BaseMap", _violetTexture);
        if (_violetMaterial.HasProperty("_Color"))
            _violetMaterial.SetColor("_Color", Color.white);
        if (_violetMaterial.HasProperty("_BaseColor"))
            _violetMaterial.SetColor("_BaseColor", Color.white);

        renderer.sharedMaterial = _violetMaterial;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortMode = ParticleSystemSortMode.Distance;

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.maxParticles = maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.12f, 0.35f);
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);

        Color c1 = new Color(Mathf.Clamp01(primaryViolet.r), Mathf.Clamp01(primaryViolet.g), Mathf.Clamp01(primaryViolet.b), 1f);
        Color c2 = new Color(Mathf.Clamp01(secondaryViolet.r), Mathf.Clamp01(secondaryViolet.g), Mathf.Clamp01(secondaryViolet.b), 1f);

        ParticleSystem.MinMaxGradient startCol = new ParticleSystem.MinMaxGradient(c1, c2);
        startCol.mode = ParticleSystemGradientMode.RandomColor;
        main.startColor = startCol;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = emissionRate;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spawnRadius;
        shape.radiusThickness = 0.55f;

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
        vel.y = new ParticleSystem.MinMaxCurve(upwardDrift * 0.6f, upwardDrift * 1.3f);
        vel.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0.0f, 0.0f),
            new Keyframe(0.2f, 1.0f),
            new Keyframe(0.85f, 0.95f),
            new Keyframe(1.0f, 0.0f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.0f, 0.0f),
                new GradientAlphaKey(1.0f, 0.15f),
                new GradientAlphaKey(1.0f, 0.8f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        colorOverLifetime.color = grad;

        var noise = ps.noise;
        noise.enabled = true;
        noise.separateAxes = false;
        noise.strength = swirlStrength;
        noise.frequency = 0.65f;
        noise.scrollSpeed = 0.35f;
        noise.damping = true;
        noise.octaveCount = 2;

        ps.Play();
    }

    private Texture2D CreateBoldVioletOrbTexture(int size, Color tint)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "ProceduralBoldVioletTex",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        float half = (size - 1) * 0.5f;
        float r = Mathf.Clamp01(tint.r);
        float g = Mathf.Clamp01(tint.g);
        float b = Mathf.Clamp01(tint.b);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                // Чёткое плотное ядро + плавный спад к краю, без превращения в прозрачную пыль
                float alpha = Mathf.Clamp01(1f - Mathf.Pow(dist, 1.8f));
                tex.SetPixel(x, y, new Color(r, g, b, alpha));
            }
        }

        tex.Apply();
        return tex;
    }

    private void OnDestroy()
    {
        if (_violetTexture != null) Destroy(_violetTexture);
        if (_violetMaterial != null) Destroy(_violetMaterial);
    }
}