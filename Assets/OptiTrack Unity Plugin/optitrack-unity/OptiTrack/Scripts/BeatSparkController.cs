using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeatSparkController : MonoBehaviour
{
    public AudioSource audioSource;               
    public float sparkDuration = 0.1f;           
    public Color sparkColor = Color.yellow;       

    private List<float> beatTimestamps;           
    private Renderer sparkRenderer;
    private Color originalColor;
    private int nextBeatIndex = 0;

    void Awake()
    {
       
        TextAsset kickCsv = Resources.Load<TextAsset>("kick1");
        beatTimestamps = ParseCsv(kickCsv);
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

        if (audioSource.time >= beatTimestamps[nextBeatIndex])
        {
            StartCoroutine(Spark());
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
        foreach (string line in lines)
        {
            if (float.TryParse(line.Trim(), out float time))
            {
                timestamps.Add(time);
            }
        }

        return timestamps;
    }
}
