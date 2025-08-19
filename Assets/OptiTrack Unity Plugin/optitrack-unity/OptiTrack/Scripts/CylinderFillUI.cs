using UnityEngine;
using UnityEngine.UI;

public class CylinderFillUI : MonoBehaviour
{
    public Image fillImage; // Drag the fill image here
    public BeatTimelineRotator rotatorScript; // Drag the rotating sphere here

    void Update()
    {
        if (rotatorScript != null && fillImage != null)
        {
            float sectionElapsed = rotatorScript.audioSource.time - rotatorScript.GetSectionStartTime();
            float progress = Mathf.Clamp01(sectionElapsed / rotatorScript.GetSectionDuration());

            fillImage.fillAmount = progress;
        }
    }
}
