using UnityEngine;
using TMPro;

public class GameOverWaveUI : MonoBehaviour
{
    public TMP_Text waveResultText;

    void Start()
    {
        int wave = KillCounter.lastWave;

        if (waveResultText != null)
        {
            waveResultText.text = "You reached Wave: " + wave;
        }
    }
}
