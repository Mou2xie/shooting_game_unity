using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "SampleScene";

    public TMP_Text waveResultText;

    void Start()
    {
        // Show final wave
        if (waveResultText != null)
        {
            waveResultText.text = "You reached Wave " + KillCounter.lastWave;
        }
        else
        {
            Debug.LogWarning("GameOverController: waveResultText not assigned.");
        }

        // PLAY GAME OVER SOUND
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySound(SoundManager.instance.gameOver);
        }
    }

    public void RestartGame()
    {
        KillCounter.Reset();
        SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
    }
}
