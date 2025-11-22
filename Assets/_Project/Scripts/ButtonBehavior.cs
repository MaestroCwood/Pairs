using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonBehavior : MonoBehaviour
{
    private void Start()
    {
        Config.CreateSCoreFile();
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ResetGamesSettings()
    {
        GameSettings.Instance.ResetGameSettings();
    }
}
