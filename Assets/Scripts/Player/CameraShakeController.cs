using System.Collections;
using UnityEngine;

public class CameraShakeController : MonoBehaviour
{
    [Header("Default Shake Settings")]
    [SerializeField] private float defaultDuration = 2.4f;
    [SerializeField] private float defaultPositionIntensity = 0.022f;
    [SerializeField] private float defaultRotationIntensity = 1.6f;
    [SerializeField] private float defaultFrequency = 18f;
    [SerializeField] private AnimationCurve intensityCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 4f),
        new Keyframe(0.20f, 1f, 0f, 0f),
        new Keyframe(0.65f, 0.85f, -0.4f, -0.8f),
        new Keyframe(1f, 0f, -2.5f, 0f)
    );

    private Vector3 baseLocalPosition;
    private Quaternion baseLocalRotation;
    private Vector3 externalPositionOffset = Vector3.zero;
    private Quaternion externalRotationOffset = Quaternion.identity;
    private Coroutine shakeRoutine;
    private bool baseCaptured;

    private void Awake()
    {
        CaptureBaseTransform();
    }

    private void CaptureBaseTransform()
    {
        baseLocalPosition = transform.localPosition;
        baseLocalRotation = transform.localRotation;
        baseCaptured = true;
    }

    public void SetExternalOffset(Vector3 posOffset, Quaternion rotOffset)
    {
        if (!baseCaptured)
            CaptureBaseTransform();

        externalPositionOffset = posOffset;
        externalRotationOffset = rotOffset;

        if (shakeRoutine == null)
        {
            transform.localPosition = baseLocalPosition + externalPositionOffset;
            transform.localRotation = baseLocalRotation * externalRotationOffset;
        }
    }

    public void ClearExternalOffset()
    {
        externalPositionOffset = Vector3.zero;
        externalRotationOffset = Quaternion.identity;
    }

    public void PlayShake()
    {
        PlayShake(defaultDuration, defaultPositionIntensity, defaultRotationIntensity, defaultFrequency);
    }

    public void PlayShake(float duration, float posIntensity, float rotIntensity, float frequency)
    {
        if (!baseCaptured)
            CaptureBaseTransform();

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeRoutine(duration, posIntensity, rotIntensity, frequency));
    }

    public void StartContinuousShake(float posIntensity, float rotIntensity, float frequency, float rampInDuration = 0.35f)
    {
        if (!baseCaptured)
            CaptureBaseTransform();

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ContinuousShakeRoutine(posIntensity, rotIntensity, frequency, rampInDuration));
    }

    public void StopShake()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        ClearExternalOffset();

        if (baseCaptured)
        {
            transform.localPosition = baseLocalPosition;
            transform.localRotation = baseLocalRotation;
        }
    }

    private void ApplyComposedTransform(Vector3 shakePosOffset, float pitch, float roll)
    {
        transform.localPosition = baseLocalPosition + externalPositionOffset + shakePosOffset;
        transform.localRotation = baseLocalRotation * externalRotationOffset * Quaternion.Euler(pitch, 0f, roll);
    }

    private IEnumerator ShakeRoutine(float duration, float posIntensity, float rotIntensity, float frequency)
    {
        float seedX = Random.Range(0f, 100f);
        float seedY = seedX + 19.3f;
        float seedZ = seedX + 41.7f;
        float seedPitch = seedX + 63.1f;
        float seedRoll = seedX + 87.9f;

        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / safeDuration);
            float weight = intensityCurve != null && intensityCurve.length > 0
                ? Mathf.Max(0f, intensityCurve.Evaluate(normalizedTime))
                : (1f - normalizedTime);

            float t = elapsed * frequency;

            float ox = (Mathf.PerlinNoise(seedX, t) - 0.5f) * 2f;
            float oy = (Mathf.PerlinNoise(seedY, t) - 0.5f) * 2f;
            float oz = (Mathf.PerlinNoise(seedZ, t) - 0.5f) * 2f;
            Vector3 posOffset = new Vector3(ox, oy, oz) * (posIntensity * weight);

            float pitch = (Mathf.PerlinNoise(seedPitch, t) - 0.5f) * 2f * (rotIntensity * weight);
            float roll = (Mathf.PerlinNoise(seedRoll, t) - 0.5f) * 2f * (rotIntensity * weight);

            ApplyComposedTransform(posOffset, pitch, roll);

            yield return null;
        }

        transform.localPosition = baseLocalPosition + externalPositionOffset;
        transform.localRotation = baseLocalRotation * externalRotationOffset;
        shakeRoutine = null;
    }

    private IEnumerator ContinuousShakeRoutine(float posIntensity, float rotIntensity, float frequency, float rampInDuration)
    {
        float seedX = Random.Range(0f, 100f);
        float seedY = seedX + 19.3f;
        float seedZ = seedX + 41.7f;
        float seedPitch = seedX + 63.1f;
        float seedRoll = seedX + 87.9f;

        float elapsed = 0f;

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float weight = rampInDuration <= 0.001f
                ? 1f
                : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / rampInDuration));

            float t = elapsed * frequency;

            float ox = (Mathf.PerlinNoise(seedX, t) - 0.5f) * 2f;
            float oy = (Mathf.PerlinNoise(seedY, t) - 0.5f) * 2f;
            float oz = (Mathf.PerlinNoise(seedZ, t) - 0.5f) * 2f;
            Vector3 posOffset = new Vector3(ox, oy, oz) * (posIntensity * weight);

            float pitch = (Mathf.PerlinNoise(seedPitch, t) - 0.5f) * 2f * (rotIntensity * weight);
            float roll = (Mathf.PerlinNoise(seedRoll, t) - 0.5f) * 2f * (rotIntensity * weight);

            ApplyComposedTransform(posOffset, pitch, roll);

            yield return null;
        }
    }

    private void OnDisable()
    {
        StopShake();
    }
}
