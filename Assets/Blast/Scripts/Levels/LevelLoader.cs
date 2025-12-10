

using System;
using UnityEngine;

public class LevelLoader
{
    public LevelConfig LoadFromJson(int levelNumber)
    {
        string levelFile = $"level_0{levelNumber}";
        string resourcePath = $"Levels/{levelFile}";

        TextAsset json = Resources.Load<TextAsset>(resourcePath);

        if (json == null)
        {
            Debug.LogError($"LevelLoader failed to find resource at path: {resourcePath}.");
            return null;
        }

        LevelJsonModel jsonData;
        try
        {
            jsonData = JsonUtility.FromJson<LevelJsonModel>(json.text);
        }
        catch (Exception e)
        {
            Debug.LogError($"JSON parse error for level {levelNumber}: {e.Message}");
            throw;
        }

        if (jsonData == null)
        {
            Debug.LogError($"JSON deserialization returned null for level {levelNumber}.");
            return null;
        }

        
        LevelConfig config = ScriptableObject.CreateInstance<LevelConfig>();

        config.levelNumber = jsonData.level_number;
        config.gridWidth = jsonData.grid_width;
        config.gridHeight = jsonData.grid_height;
        config.moveCount = jsonData.move_count;
        config.grid = jsonData.grid;

       
        int expectedLen = config.gridWidth * config.gridHeight;
        if (config.grid != null && config.grid.Length != expectedLen)
        {
            Debug.LogWarning(
                $"Level {config.levelNumber}: grid length ({config.grid.Length}) " +
                $"!= width*height ({expectedLen}). Check your JSON."
            );
        }

        return config;
    }
}



[Serializable]
public class LevelJsonModel
{
    public int level_number;
    public int grid_width;
    public int grid_height;
    public int move_count;
    public string[] grid;
}