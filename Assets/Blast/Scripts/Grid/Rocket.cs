using System.Collections;
using System;
using UnityEngine;

public class Rocket : GridItem
{
    public static event Action<Rocket> OnRocketClicked;

    [SerializeField] private bool isVertical = false;
    private float moveSpeed = 100f;
    [SerializeField] private float projectileScale = 0.35f;

    [Header("Rocket Projectile Sprites")]
    [SerializeField] private Sprite upProjectileSprite;
    [SerializeField] private Sprite downProjectileSprite;
    [SerializeField] private Sprite leftProjectileSprite;
    [SerializeField] private Sprite rightProjectileSprite;

    [Header("Trail Effects")]
    [SerializeField] private Sprite smokeSprite;
    [SerializeField] private Sprite starSprite;
    [SerializeField] private float trailSpawnInterval = 0.01f; // very bad appearance when its bigger 
    [SerializeField] private float trailLifetime = 0.7f;
    [SerializeField] private float smokeScale = 0.4f;
    [SerializeField] private float starScale = 0.1f;
    [SerializeField] private Color smokeColor = new Color(1f, 0.85f, 0.4f, 0.9f);
    [SerializeField] private int smokeParticlesPerSpawn = 4;
    [SerializeField] private int starParticlesPerSpawn = 4;
    [SerializeField] private bool spawnEveryFrame = true;  
    [SerializeField] private bool useColorfulSmoke = true;  // just tried something different 

    private SpriteRenderer rocketSR;

    public bool IsVertical
    {
        get => isVertical;
        set => isVertical = value;
    }

    public override bool CanFall => true;

    private void Awake()
    {
        rocketSR = GetComponent<SpriteRenderer>();
        
    }

    public void OnMouseDown()
    {
        if (IsAnyAnimationPlaying)
            return;
        OnRocketClicked?.Invoke(this);
    }

    public IEnumerator PlayFireAnimation(Action<GridItem> onItemCollided)
    {
        SetGlobalAnimating(true);

        if (isVertical)
        {
            yield return StartCoroutine(FireBothDirections(
                Vector3.up, upProjectileSprite,
                Vector3.down, downProjectileSprite,
                onItemCollided
            ));
        }
        else
        {
            yield return StartCoroutine(FireBothDirections(
                Vector3.right, rightProjectileSprite,
                Vector3.left, leftProjectileSprite,
                onItemCollided
            ));
        }

        SetGlobalAnimating(false);
    }

    private IEnumerator FireBothDirections(
        Vector3 dir1, Sprite sprite1,
        Vector3 dir2, Sprite sprite2,
        Action<GridItem> onItemCollided)
    {
        // the whole sprite must be divided now
        if (rocketSR != null)
            rocketSR.sprite = null;
        else
            GetComponent<SpriteRenderer>().sprite = null;

        GameObject projectile1 = CreateProjectile(sprite1, dir1);
        GameObject projectile2 = CreateProjectile(sprite2, dir2);

        Coroutine fire1 = StartCoroutine(FireInDirection(projectile1, dir1, onItemCollided));
        Coroutine fire2 = StartCoroutine(FireInDirection(projectile2, dir2, onItemCollided));

        yield return fire1;
        yield return fire2;
    }

    private GameObject CreateProjectile(Sprite sprite, Vector3 direction)
    {
        GameObject projectile = new GameObject("RocketProjectile");

        // Start projectile from behind the rocket based on direction
        Vector3 startOffset = Vector3.zero;
        float offsetDistance = 0.3f; // How far behind the rocket to start

        if (direction == Vector3.up)
            startOffset = Vector3.down * offsetDistance;
        else if (direction == Vector3.down)
            startOffset = Vector3.up * offsetDistance;
        else if (direction == Vector3.right)
            startOffset = Vector3.left * offsetDistance;
        else if (direction == Vector3.left)
            startOffset = Vector3.right * offsetDistance;

        projectile.transform.position = transform.position + startOffset;
        projectile.transform.SetParent(transform.parent);
        projectile.transform.localScale = Vector3.one * projectileScale;

        SpriteRenderer sr = projectile.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

        if (rocketSR != null)
        {
            sr.sortingLayerName = rocketSR.sortingLayerName;
            sr.sortingOrder = rocketSR.sortingOrder + 5;  // Projectile çok daha öne
        }
        else
        {
            var baseSR = GetComponent<SpriteRenderer>();
            if (baseSR != null)
            {
                sr.sortingLayerName = baseSR.sortingLayerName;
                sr.sortingOrder = baseSR.sortingOrder + 5;  // Projectile çok daha öne
            }
        }

        
        projectile.layer = gameObject.layer;

        return projectile;
    }

