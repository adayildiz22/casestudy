using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GridManager : MonoBehaviour
{

    [SerializeField] private ItemFactory itemFactory;
    public static event Action OnVictory;
    public static event Action OnMoveUsed;
  
    public bool IsAnimating { get; private set; }

    private int width;
    public int Width => width;
    private int height;
    public int Height => height;
    private GridItem[,] gridItems;

    // keeping the obstacle counts to determine the winning condition + setting the HUD visuals
    private int vaseCount;
    private int boxCount;
    private int stoneCount;
    [SerializeField] private GoalsLabels goalsLabels;
    [SerializeField] private GridBackground gridBackground;

    private bool isGameOver = false;


    public static GridManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    public void Initialize(LevelConfig levelConfig)
    {


        if (levelConfig == null)
        {
            Debug.LogError("GridManager.Initialize: levelConfig is null!");
            return;
        }

        width = levelConfig.gridWidth;
        height = levelConfig.gridHeight;

        AdjustGridRoot();
        if (gridBackground != null)
        {
            gridBackground.Setup(width, height, itemFactory.CellSize);
        }

        gridItems = new GridItem[width, height];


        gridItems = new GridItem[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                string key = levelConfig.GetItemKey(x, y);
                Vector2 gridPos = new Vector2(x, y);

                GridItem item = itemFactory.CreateItem(key, gridPos);
                if (item == null)
                {
                    Debug.LogError($"GridManager: ({x},{y}) için '{key}' spawn edilemedi.");
                    continue;
                }
                if (item is Vase) vaseCount++;
                if (item is Box) boxCount++;
                if (item is Stone) stoneCount++;

                gridItems[x, y] = item;


            }
        }
        goalsLabels.RefreshLabels(vaseCount, boxCount, stoneCount);

        // rocket hints
        SetRocketHints();
    }

    private void AdjustGridRoot()
    {
        Transform gridRoot = itemFactory.GridRoot;
        float cellSize = itemFactory.CellSize;

        float offsetX = -(width - 1) * 0.5f * cellSize;
        float offsetY = -(height - 1) * 0.5f * cellSize - 1.5f;

        gridRoot.position = new Vector3(
            offsetX,
            offsetY,
            gridRoot.position.z
        );
    }

    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public void SetItem(int x, int y, GridItem item)
    {
        if (!IsInsideGrid(x, y)) return;

        gridItems[x, y] = item;

        if (item != null)
        {
            item.GridPos = new Vector2(x, y);
        }
    }

    public GridItem GetItem(int x, int y)
    {
        if (!IsInsideGrid(x, y)) return null;
        return gridItems[x, y];
    }
    private void OnEnable()
    {
        Cube.OnCubeClicked += HandleCubeClicked;
        Rocket.OnRocketClicked += HandleRocketClicked;
    }

    private void OnDisable()
    {
        Cube.OnCubeClicked -= HandleCubeClicked;
        Rocket.OnRocketClicked -= HandleRocketClicked;
    }

    private void HandleCubeClicked(Cube cube)
    {
        // Block clicks if game is over
        if (isGameOver || GridItem.IsAnyAnimationPlaying)
            return;

        StartCoroutine(HandleCubeClickedRoutine(cube));
    }

    private IEnumerator HandleCubeClickedRoutine(Cube cube)
    {
        Debug.Log($"Clicked cube position: {cube.GridPos}");

        HashSet<GridItem> adjacentSpecials = new HashSet<GridItem>();
        List<Cube> cubes = FindGroup(cube, adjacentSpecials);


        if (cubes.Count < 2)
        {
            yield return StartCoroutine(cube.PlayShakeAnimation());
            yield break;
        }


        GridItem.SetGlobalAnimating(true);
        Vector2 rocketPos = cube.GridPos;
        foreach (Cube c in cubes)
        {

            StartCoroutine(BlastRoutine(c));
            SetItem((int)c.GridPos.x, (int)c.GridPos.y, null);

        }
        // if clicked cube, tur into a rocket
        string rocketKey = UnityEngine.Random.Range(0, 2) == 0 ? "vro" : "hro";
        GridItem rocket = itemFactory.CreateItem(rocketKey, rocketPos);
        if (rocket != null)
        {
            SetItem((int)rocketPos.x, (int)rocketPos.y, rocket);
        }

        foreach (var gi in adjacentSpecials)
        {
            if (gi is Box box)
            {
                StartCoroutine(BlastRoutine(box));
                SetItem((int)box.GridPos.x, (int)box.GridPos.y, null);
            }
            if (gi is Vase vase)
            {
                if (vase.DamageCount == 0)
                {
                    vase.TakeDamage();
                    vase.DamageCount++;
                }
                else if (vase.DamageCount >= 1)
                {
                    StartCoroutine(BlastRoutine(vase));
                }

            }
        }


        var fallCommands = CalculateFallings();
        float maxDuration = 0f;

        foreach (var cmd in fallCommands)
        {
            Vector3 worldTarget = GridToWorld(cmd.to.x, cmd.to.y);


            float distance = Vector3.Distance(cmd.item.transform.position, worldTarget);
            float duration = (cmd.item.FallSpeed > 0f)
                ? distance / cmd.item.FallSpeed
                : 0f;

            maxDuration = Mathf.Max(maxDuration, duration);

            cmd.item.StartCoroutine(cmd.item.PlayFallAnimation(worldTarget));
        }

        if (maxDuration > 0f)
            yield return new WaitForSeconds(maxDuration);


        yield return StartCoroutine(RefillGridRoutine());
        OnMoveUsed?.Invoke();

       
        CheckVictoryCondition();

        
        if (!isGameOver)
        {
            GridItem.SetGlobalAnimating(false);
            // rocket hints 
            SetRocketHints();
        }
    }

    private void HandleRocketClicked(Rocket rocket)
    {
        // Block clicks if game is over
        if (isGameOver || GridItem.IsAnyAnimationPlaying)
            return;

        StartCoroutine(HandleRocketClickedRoutine(rocket));
    }

    private IEnumerator HandleRocketClickedRoutine(Rocket rocket)
    {
        Debug.Log($"Clicked rocket at position: {rocket.GridPos}");

        GridItem.SetGlobalAnimating(true);


        SetItem((int)rocket.GridPos.x, (int)rocket.GridPos.y, null);


        List<GridItem> itemsToDestroy = new List<GridItem>();

        yield return StartCoroutine(rocket.PlayFireAnimation((item) =>
        {
            if (!itemsToDestroy.Contains(item))
            {
                itemsToDestroy.Add(item);
            }
        }));


        StartCoroutine(BlastRoutine(rocket));


        foreach (var item in itemsToDestroy)
        {
            if (item is Rocket r)
            {
                HandleRocketClicked(r);
            } else if (item is Vase vase)
            {

                if (vase.DamageCount == 0)
                {
                    vase.TakeDamage();
                    vase.DamageCount++;
                }
                else if (vase.DamageCount >= 1)
                {
                    StartCoroutine(BlastRoutine(vase));
                    SetItem((int)vase.GridPos.x, (int)vase.GridPos.y, null);
                }
            }
            else
            {

                StartCoroutine(BlastRoutine(item));
                SetItem((int)item.GridPos.x, (int)item.GridPos.y, null);
            }
        }




        var fallCommands = CalculateFallings();
        float maxDuration = 0f;

        foreach (var cmd in fallCommands)
        {
            Vector3 worldTarget = GridToWorld(cmd.to.x, cmd.to.y);
            float distance = Vector3.Distance(cmd.item.transform.position, worldTarget);
            float duration = (cmd.item.FallSpeed > 0f)
                ? distance / cmd.item.FallSpeed
                : 0f;

            maxDuration = Mathf.Max(maxDuration, duration);
            cmd.item.StartCoroutine(cmd.item.PlayFallAnimation(worldTarget));
        }

        if (maxDuration > 0f)
            yield return new WaitForSeconds(maxDuration);


        yield return StartCoroutine(RefillGridRoutine());
        OnMoveUsed?.Invoke();

        
        CheckVictoryCondition();

        
        if (!isGameOver)
        {
            GridItem.SetGlobalAnimating(false);
            SetRocketHints();
        }
    }

    private IEnumerator BlastRoutine(GridItem item)
    {
        if (item is Vase) vaseCount--;
        if (item is Box) boxCount--;
        if (item is Stone) stoneCount--;
        goalsLabels.RefreshLabels(vaseCount, boxCount, stoneCount);

        yield return StartCoroutine(item.PlayBlastAnimation());
        Destroy(item.gameObject);
    }


    public List<Cube> FindGroup(Cube start, HashSet<GridItem> adjacentSpecials = null)
    {
        List<Cube> group = new List<Cube>();
        HashSet<Cube> visited = new HashSet<Cube>();
        Queue<Cube> queue = new Queue<Cube>();
        string color = start.Color;
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Cube current = queue.Dequeue();
            group.Add(current);
            int cx = (int)current.GridPos.x;
            int cy = (int)current.GridPos.y;
            Vector2Int[] dirs = {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

            foreach (var d in dirs)
            {
                int nx = cx + d.x;
                int ny = cy + d.y;
                GridItem gi = GetItem(nx, ny);
                if (gi == null) continue;

                if (gi is Cube neighbor)
                {
                    if (neighbor.Color != color) continue;
                    if (visited.Contains(neighbor)) continue;
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
                else
                {

                    if (adjacentSpecials != null && !adjacentSpecials.Contains(gi))
                    {
                        adjacentSpecials.Add(gi);
                    }
                }
            }
        }
        return group;
    }


    public Vector3 GridToWorld(int x, int y)
    {
        return itemFactory.GridRoot.position + new Vector3(x * itemFactory.CellSize, y * itemFactory.CellSize, 0f);
    }

    public List<FallCommand> CalculateFallings()
    {
        var fallCommands = new List<FallCommand>();

        for (int x = 0; x < width; x++)
        {
            int finalY = 0;

            for (int y = 0; y < height; y++)
            {
                GridItem item = GetItem(x, y);
                if (item == null) continue;

                if (!item.CanFall)
                {

                    finalY = y + 1;
                    continue;
                }



                if (y != finalY)
                {
                    var to = new Vector2Int(x, finalY);

                    fallCommands.Add(new FallCommand
                    {
                        item = item,
                        to = to,
                    });


                    SetItem(x, finalY, item);
                    SetItem(x, y, null);


                    item.GridPos = to;
                }


                finalY++;
            }
        }

        return fallCommands;
    }

    private IEnumerator RefillGridRoutine()
    {
        float maxDuration = 0f;

        for (int x = 0; x < width; x++)
        {
            int spawnRowOffset = 0;

            for (int y = 0; y < height; y++)
            {
                if (GetItem(x, y) != null)
                    continue;

                string key = itemFactory.GetRandomRefillKey();
                Vector2 gridPos = new Vector2(x, y);
                GridItem item = itemFactory.CreateItem(key, gridPos);
                if (item == null) continue;

                SetItem(x, y, item);

                Vector3 targetPos = GridToWorld(x, y);
                Vector3 spawnPos = targetPos + new Vector3(0f, itemFactory.CellSize, 0f);

                // z index was not maching before!! dont remove
                spawnPos.z = targetPos.z;
                item.transform.position = spawnPos;
                float distance = Vector3.Distance(spawnPos, targetPos);
                float duration = (item.FallSpeed > 0f)
                    ? distance / item.FallSpeed
                    : 0f;

                maxDuration = Mathf.Max(maxDuration, duration);

                item.StartCoroutine(item.PlayFallAnimation(targetPos));

                spawnRowOffset++;
            }
        }

        if (maxDuration > 0f)
            yield return new WaitForSeconds(maxDuration);
    }

    public struct FallCommand
    {
        public GridItem item;
        public Vector2Int to;
    }

    public void SetRocketHints()
    {
        HashSet<Cube> globalVisited = new HashSet<Cube>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem gi = GetItem(x, y);

                if (gi is Cube cube)
                {
                    if (!globalVisited.Contains(cube))
                    {
                        List<Cube> group = FindGroup(cube);

                        foreach (var c in group)
                        {
                            globalVisited.Add(c);
                        }

                        if (group.Count > 2)
                        {
                            foreach (Cube item in group)
                            {
                                item.GetComponent<SpriteRenderer>().sprite = item.rocketHintSprite;
                            }
                        }
                        else
                        {
                            foreach (Cube item in group)
                            {
                                item.GetComponent<SpriteRenderer>().sprite = item.originalSprite;
                            }
                        }
                    }
                }
            }
        }
    }

    public void CheckVictoryCondition()
    {
        if (boxCount <= 0 && vaseCount <= 0 && stoneCount <= 0)
        {
            // Mark game as over to prevent further clicks
            isGameOver = true;

            // signal the victory 
            OnVictory?.Invoke();
        }
    }

    public bool HasAnyObstacles()
    {
        return boxCount > 0 || vaseCount > 0 || stoneCount > 0;
    }



}