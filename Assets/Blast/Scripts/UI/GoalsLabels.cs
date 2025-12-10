using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalsLabels : MonoBehaviour
{
    [SerializeField] private Image vase;
    [SerializeField] private Image box;
    [SerializeField] private Image stone;

    private int vaseCount;
    public int VaseCount => vaseCount;

    private int boxCount;
    public int BoxCount => boxCount;

    private int stoneCount;
    public int StoneCount => stoneCount;

    public void RefreshLabels(int newVaseCount, int newBoxCount, int newStoneCount)
    {
        vaseCount = newVaseCount;
        boxCount = newBoxCount;
        stoneCount = newStoneCount;

        UpdateLabelTexts();
        UpdateLabelPositions();
    }

    private void UpdateLabelTexts()
    {
        // Update vase
        if (vase != null)
        {
            if (vaseCount > 0)
            {
                vase.gameObject.SetActive(true);
                TextMeshProUGUI vaseText = vase.GetComponentInChildren<TextMeshProUGUI>();
                if (vaseText != null)
                    vaseText.text = vaseCount.ToString();
            }
            else
            {
                vase.gameObject.SetActive(false);
            }
        }

        // Update box
        if (box != null)
        {
            if (boxCount > 0)
            {
                box.gameObject.SetActive(true);
                TextMeshProUGUI boxText = box.GetComponentInChildren<TextMeshProUGUI>();
                if (boxText != null)
                    boxText.text = boxCount.ToString();
            }
            else
            {
                box.gameObject.SetActive(false);
            }
        }

        // Update stone
        if (stone != null)
        {
            if (stoneCount > 0)
            {
                stone.gameObject.SetActive(true);
                TextMeshProUGUI stoneText = stone.GetComponentInChildren<TextMeshProUGUI>();
                if (stoneText != null)
                    stoneText.text = stoneCount.ToString();
            }
            else
            {
                stone.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateLabelPositions()
    {
        RectTransform vaseRect = vase != null ? vase.rectTransform : null;
        RectTransform boxRect = box != null ? box.rectTransform : null;
        RectTransform stoneRect = stone != null ? stone.rectTransform : null;

        RectTransform[] active = new RectTransform[3];
        int activeCount = 0;

        if (vaseRect != null && vaseRect.gameObject.activeSelf)
        {
            active[activeCount] = vaseRect;
            activeCount++;
        }
        if (boxRect != null && boxRect.gameObject.activeSelf)
        {
            active[activeCount] = boxRect;
            activeCount++;
        }
        if (stoneRect != null && stoneRect.gameObject.activeSelf)
        {
            active[activeCount] = stoneRect;
            activeCount++;
        }

        if (activeCount == 1)
        {
            active[0].anchoredPosition = Vector2.zero;
        }
        else if (activeCount == 2)
        {
            active[0].anchoredPosition = new Vector2(-60f, 0f);
            active[1].anchoredPosition = new Vector2(60f, 0f);
        }
        else if (activeCount == 3)
        {
            active[0].anchoredPosition = new Vector2(-80f, 0f);
            active[1].anchoredPosition = new Vector2(0f, 0f);
            active[2].anchoredPosition = new Vector2(80f, 0f);
        }
    }
}