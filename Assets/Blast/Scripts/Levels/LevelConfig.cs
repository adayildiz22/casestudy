using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Game/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    public int levelNumber;
    public int gridWidth;
    public int gridHeight;
    public int moveCount;
    public string[] grid;

    public string GetItemKey(int x, int y)
    {
        int index = y * gridWidth + x;
        if (index < 0 || index >= grid.Length)
            return null;

        return grid[index];
    }
}
