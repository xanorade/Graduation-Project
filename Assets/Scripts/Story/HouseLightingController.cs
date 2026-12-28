using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseLightingController : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField] private List<Light> houseLights = new List<Light>();

    [Header("Red Mode Settings")]
    [SerializeField] private Color redLightColor = Color.red;
    [SerializeField] private float redColorTemperature = 1500f;
    [SerializeField] private float redIntensityMultiplier = 1f;

    [ColorUsage(true, true)]
    [SerializeField] private Color redEmissionColor = new Color(1.4f, 0.04f, 0.04f, 1f);

    [Header("Flicker Settings")]
    [SerializeField] private float flickerDuration = 0.85f;

    private struct OriginalLightState
    {
        public Light light;
        public Color color;
        public float intensity;
        public bool useColorTemperature;
        public float colorTemperature;
    }

    private struct RuntimeEmissiveEntry
    {
        public Material runtimeMaterial;
        public Color originalEmission;
    }

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private readonly List<OriginalLightState> lightStates = new List<OriginalLightState>();
    private readonly List<RuntimeEmissiveEntry> emissiveEntries = new List<RuntimeEmissiveEntry>();

    private bool isInitialized;
    private Coroutine flickerCoroutine;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (isInitialized)
            return;

        isInitialized = true;

        GameObject mapRoot = GameObject.Find("map (1)");

        if (houseLights == null)
            houseLights = new List<Light>();

        if (houseLights.Count == 0 && mapRoot != null)
        {
            Light[] foundLights = mapRoot.GetComponentsInChildren<Light>(true);
            foreach (Light l in foundLights)
            {
                if (l != null && l.type == LightType.Point)
                    houseLights.Add(l);
            }
        }

        lightStates.Clear();
        foreach (Light l in houseLights)
        {
            if (l == null)
                continue;

            lightStates.Add(new OriginalLightState
            {
                light = l,
                color = l.color,
                intensity = l.intensity,
                useColorTemperature = l.useColorTemperature,
                colorTemperature = l.colorTemperature
            });
        }

        emissiveEntries.Clear();
        Renderer[] renderers = mapRoot != null
            ? mapRoot.GetComponentsInChildren<Renderer>(true)
            : FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        Dictionary<Material, Material> materialCopies = new Dictionary<Material, Material>();

        foreach (Renderer r in renderers)
        {
            if (r == null)
                continue;

            Material[] mats = r.sharedMaterials;
            bool modified = false;

            for (int i = 0; i < mats.Length; i++)
            {
                Material shared = mats[i];
                if (shared == null)
                    continue;

                if (materialCopies.TryGetValue(shared, out Material existingCopy))
                {
                    mats[i] = existingCopy;
                    modified = true;
                    continue;
                }

                if (!IsTargetEmissiveMaterial(shared))
                    continue;

                Material runtimeCopy = new Material(shared);
                runtimeCopy.name = shared.name + " (Runtime Copy)";
                runtimeCopy.EnableKeyword("_EMISSION");

                Color originalEmission = runtimeCopy.HasProperty(EmissionColorId)
                    ? runtimeCopy.GetColor(EmissionColorId)
                    : Color.black;

                materialCopies[shared] = runtimeCopy;
                emissiveEntries.Add(new RuntimeEmissiveEntry
                {
                    runtimeMaterial = runtimeCopy,
                    originalEmission = originalEmission
                });

                mats[i] = runtimeCopy;
                modified = true;
            }

            if (modified)
            {
                r.sharedMaterials = mats;
            }
        }
    }

    private bool IsTargetEmissiveMaterial(Material mat)
    {
        if (!mat.HasProperty(EmissionColorId))
            return false;

        string matName = mat.name;
        return matName == "Emissive" || matName == "Lamp 1";
    }

    public void SetRedMode(bool active, bool withFlicker = false)
    {
        EnsureInitialized();

        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
            flickerCoroutine = null;
        }

        if (!active)
        {
            ApplyOriginalState();
            return;
        }

        if (!withFlicker)
        {
            ApplyRedState();
            return;
        }

        flickerCoroutine = StartCoroutine(FlickerToRedRoutine());
    }

    private IEnumerator FlickerToRedRoutine()
    {
        float elapsed = 0f;
        int step = 0;

        while (elapsed < flickerDuration)
        {
            // Alternate irregularly between blackout, brief normal flash, and red flash.
            int pattern = step % 4;
            if (pattern == 0 || pattern == 2)
            {
                ApplyOffState();
            }
            else if (pattern == 1 && elapsed < flickerDuration * 0.55f)
            {
                ApplyOriginalState();
            }
            else
            {
                ApplyRedState();
            }

            float wait = Random.Range(0.04f, 0.11f);
            if (elapsed + wait > flickerDuration)
                wait = Mathf.Max(0f, flickerDuration - elapsed);

            elapsed += wait;
            step++;

            if (wait > 0f)
                yield return new WaitForSeconds(wait);
        }

        ApplyRedState();
        flickerCoroutine = null;
    }

    private void ApplyOriginalState()
    {
        foreach (OriginalLightState state in lightStates)
        {
            if (state.light == null)
                continue;

            state.light.color = state.color;
            state.light.useColorTemperature = state.useColorTemperature;
            state.light.colorTemperature = state.colorTemperature;
            state.light.intensity = state.intensity;
        }

        foreach (RuntimeEmissiveEntry entry in emissiveEntries)
        {
            if (entry.runtimeMaterial == null)
                continue;

            entry.runtimeMaterial.SetColor(EmissionColorId, entry.originalEmission);
        }
    }

    private void ApplyOffState()
    {
        foreach (OriginalLightState state in lightStates)
        {
            if (state.light == null)
                continue;

            state.light.intensity = 0f;
        }

        foreach (RuntimeEmissiveEntry entry in emissiveEntries)
        {
            if (entry.runtimeMaterial == null)
                continue;

            entry.runtimeMaterial.SetColor(EmissionColorId, Color.black);
        }
    }

    private void ApplyRedState()
    {
        foreach (OriginalLightState state in lightStates)
        {
            if (state.light == null)
                continue;

            state.light.color = redLightColor;
            state.light.useColorTemperature = true;
            state.light.colorTemperature = redColorTemperature;
            state.light.intensity = state.intensity * redIntensityMultiplier;
        }

        foreach (RuntimeEmissiveEntry entry in emissiveEntries)
        {
            if (entry.runtimeMaterial == null)
                continue;

            entry.runtimeMaterial.EnableKeyword("_EMISSION");
            entry.runtimeMaterial.SetColor(EmissionColorId, redEmissionColor);
        }
    }

    private void OnDestroy()
    {
        foreach (RuntimeEmissiveEntry entry in emissiveEntries)
        {
            if (entry.runtimeMaterial != null)
            {
                Destroy(entry.runtimeMaterial);
            }
        }

        emissiveEntries.Clear();
    }
}
