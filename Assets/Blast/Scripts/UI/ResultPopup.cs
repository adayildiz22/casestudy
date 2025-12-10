using TMPro;
using UnityEngine;

public class ResultPopup : MonoBehaviour
{
    [Header("Common")]
    [SerializeField] private GameData gameData;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject winRoot;
    [SerializeField] private GameObject loseRoot;
    [SerializeField] private CelebrationAnimation celebrationAnimation;
    [SerializeField] private int levelcount;
    [SerializeField] private TMP_Text levelText;

    [Header("Win UI")]
    [SerializeField] private TMP_Text winSubtitleText; // "Moves left: X" vs.

    [Header("Lose UI")]
    [SerializeField] private TMP_Text loseSubtitleText;

    [Header("Dependencies")]
    [SerializeField] private SceneLoader sceneLoader;

    private bool isShowing;

    private void Awake()
    {
       
        HideImmediate();
    }

    public void ShowWin(int movesLeft)
    {
        isShowing = true;
        gameObject.SetActive(true);

        if (winRoot != null) winRoot.SetActive(true);
        celebrationAnimation.PlayCelebration();
        if (loseRoot != null) loseRoot.SetActive(false);
        levelcount = gameData.currentLevelCount;
        levelText.text = $"LEVEL {levelcount}";

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

       
    }

    public void ShowLose(int movesLeft)
    {
        Debug.Log("SHOWWW");
        isShowing = true;
        gameObject.SetActive(true);

        if (winRoot != null) winRoot.SetActive(false);
        if (loseRoot != null) loseRoot.SetActive(true);
        
        levelcount = gameData.currentLevelCount;
        levelText.text = $"LEVEL {levelcount}";
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        if (loseSubtitleText != null)
        {
            loseSubtitleText.text = $"Moves left: {Mathf.Max(movesLeft, 0)}";
        }
    }

    public void HideImmediate()
    {
        isShowing = false;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        // Ýstersen objeyi tamamen kapat:
        gameObject.SetActive(false);
    }

    // --- Button callbacks ---

    // Lose popup: Try Again
    public void OnClickTryAgain()
    {
        if (sceneLoader != null)
        {
            sceneLoader.ReloadCurrentScene();
        }
    }

    // Win popup: Next Level
    public void OnClickNextLevel()
    {
        if (sceneLoader != null)
        {
            sceneLoader.OnLevelCompleted(); // leveli arttýrýp MainScene'e dönen fonksiyonun
        }
    }

    // Her iki popup: Back to Main
    public void OnClickBackToMain()
    {
        if (sceneLoader != null)
        {
            sceneLoader.LoadMainScene();
        }
    }
}
