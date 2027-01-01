using UnityEngine;

public class FireplaceLightFlicker : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float minIntensity = 2.4f;
    [SerializeField] private float maxIntensity = 3.8f;
    [SerializeField] private float flickerSpeed = 6.5f;
    [SerializeField] private float positionJitter = 0.015f;
    [SerializeField] private Color coolFireColor = new Color(1f, 0.36f, 0.08f);
    [SerializeField] private Color warmFireColor = new Color(1f, 0.56f, 0.18f);

    private Vector3 baseLocalPosition;
    private float seedA;
    private float seedB;
    private float seedPos;

    private void Awake()
    {
        baseLocalPosition = transform.localPosition;
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        seedA = Random.Range(0f, 100f);
        seedB = seedA + 37.3f;
        seedPos = seedA + 71.9f;
    }

    private void Update()
    {
        if (targetLight == null)
            return;

        float t = Time.time * flickerSpeed;
        float slowWave = Mathf.PerlinNoise(seedA, t * 0.45f);
        float fastWave = Mathf.PerlinNoise(seedB, t);
        float n = Mathf.Clamp01(slowWave * 0.65f + fastWave * 0.35f);

        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);
        targetLight.color = Color.Lerp(coolFireColor, warmFireColor, n);

        float nx = (Mathf.PerlinNoise(seedPos, t * 0.55f) - 0.5f) * 2f;
        float ny = (Mathf.PerlinNoise(seedPos + 13.7f, t * 0.65f) - 0.5f) * 2f;
        float nz = (Mathf.PerlinNoise(seedPos + 29.1f, t * 0.50f) - 0.5f) * 2f;
        transform.localPosition = baseLocalPosition + new Vector3(nx, ny, nz) * positionJitter;
    }
}
