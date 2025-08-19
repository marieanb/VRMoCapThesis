using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System.Collections;



public class AccuracyAnalyzer : MonoBehaviour
{
    public MovementSimulator simulator;
    public PreciseMetronome metronome;
    public float perfectThreshold = 0.1f;
    public float okThreshold = 0.2f;

    void Start()
    {
        StartCoroutine(DelayedAnalyze());
    }

    IEnumerator DelayedAnalyze()
    {
        yield return new WaitForSeconds(2f); // adjust if needed
        AnalyzeTiming();
    }


    void AnalyzeTiming()
    {
        List<float> steps = simulator.GetSimulatedSteps();
        List<float> beats = metronome.beatTimestamps;
        
        foreach (float step in steps)
        {
            float closestBeat = FindClosestBeat(step, beats);
            float offset = Mathf.Abs(step - closestBeat);

            Debug.Log($"Step: {step:F2}, Beat: {closestBeat:F2}, Offset: {offset:F3}");
            string result = offset <= perfectThreshold ? "Perfect" :
                            offset <= okThreshold ? "Ok" : "Off";

            Debug.Log($"Step at {step:F2}s is {offset:F2}s from beat ({result})");

            // Match the prefab instance by name
            string stepName = "Step_" + step.ToString("F2", CultureInfo.InvariantCulture);
            GameObject stepObj = GameObject.Find(stepName);
            if (stepObj != null)
            {
                Renderer r = stepObj.GetComponent<Renderer>();
                if (r != null)
                {
                    // Choose color based on accuracy
                    Color color;
                    if (offset <= perfectThreshold) color = Color.green;
                    else if (offset <= okThreshold) color = Color.yellow;
                    else color = Color.red;

                    r.material.color = color;
                }
            }
        }
    }

    float FindClosestBeat(float stepTime, List<float> beats)
    {
        float closest = float.MaxValue;
        float minOffset = float.MaxValue;
        foreach (float beat in beats)
        {
            float diff = Mathf.Abs(stepTime - beat);
            if (diff < minOffset)
            {
                minOffset = diff;
                closest = beat;
            }
        }
        return closest;
    }
}
