using TMPro;
using UnityEngine;
using System.Collections;

public class LevelScene : MonoBehaviour
{
    [SerializeField] private GameData gameData;
    [SerializeField] private TMP_Text moveText;
    [SerializeField] private TMP_Text goalsText;
    [SerializeField] private Grid grid;


    [SerializeField] private GridManager gridManager;
    private LevelLoader levelLoader;
    private LevelConfig currentConfig;

    [SerializeField] private ResultPopup resultPopup;
    [SerializeField] private SceneLoader sceneLoader;


    private int currentLevelNumber;
    private bool levelEnded = false;

    private int moveCount;
    private int[] goals;

    void Awake()
    {
        levelLoader = new LevelLoader();
    }

    private void OnEnable()
    {
        GridManager.OnVictory += HandleVictory;
        GridManager.OnMoveUsed += HandleMoveUsed;
    }

    private void OnDisable()
    {
        GridManager.OnVictory -= HandleVictory;
        GridManager.OnMoveUsed -= HandleMoveUsed;
    }



    void Start()
    {
        
        GridItem.SetGlobalAnimating(false);

        currentLevelNumber = gameData.currentLevelCount;

        currentConfig = levelLoader.LoadFromJson(currentLevelNumber);
        if (currentConfig == null)
        {
            Debug.LogError("LevelSceneController: LevelConfig could not be loaded.");
            return;
        }

        gridManager.Initialize(currentConfig);

        moveCount = currentConfig.moveCount;
        UpdateMoveText();
    }



    private void UpdateMoveText()
    {
        if (moveText != null)
        {
            moveText.text = moveCount.ToString();
        }
    }

    private void HandleMoveUsed()
    {
        Debug.Log("MOVE USED");
        if (levelEnded) return;

        moveCount--;
        UpdateMoveText();

        // Don't check loss immediately - victory might happen on the same move
        // We'll check loss after a short delay
        if (moveCount <= 0)
        {
            StartCoroutine(CheckLossAfterDelay());
        }
    }

    private IEnumerator CheckLossAfterDelay()
    {
        // Wait a tiny bit to let victory check happen first
        yield return new WaitForSeconds(0.2f);

        // Only show loss if level hasn't ended (victory didn't trigger)
        if (!levelEnded && moveCount <= 0 && gridManager.HasAnyObstacles())
        {
            levelEnded = true;
            Debug.Log("SHOWING LOSS POPUP");

            if (resultPopup != null)
            {
                resultPopup.ShowLose(moveCount);
            }
            else
            {
                Debug.LogWarning("ResultPopup reference is missing on LevelScene.");
            }
        }
    }

    private void HandleVictory()
    {
        if (levelEnded) return;
        levelEnded = true;

        Debug.Log("VICTORY! Showing win popup");

        if (resultPopup != null)
        {
            resultPopup.ShowWin(moveCount);
        }
        else
        {
            Debug.LogWarning("ResultPopup reference is missing on LevelScene.");
        }
    }
}