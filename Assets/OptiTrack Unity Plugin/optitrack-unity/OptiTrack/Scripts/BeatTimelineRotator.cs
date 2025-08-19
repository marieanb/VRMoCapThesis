using System.Collections.Generic;
using UnityEngine;

public class BeatTimelineRotator : MonoBehaviour
{
    public Transform centerPoint;                
    public AudioSource audioSource;              
    public TextAsset sectionTimestampsCSV;       
    public float rotationSpeed = 360f;           
    public float GetSectionStartTime() => sectionStartTime;
    public float GetSectionDuration() => sectionDuration;

    private List<float> sectionTimestamps = new List<float>();
    private int currentSectionIndex = 0;
    private float currentAngle = 0f;
    private float sectionStartTime = 0f;
    private float sectionDuration = 4f;         
    private bool finishedLastSection = false;

    void Start()
    {
        LoadSectionTimestamps();

        if (sectionTimestamps.Count >= 2)
        {
            sectionStartTime = sectionTimestamps[0];
            sectionDuration = sectionTimestamps[1] - sectionTimestamps[0];
        }
    }

    void Update()
    {
        if (!audioSource.isPlaying || sectionTimestamps.Count < 2 || finishedLastSection)
            return;

        float songTime = audioSource.time;

       
        if (currentSectionIndex < sectionTimestamps.Count - 1 &&
            songTime >= sectionTimestamps[currentSectionIndex + 1])
        {
            currentSectionIndex++;
            sectionStartTime = sectionTimestamps[currentSectionIndex];

            float nextTime = (currentSectionIndex + 1 < sectionTimestamps.Count)
                ? sectionTimestamps[currentSectionIndex + 1]
                : sectionStartTime + sectionDuration;

            sectionDuration = nextTime - sectionStartTime;
            currentAngle = 0f; // restart orbit
        }

       
        if (currentSectionIndex >= sectionTimestamps.Count - 1 &&
            songTime >= sectionStartTime + sectionDuration)
        {
            finishedLastSection = true;
            return;
        }

        // Calculate progress through the current section
        float sectionElapsed = songTime - sectionStartTime;
        float progress = Mathf.Clamp01(sectionElapsed / sectionDuration);
        currentAngle = progress * 360f;

        // Move sphere around centerPoint based on current angle (clockwise)
        float rad = (currentAngle + 270f) * Mathf.Deg2Rad;
        float radius = Vector3.Distance(transform.position, centerPoint.position);
        transform.position = centerPoint.position + new Vector3(Mathf.Cos(rad), -Mathf.Sin(rad), 0f) * radius;
    }

    void LoadSectionTimestamps()
    {
        sectionTimestamps.Clear();
        if (sectionTimestampsCSV == null) return;

        string[] lines = sectionTimestampsCSV.text.Split('\n');
        for (int i = 1; i < lines.Length; i++) 
        {
            string line = lines[i].Trim();
            if (float.TryParse(line, out float time))
                sectionTimestamps.Add(time);
        }
    }
}
