using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeatPulsator : MonoBehaviour
{
    public List<float> beatTimestamps;
    public float pulseScale = 1.5f;
    public float pulseDuration = 0.2f;
    public AudioSource audioSource;

    private Vector3 originalScale;
    private int nextBeatIndex = 0;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (!audioSource.isPlaying) return;
        if (nextBeatIndex >= beatTimestamps.Count) return;

        if (audioSource.time >= beatTimestamps[nextBeatIndex])
        {
            StartCoroutine(Pulse());
            nextBeatIndex++;
        }
    }

    IEnumerator Pulse()
    {
        Vector3 targetScale = originalScale * pulseScale;
        float t = 0f;

        // Scale up
        while (t < pulseDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t / pulseDuration);
            t += Time.deltaTime;
            yield return null;
        }

        // Scale down
        t = 0f;
        while (t < pulseDuration)
        {
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t / pulseDuration);
            t += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
    }
}
