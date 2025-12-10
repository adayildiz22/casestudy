using UnityEngine;
using TMPro;

public class MainSceneUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelButtonText;
    [SerializeField] private GameData gameData;
    [SerializeField] private string finishedText = "All levels are finished";

    private void Start()
    {
        gameData.LoadProgress();

        if (gameData.IsFinishedAllLevels())
        {
            levelButtonText.text = finishedText;
        }
        else
        {
            levelButtonText.text = $"Level {gameData.currentLevelCount}";
        }
    }
}
