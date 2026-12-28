using System.Collections;
using UnityEngine;

public class CabinetDoorController : MonoBehaviour
{
    [Header("Pivot & Angles")]
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngle = 145.78f;
    [SerializeField] private float closedAngle = 0f;
    [SerializeField] private float closeDuration = 2.2f;
    [SerializeField] private AnimationCurve closeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip closeClip;
    [SerializeField] private float closeVolume = 0.45f;

    private Vector3 baseEulerXZ;
    private bool isClosed;
    private bool isAnimating;

    public bool IsClosed => isClosed;
    public bool IsAnimating => isAnimating;

    private void Awake()
    {
        if (doorPivot == null)
        {
            Transform found = transform.Find("pCylinder6");
            doorPivot = found != null ? found : transform;
        }

        Vector3 e = doorPivot.localEulerAngles;
        baseEulerXZ = new Vector3(e.x, 0f, e.z);
        doorPivot.localRotation = Quaternion.Euler(baseEulerXZ.x, openAngle, baseEulerXZ.z);
    }

    public IEnumerator CloseDoorRoutine()
    {
        if (isClosed || isAnimating || doorPivot == null)
            yield break;

        isAnimating = true;

        if (audioSource != null && closeClip != null)
            audioSource.PlayOneShot(closeClip, closeVolume);

        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, closeDuration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);
            float curved = closeCurve != null && closeCurve.length > 0
                ? closeCurve.Evaluate(t)
                : t;

            float angle = Mathf.Lerp(openAngle, closedAngle, curved);
            doorPivot.localRotation = Quaternion.Euler(baseEulerXZ.x, angle, baseEulerXZ.z);

            yield return null;
        }

        doorPivot.localRotation = Quaternion.Euler(baseEulerXZ.x, closedAngle, baseEulerXZ.z);
        isClosed = true;
        isAnimating = false;
    }
}
