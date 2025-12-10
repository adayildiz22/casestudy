using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (canvasGroup == null)
        {
            Debug.LogError("ScreenFader: Canvas Group not assigned!");
        }
    }

    private void Start()
    {
        // Start fully black (alpha = 1), then fade to transparent (alpha = 0)
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        StartCoroutine(FadeIn());
    }

    public void FadeAndLoadScene(string sceneName)
    {
        StartCoroutine(FadeAndLoadRoutine(sceneName));
    }

    private IEnumerator FadeAndLoadRoutine(string sceneName)
    {
        canvasGroup.blocksRaycasts = true; // Block clicks during transition

        // Fade OUT (to black) - transparent to opaque
        yield return FadeOut();

        // Load the scene
        yield return SceneManager.LoadSceneAsync(sceneName);

        // Fade IN (from black) - opaque to transparent
        yield return FadeIn();

        canvasGroup.blocksRaycasts = false; // Allow clicks when transparent
    }

    // Fade IN = from black (1) to transparent (0)
    private IEnumerator FadeIn()
    {
        float t = 0f;
        canvasGroup.alpha = 1f; // Ensure we start at black

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float normalized = Mathf.Clamp01(t / fadeDuration);
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, normalized);
            yield return null;
        }

        canvasGroup.alpha = 0f; // Ensure we end fully transparent
        canvasGroup.blocksRaycasts = false;
    }

    // Fade OUT = from transparent (0) to black (1)
    private IEnumerator FadeOut()
    {
        float t = 0f;
        canvasGroup.alpha = 0f; // Ensure we start transparent

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float normalized = Mathf.Clamp01(t / fadeDuration);
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, normalized);
            yield return null;
        }

        canvasGroup.alpha = 1f; // Ensure we end fully black
        canvasGroup.blocksRaycasts = true;
    }
}