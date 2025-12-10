using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/GameData")]
public class GameData : ScriptableObject
{
    public int totalLevelCount = 10;
    public int currentLevelCount = 1;

    private const string LastPlayedKey = "LastPlayedLevel";

    public void SaveProgress()
    {
        PlayerPrefs.SetInt(LastPlayedKey, currentLevelCount);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        currentLevelCount = PlayerPrefs.GetInt(LastPlayedKey, 1);
    }

    public bool IsFinishedAllLevels()
    {
        return currentLevelCount > totalLevelCount;
    }

    /// <summary>
    /// Resets progress to level 1 and saves
    /// </summary>
    public void ResetProgress()
    {
        currentLevelCount = 1;
        SaveProgress();
    }

    /// <summary>
    /// Completely deletes all saved data
    /// </summary>
    public void DeleteAllProgress()
    {
        PlayerPrefs.DeleteKey(LastPlayedKey);
        PlayerPrefs.Save();
        currentLevelCount = 1;
    }
}