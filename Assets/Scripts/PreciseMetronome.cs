using System.Collections.Generic;
using UnityEngine;

public class PreciseMetronome : MonoBehaviour
{
    public AudioClip tickClip;
    public AudioSource audioSource;
    public float bpm = 120f;

    private float interval;
    public List<float> beatTimestamps = new List<float>();

    void Start()
    {
        interval = 60f / bpm;
        InvokeRepeating(nameof(PlayTick), 1f, interval); // start after 1s
    }

    void PlayTick()
    {
        audioSource.PlayOneShot(tickClip);
        beatTimestamps.Add(Time.time);
        // Debug.Log("Tick at: " + Time.time);
    }
}
