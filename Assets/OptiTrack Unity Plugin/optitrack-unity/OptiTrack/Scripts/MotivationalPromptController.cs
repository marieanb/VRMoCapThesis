using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class MotivationalPromptController : MonoBehaviour
{
    public TextMeshProUGUI motivationalText;
    public AudioSource audioSource;

    private List<float> timestamps = new List<float> { 
        76f, 80.5f, 96.5f, 110.5f, 124.5f, 128.5f, 156f, 160f 
    };

    private List<string> messages = new List<string> {
        "Get ready!",
        "Feel the rhythm!",
        "Good job, keep going!",
        "Let it go!",
        "Get ready!",
        "Stay with the beat!",
        "And one last time!",
        "Well done!"
    };

    private int currentIndex = 0;

    void Start()
    {
        motivationalText.text = "";
    }

    void Update()
    {
        if (currentIndex >= timestamps.Count) return;

        if (audioSource.time >= timestamps[currentIndex])
        {
            motivationalText.text = messages[currentIndex];
            currentIndex++;
        }
    }
}

