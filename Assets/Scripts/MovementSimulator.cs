using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;


public class MovementSimulator : MonoBehaviour
{
    public PreciseMetronome metronome;
    public GameObject stepPrefab;
    public float simulationDuration = 10f;
    public float jitterRange = 0.25f; // seconds early/late

    private List<float> simulatedSteps = new List<float>();

    // void Start()
    // {
    //     Debug.Log("MovementSimulator.Start() called");
    //     SimulateSteps();
    // }
    void Start()
    {
        Debug.Log("MovementSimulator.Start() called");
        StartCoroutine(SimulateSteps());
    }


    // void SimulateSteps()
    // {
    //     Debug.Log("Simulating steps now...");
    //     float interval = 60f / metronome.bpm;
    //     float currentTime = 1f; // start after metronome starts
    //     while (currentTime < simulationDuration)
    //     {
    //         float jitter = Random.Range(-jitterRange, jitterRange);
    //         float stepTime = currentTime + jitter;
    //         simulatedSteps.Add(stepTime);

    //         // Visual position = time * X, with small vertical jitter
    //         Vector3 pos = new Vector3(stepTime * 2f, 0, 0);
    //         GameObject step = Instantiate(stepPrefab, pos, Quaternion.identity);
    //         step.name = "Step_" + stepTime.ToString("F2", CultureInfo.InvariantCulture);


    //         currentTime += interval;
    //     }
    // }

    IEnumerator SimulateSteps()
    {
        Debug.Log("Simulating steps with delay...");
        float interval = 60f / metronome.bpm;
        float currentTime = 1f;

        while (currentTime < simulationDuration)
        {
            float jitter = Random.Range(-jitterRange, jitterRange);
            float stepTime = currentTime + jitter;
            simulatedSteps.Add(stepTime);

            Vector3 pos = new Vector3(stepTime * 2f, 0, 0);
            GameObject step = Instantiate(stepPrefab, pos, Quaternion.identity);
            step.name = "Step_" + stepTime.ToString("F2", CultureInfo.InvariantCulture);

            yield return new WaitForSeconds(interval); // wait before next spawn
            currentTime += interval;
        }
    }


    public List<float> GetSimulatedSteps()
    {
        return simulatedSteps;
    }
}
