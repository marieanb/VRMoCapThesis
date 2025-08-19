using UnityEngine;
using System.Collections;

public class BeatPulse : MonoBehaviour
{
    public float pulseScale = 1.5f;
    public float pulseDuration = 0.1f;

    public void Pulse()
    {
        StartCoroutine(PulseVisual());
    }

    private IEnumerator PulseVisual()
    {
        Vector3 originalScale = transform.localScale;
        transform.localScale = originalScale * pulseScale;
        yield return new WaitForSeconds(pulseDuration);
        transform.localScale = originalScale;
    }
}
