using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game"; // match your gameplay scene name

    // Called by the UI Button
    public void StartGame()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("MenuController: Game scene name is not set.");
            return;
        }

        SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
    }
}