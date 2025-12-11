using UnityEngine;
using TMPro;

public class GameOverWaveText : MonoBehaviour
{
    public TMP_Text waveResult;

    void Start()
    {
        waveResult.text = "You reached Wave " + KillCounter.lastWave;
    }
}
