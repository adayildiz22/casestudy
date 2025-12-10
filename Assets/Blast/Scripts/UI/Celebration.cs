using System.Collections;
using UnityEngine;

public class CelebrationAnimation : MonoBehaviour
{
    [Header("Star Settings")]
    [SerializeField] private Sprite starSprite;
    [SerializeField] private float startScale = 0.1f;
    [SerializeField] private float endScale = 1.5f;
    [SerializeField] private float growDuration = 0.6f;
    [SerializeField] private AnimationCurve growCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private float bumpScale = 1.8f; // The "overshoot" for bounce effect
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int sortingOrder = 1000;

    [Header("Smoke Trail Settings")]
    [SerializeField] private Sprite smokeSprite;
    [SerializeField] private float smokeSpawnInterval = 0.02f;
    [SerializeField] private int smokeParticlesPerSpawn = 3;
    [SerializeField] private float smokeScale = 0.4f;
    [SerializeField] private float smokeLifetime = 0.8f;
    [SerializeField] private float smokeSpreadRadius = 0.1f;
    [SerializeField] private float smokeSpeed = 1.5f; 
    [Header("Sparkle Settings")]
    [SerializeField] private Sprite sparkleSprite;
    [SerializeField] private int sparklesPerSpawn = 2;
    [SerializeField] private float sparkleScale = 0.15f;
    [SerializeField] private float sparkleLifetime = 0.6f;
    [SerializeField] private float sparkleSpreadRadius = 0.25f;
    [SerializeField] private float sparkleSpeed = 2.0f; 
    [Header("Duration")]
    [SerializeField] private float totalDuration = 1.5f; // Total time for particle spawning

    private GameObject starObject;
    private SpriteRenderer starRenderer;
    private System.Collections.Generic.List<GameObject> particles = new System.Collections.Generic.List<GameObject>();

    public void PlayCelebration()
    {
        StartCoroutine(CelebrationSequence());
    }

    private IEnumerator CelebrationSequence()
    {
        // Create the main star
        CreateStar();

        // Start the grow animation with bump
        Coroutine growCoroutine = StartCoroutine(GrowStarWithBump());

        // Spawn particles during the animation
        Coroutine particleCoroutine = StartCoroutine(SpawnParticles());

        // Wait for both to complete
        yield return growCoroutine;
        yield return particleCoroutine;

        // Optional: Wait a bit before cleanup
        yield return new WaitForSeconds(0.5f);

        // Clean up
        Cleanup();
    }

    private void CreateStar()
    {
        starObject = new GameObject("CelebrationStar");
        starObject.transform.position = transform.position;
        starObject.transform.SetParent(transform);
        starObject.transform.localScale = Vector3.one * startScale;
        starObject.layer = gameObject.layer;

        starRenderer = starObject.AddComponent<SpriteRenderer>();
        starRenderer.sprite = starSprite;
        starRenderer.sortingLayerName = sortingLayerName;
        starRenderer.sortingOrder = sortingOrder;
        starRenderer.color = Color.white;
    }

    private IEnumerator GrowStarWithBump()
    {
        float elapsed = 0f;

        while (elapsed < growDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growDuration;

            // Use animation curve for smooth easing
            float curveValue = growCurve.Evaluate(t);

            // Add bump/overshoot effect in the middle
            float scale;
            if (t < 0.7f)
            {
                // Growing phase with overshoot
                float growT = t / 0.7f;
                scale = Mathf.Lerp(startScale, bumpScale, growT);
            }
            else
            {
                // Settle back to final size
                float settleT = (t - 0.7f) / 0.3f;
                scale = Mathf.Lerp(bumpScale, endScale, settleT);
            }

            if (starObject != null)
            {
                starObject.transform.localScale = Vector3.one * scale;

                // Add slight rotation for extra flair
                starObject.transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI * 2) * 15f);
            }