    private IEnumerator FireInDirection(GameObject projectile, Vector3 direction, Action<GridItem> onItemCollided)
    {
        int x = (int)GridPos.x;
        int y = (int)GridPos.y;

        GridManager manager = GridManager.Instance;

        float timeSinceLastTrail = 0f;
        System.Collections.Generic.List<GameObject> trailList = new System.Collections.Generic.List<GameObject>();

        
        MakeTrailParticles(projectile.transform.position, trailList);

        while (true)
        {
            // move to next cell
            if (direction == Vector3.up) y++;
            else if (direction == Vector3.down) y--;
            else if (direction == Vector3.right) x++;
            else if (direction == Vector3.left) x--;

            // check if we're outside the grid
            if (!manager.IsInsideGrid(x, y))
            {
                // Destroy projectile when outside grid
                if (projectile != null)
                    Destroy(projectile);

                // clean leftover trails
                for (int i = 0; i < trailList.Count; i++)
                {
                    if (trailList[i] != null)
                        Destroy(trailList[i]);
                }
                trailList.Clear();
                break;
            }

            Vector3 targetWorldPos = manager.GridToWorld(x, y);
            Vector3 startPos = projectile.transform.position;
            float dist = Vector3.Distance(startPos, targetWorldPos);
            float moveDuration = dist / moveSpeed;

            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                timeSinceLastTrail += Time.deltaTime;

                float t = elapsed / moveDuration;
                projectile.transform.position = Vector3.Lerp(startPos, targetWorldPos, t);

                
                // changed to spawn every frame
                MakeTrailParticles(projectile.transform.position, trailList);
                
                

                yield return null;
            }

            projectile.transform.position = targetWorldPos;

            GridItem item = manager.GetItem(x, y);

            if (item != null)
            {
                onItemCollided?.Invoke(item);
                yield return new WaitForSeconds(0.05f);
            }
        }
    }

    private void MakeTrailParticles(Vector3 pos, System.Collections.Generic.List<GameObject> trailList)
    {
        if (rocketSR == null)
        {
            rocketSR = GetComponent<SpriteRenderer>();
        }

        string trailSortingLayer = rocketSR != null ? rocketSR.sortingLayerName : "Default";
        int trailSortingOrder = rocketSR != null ? rocketSR.sortingOrder + 2 : 1000; 
        int trailUnityLayer = gameObject.layer;

        // Reduce particle counts when spawning every frame to avoid performance issues
        int smokeCount = Mathf.Max(1, smokeParticlesPerSpawn / 2);
        int starCount = Mathf.Max(2, starParticlesPerSpawn / 2);

        // make smoke particles
        if (smokeSprite != null)
        {
            for (int i = 0; i < smokeCount; i++)
            {
                float randX = UnityEngine.Random.Range(-0.15f, 0.15f);
                float randY = UnityEngine.Random.Range(-0.15f, 0.15f);
                Vector3 offset = new Vector3(randX, randY, 0f);

                GameObject smoke = new GameObject("Smoke");
                smoke.transform.position = pos + offset;
                smoke.transform.SetParent(transform.parent);

                smoke.layer = trailUnityLayer;

                float scale = UnityEngine.Random.Range(smokeScale * 0.85f, smokeScale * 1.35f);
                smoke.transform.localScale = Vector3.one * scale;

                SpriteRenderer smokeSR = smoke.AddComponent<SpriteRenderer>();
                smokeSR.sprite = smokeSprite;

                smokeSR.sortingLayerName = trailSortingLayer;
                smokeSR.sortingOrder = trailSortingOrder;

                Color col;
                if (useColorfulSmoke)
                {
                    // colorful smoke is being tried.
                    float hue = UnityEngine.Random.Range(0f, 1f);
                    col = Color.HSVToRGB(hue, UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(0.8f, 1f));
                    col.a = UnityEngine.Random.Range(0.7f, 0.95f);
                }
                else
                {
                    // original yellowish smoke
                    col = smokeColor;
                    col.r = col.r + UnityEngine.Random.Range(-0.1f, 0.1f);
                    col.g = col.g + UnityEngine.Random.Range(-0.1f, 0.05f);
                }
                smokeSR.color = col;

                trailList.Add(smoke);

                float life = trailLifetime * UnityEngine.Random.Range(0.8f, 1.2f);
                StartCoroutine(FadeOutTrail(smoke, smokeSR, life, trailList));
            }
        }

        
        if (starSprite != null)
        {
            for (int i = 0; i < starCount; i++)
            {
                float starX = UnityEngine.Random.Range(-0.2f, 0.2f);
                float starY = UnityEngine.Random.Range(-0.2f, 0.2f);

                GameObject star = new GameObject("Star");
                star.transform.position = pos + new Vector3(starX, starY, 0f);
                star.transform.SetParent(transform.parent);

                star.layer = trailUnityLayer;

                float starScaleRand = UnityEngine.Random.Range(starScale * 0.6f, starScale * 1.4f);
                star.transform.localScale = Vector3.one * starScaleRand;

                SpriteRenderer starSR = star.AddComponent<SpriteRenderer>();
                starSR.sprite = starSprite;

                starSR.sortingLayerName = trailSortingLayer;
                starSR.sortingOrder = trailSortingOrder + 1;

                // Random star colors - white, yellow, cyan, pink sparkles
                Color starColor;
                int colorChoice = UnityEngine.Random.Range(0, 4);
                switch (colorChoice)
                {
                    case 0: starColor = new Color(1f, 1f, 1f, 0.95f); break; // White
                    case 1: starColor = new Color(1f, 1f, 0.3f, 0.9f); break; // Yellow
                    case 2: starColor = new Color(0.3f, 1f, 1f, 0.9f); break; // Cyan
                    default: starColor = new Color(1f, 0.4f, 1f, 0.9f); break; // Pink
                }
                starSR.color = starColor;

                trailList.Add(star);
                StartCoroutine(FadeOutTrail(star, starSR, trailLifetime * 0.75f, trailList));
            }
        }
    }

    private IEnumerator FadeOutTrail(GameObject trail, SpriteRenderer sr, float life, System.Collections.Generic.List<GameObject> trailList)
    {
        if (trail == null || sr == null)
            yield break;

        float time = 0f;
        Vector3 origScale = trail.transform.localScale;

        while (time < life && trail != null)
        {
            time += Time.deltaTime;
            float percent = time / life;

            // fade alpha
            Color c = sr.color;
            c.a = Mathf.Lerp(1f, 0f, percent);
            sr.color = c;

            // shrink a bit
            trail.transform.localScale = Vector3.Lerp(origScale, origScale * 0.7f, percent);

            yield return null;
        }

        if (trail != null)
        {
            trailList.Remove(trail);
            Destroy(trail);
        }
    }
}