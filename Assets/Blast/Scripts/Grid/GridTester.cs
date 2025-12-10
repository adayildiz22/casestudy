// GridTester.cs
using UnityEngine;

public class GridTester : MonoBehaviour
{
    [SerializeField] private ItemFactory itemFactory;

    void Start()
    {
        // 5x5'lik küçük bir grid oluþturalým
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                itemFactory.CreateItem("cube", new Vector2(x, y));
            }
        }
    }
}
