using System.Collections;
using UnityEngine;
using TMPro;

public class SimpleCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public float firstKickTime = 16.0f; // When your first kick happens

    void Start()
    {
        countdownText.text = "";
        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        float countdownStart = firstKickTime - 1.5f; // Start at 14.0

        // Wait until countdownStart time in the audio timeline
        yield return new WaitForSeconds(countdownStart);

        countdownText.text = "5";
        yield return new WaitForSeconds(0.5f);

        countdownText.text = "6";
        yield return new WaitForSeconds(0.5f);

        countdownText.text = "7";
        yield return new WaitForSeconds(0.5f);

        countdownText.text = "8";
        yield return new WaitForSeconds(0.5f);

        countdownText.text = "";
    }
}