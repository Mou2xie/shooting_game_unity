using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    public TMP_Text waveText;      // TextMeshPro text UI
    public int killsPerWave = 5;   // Number of kills required per wave

    void Start()
    {
        if (waveText != null)
        {
            // Increase font size for better visibility
            waveText.fontSize = 60;
            
            // Increase width to prevent wrapping
            RectTransform rect = waveText.GetComponent<RectTransform>();
            if (rect != null)
            {
                Vector2 size = rect.sizeDelta;
                size.x = 500f; // Make it wide enough
                rect.sizeDelta = size;
            }
        }
    }

    void Update()
    {
        int wave = (KillCounter.kills / killsPerWave) + 1;

        // Store this wave number globally for Game Over screen
        KillCounter.lastWave = wave;

        // Update UI text
        if (waveText != null)
        {
            waveText.text = "Wave: " + wave;
        }
    }
}
