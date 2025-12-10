using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class ItemFactory : MonoBehaviour
{

    [Header("Grid Settings")]
    private float cellSize = 0.5f;
    [SerializeField] private Transform gridRoot;

    public Transform GridRoot => gridRoot;
    public float CellSize => cellSize;

    [Header("Item Prefabs")]
    [SerializeField] private List<ItemPrefabEntry> prefabEntries;
    //fast lookup for later times 
    private Dictionary<string, GridItem> prefabMap; 


    void Awake()
    {
        prefabMap = new Dictionary<string, GridItem>();

        foreach (var entry in prefabEntries)
        {
            if (!prefabMap.ContainsKey(entry.key))
            {
                prefabMap.Add(entry.key, entry.prefab);
            }
        }

        
    }

    public GridItem CreateItem(string typeKey, Vector2 gridPos) {
        
        if (typeKey == "rand")
        {
            
            string[] colorKeys = { "r", "g", "b", "y" };
            typeKey = colorKeys[Random.Range(0, colorKeys.Length)];
        }

        if (!prefabMap.ContainsKey(typeKey))
        {
            Debug.LogError($"Factory: '{typeKey}' için prefab bulunamadý!");
            return null;
        }

        GridItem prefab = prefabMap[typeKey];
        Vector3 worldPos = CalculateWorldPos(gridPos);

        GridItem instance = Instantiate(prefab, worldPos, Quaternion.identity, gridRoot);
        instance.GridPos = gridPos;

        if (typeKey == "vro")
        {
            
            Rocket rocket = instance.GetComponent<Rocket>();
            if (rocket != null)
            {
                rocket.IsVertical = true;
            }
        }
        else if (typeKey == "hro")
        {
            
            Rocket rocket = instance.GetComponent<Rocket>();
            if (rocket != null)
            {
                rocket.IsVertical = false;
            }
        }

        return instance;
    }



    private Vector3 CalculateWorldPos(Vector2 gridPos)
    {
        return gridRoot.position + new Vector3(
            gridPos.x * cellSize,
            gridPos.y * cellSize,
            0f
        );
    }

    public string GetRandomRefillKey()
    {
        
        string[] refillKeys = { "r", "g", "b", "y"};
        return refillKeys[Random.Range(0, refillKeys.Length)];
    }


}

[System.Serializable]
public class ItemPrefabEntry
{
    public string key;
    public GridItem prefab;
}