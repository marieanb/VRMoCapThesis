using System.Collections.Generic;
using UnityEngine;

public class BeatTimestampLoader : MonoBehaviour

{
    public string kickFileName = "kick1";  // without .csv
    public string snareFileName = "snare1";

    public List<float> kickTimestamps;
    public List<float> snareTimestamps;

    void Start()
    {
        kickTimestamps = LoadTimestamps(kickFileName);
        snareTimestamps = LoadTimestamps(snareFileName);

        Debug.Log("Kick timestamps:");
        foreach (float t in kickTimestamps)
            Debug.Log(t);

        Debug.Log("Snare timestamps:");
        foreach (float t in snareTimestamps)
            Debug.Log(t);

        GameObject kickBlob = GameObject.Find("KickBlob");
        GameObject snareBlob = GameObject.Find("SnareBlob");

        if (kickBlob != null)
            kickBlob.GetComponent<BeatPulsator>().beatTimestamps = kickTimestamps;

        if (snareBlob != null)
            snareBlob.GetComponent<BeatPulsator>().beatTimestamps = snareTimestamps;

    }

   List<float> LoadTimestamps(string fileName)
    {
        List<float> timestamps = new List<float>();
        TextAsset file = Resources.Load<TextAsset>(fileName);

        if (file == null)
        {
            Debug.LogError($"Could NOT load file: {fileName}");
            return timestamps;
        }

        string[] lines = file.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        bool isFirstLine = true;

        foreach (string rawLine in lines)
        {
            if (isFirstLine)
            {
                isFirstLine = false;
                continue; 
            }

            string line = rawLine.Trim();

            if (float.TryParse(line, out float timestamp))
            {
                timestamps.Add(timestamp);
            }
            else
            {
                Debug.LogWarning($"Could not parse line: {line}");
            }
        }


        Debug.Log($"Loaded {timestamps.Count} timestamps from {fileName}");
        return timestamps;
    }

}
