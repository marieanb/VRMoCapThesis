using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeatSparkSpecial : MonoBehaviour
{
    public AudioSource audioSource;               // Shared audio source
    public string csvFileName = "drum";        // Filename in Resources (without .csv)
    public float sparkDuration = 0.2f;            // Flash duration
    public Color sparkColor = Color.cyan;         // Flash color
    public List<int> beatIndices;                 // Which beats this spark should respond to

    private List<float> beatTimestamps;
    private Renderer sparkRenderer;
    private Color originalColor;
    private int nextBeatIndex = 0;

    void Awake()
    {
        TextAsset csv = Resources.Load<TextAsset>(csvFileName);
        beatTimestamps = ParseCsv(csv);
    }

    void Start()
    {
        sparkRenderer = GetComponent<Renderer>();
        originalColor = sparkRenderer.material.color;
    }

    void Update()
    {
        if (!audioSource.isPlaying || beatTimestamps == null || nextBeatIndex >= beatTimestamps.Count)
            return;

        float currentTime = audioSource.time;

        // Skip irrelevant beats
        while (nextBeatIndex < beatTimestamps.Count && currentTime >= beatTimestamps[nextBeatIndex])
        {
            if (beatIndices.Contains(nextBeatIndex))
            {
                StartCoroutine(Spark());
            }

            nextBeatIndex++;
        }
    }

    IEnumerator Spark()
    {
        sparkRenderer.material.color = sparkColor;
        yield return new WaitForSeconds(sparkDuration);
        sparkRenderer.material.color = originalColor;
    }

    private List<float> ParseCsv(TextAsset csvFile)
    {
        var timestamps = new List<float>();
        if (csvFile == null) return timestamps;

        string[] lines = csvFile.text.Split('\n');
        for (int i = 1; i < lines.Length; i++) // skip header
        {
            if (float.TryParse(lines[i].Trim(), out float t))
                timestamps.Add(t);
        }

        return timestamps;
    }
}
