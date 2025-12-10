using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneNames
{
    public const string Main = "MainScene";
    public const string Level = "LevelScene";
}

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private GameData gameData;

    private void Awake()
    {
        if (gameData != null)
        {
            gameData.LoadProgress();
        }
    }

    private void LoadWithFade(string sceneName)
    {
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeAndLoadScene(sceneName);
        }
        else
        {
            // safety
            SceneManager.LoadScene(sceneName);
        }
    }

    public void LoadLevelScene()
    {
        Debug.Log("LoadLevelScene called!");
        Debug.Log("ScreenFader.Instance: " + ScreenFader.Instance);
        LoadWithFade(SceneNames.Level);
    }

    public void LoadMainScene()
    {
        LoadWithFade(SceneNames.Main);
    }

    public void ReloadCurrentScene()
    {
        var scene = SceneManager.GetActiveScene();
        LoadWithFade(scene.name);
    }

    public void OnLevelCompleted()
    {
        if (gameData != null)
        {
            if (gameData.currentLevelCount < 10)
            {
                gameData.currentLevelCount++;
                gameData.SaveProgress();
            } else
            {
                gameData.currentLevelCount = 1;
                gameData.SaveProgress();
            }
           
        }
        LoadWithFade(SceneNames.Level);
    }

    
    public void ResetLevelData()
    {
        if (gameData != null)
        {
            gameData.ResetProgress();
            Debug.Log("Level data has been reset to level 1");
        }
        else
        {
            Debug.LogWarning("GameData is null, cannot reset level data");
        }
    }

    
    public void ResetAndGoToMain()
    {
        ResetLevelData();
        LoadMainScene();
    }
}