            yield return null;
        }

        if (starObject != null)
        {
            starObject.transform.localScale = Vector3.one * endScale;
            starObject.transform.rotation = Quaternion.identity;
        }
    }

    private IEnumerator SpawnParticles()
    {
        float elapsed = 0f;
        float timeSinceLastSpawn = 0f;

        while (elapsed < totalDuration)
        {
            elapsed += Time.deltaTime;
            timeSinceLastSpawn += Time.deltaTime;

            if (timeSinceLastSpawn >= smokeSpawnInterval)
            {
                SpawnSmokeParticles();
                SpawnSparkleParticles();
                timeSinceLastSpawn = 0f;
            }

            yield return null;
        }
    }

    private void SpawnSmokeParticles()
    {
        if (smokeSprite == null) return;

        // Dinamik yayýlma yarýçapý hesaplamasý (önceki istekten)
        float currentStarScale = (starObject != null) ? starObject.transform.localScale.x : startScale;
        float scaleRatio = currentStarScale / endScale;
        float dynamicSpreadRadius = smokeSpreadRadius * scaleRatio;
        dynamicSpreadRadius = Mathf.Max(dynamicSpreadRadius, smokeSpreadRadius * 0.2f);


        for (int i = 0; i < smokeParticlesPerSpawn; i++)
        {
            // Rastgele bir baþlangýç noktasý (Yarýçap deðeri, parçacýklarýn baþlangýç pozisyonunun yýldýz merkezinden ne kadar uzakta olduðunu belirler)
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(0f, dynamicSpreadRadius);
            Vector3 offset = new Vector3(
                Mathf.Cos(angle) * distance,
                Mathf.Sin(angle) * distance,
                0f
            );

            // YENÝ: Parçacýðýn gideceði yön ve hýzý (velocity)
            // Hýz vektörü, ofset yönünde (yani merkezden dýþarý) ayarlanýr
            Vector3 direction = offset.normalized;
            float speed = smokeSpeed * Random.Range(0.8f, 1.2f);
            Vector3 velocity = direction * speed;

            GameObject smoke = new GameObject("CelebrationSmoke");
            // Parçacýk pozisyonu
            smoke.transform.position = transform.position + offset;
            smoke.transform.SetParent(transform);
            smoke.layer = gameObject.layer;

            float scale = Random.Range(smokeScale * 0.8f, smokeScale * 1.3f);
            smoke.transform.localScale = Vector3.one * scale;

            SpriteRenderer smokeSR = smoke.AddComponent<SpriteRenderer>();
            smokeSR.sprite = smokeSprite;
            smokeSR.sortingLayerName = sortingLayerName;
            smokeSR.sortingOrder = sortingOrder - 1;

            // Colorful smoke with HSV
            float hue = Random.Range(0f, 1f);
            Color smokeColor = Color.HSVToRGB(hue, Random.Range(0.6f, 1f), Random.Range(0.8f, 1f));
            smokeColor.a = Random.Range(0.7f, 0.95f);
            smokeSR.color = smokeColor;

            particles.Add(smoke);

            float life = smokeLifetime * Random.Range(0.8f, 1.2f);
            // Yeni FadeAndShrinkParticle çaðrýsý, hýz vektörünü içerir
            StartCoroutine(FadeAndShrinkParticle(smoke, smokeSR, life, velocity));
        }
    }

    private void SpawnSparkleParticles()
    {
        if (sparkleSprite == null) return;

      
        float currentStarScale = (starObject != null) ? starObject.transform.localScale.x : startScale;
        float scaleRatio = currentStarScale / endScale;
        float dynamicSpreadRadius = sparkleSpreadRadius * scaleRatio;
        dynamicSpreadRadius = Mathf.Max(dynamicSpreadRadius, sparkleSpreadRadius * 0.2f);

        for (int i = 0; i < sparklesPerSpawn; i++)
        {
            
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(0f, dynamicSpreadRadius);
            Vector3 offset = new Vector3(
                Mathf.Cos(angle) * distance,
                Mathf.Sin(angle) * distance,
                0f
            );

            
            Vector3 direction = offset.normalized;
            float speed = sparkleSpeed * Random.Range(0.8f, 1.2f);
            Vector3 velocity = direction * speed;

            GameObject sparkle = new GameObject("CelebrationSparkle");
            // Parçacýk pozisyonu
            sparkle.transform.position = transform.position + offset;
            sparkle.transform.SetParent(transform);
            sparkle.layer = gameObject.layer;

            float scale = Random.Range(sparkleScale * 0.7f, sparkleScale * 1.4f);
            sparkle.transform.localScale = Vector3.one * scale;

            SpriteRenderer sparkleSR = sparkle.AddComponent<SpriteRenderer>();
            sparkleSR.sprite = sparkleSprite;
            sparkleSR.sortingLayerName = sortingLayerName;
            sparkleSR.sortingOrder = sortingOrder + 1;

           
            Color sparkleColor;
            int colorChoice = Random.Range(0, 5);
            switch (colorChoice)
            {
                case 0: sparkleColor = new Color(1f, 1f, 1f, 0.95f); break; // White
                case 1: sparkleColor = new Color(1f, 1f, 0.3f, 0.95f); break; // Yellow
                case 2: sparkleColor = new Color(0.3f, 1f, 1f, 0.95f); break; // Cyan
                case 3: sparkleColor = new Color(1f, 0.4f, 1f, 0.95f); break; // Pink
                default: sparkleColor = new Color(1f, 0.6f, 0.2f, 0.95f); break; // Orange
            }
            sparkleSR.color = sparkleColor;

            particles.Add(sparkle);

            float life = sparkleLifetime * Random.Range(0.7f, 1.0f);
            
            StartCoroutine(FadeAndShrinkParticle(sparkle, sparkleSR, life, velocity));
        }
    }

   
    private IEnumerator FadeAndShrinkParticle(GameObject particle, SpriteRenderer sr, float lifetime, Vector3 velocity)
    {
        if (particle == null || sr == null)
            yield break;

        float elapsed = 0f;
        Vector3 originalScale = particle.transform.localScale;
        Color originalColor = sr.color;

        while (elapsed < lifetime && particle != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;

           
            particle.transform.position += velocity * Time.deltaTime;

            // Fade out
            Color color = originalColor;
            color.a = Mathf.Lerp(originalColor.a, 0f, t);
            sr.color = color;

            // Shrink
            particle.transform.localScale = Vector3.Lerp(originalScale, originalScale * 0.5f, t);

            yield return null;
        }

        if (particle != null)
        {
            particles.Remove(particle);
            Destroy(particle);
        }
    }

    private void Cleanup()
    {
        // Destroy star
        if (starObject != null)
        {
            Destroy(starObject);
        }

        // Destroy any remaining particles
        foreach (GameObject particle in particles)
        {
            if (particle != null)
            {
                Destroy(particle);
            }
        }
        particles.Clear();
    }

    // Public method to trigger from external scripts
    public void TriggerCelebration()
    {
        PlayCelebration();
    }

    private void OnDestroy()
    {
        Cleanup();
    }
}