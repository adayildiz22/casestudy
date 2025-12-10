using System.Collections;
using System;
using UnityEngine;

public class Cube : GridItem
{

    [SerializeField] private string color;
    public static event Action<Cube> OnCubeClicked;
    [SerializeField] public Sprite rocketHintSprite;
    [SerializeField] public Sprite originalSprite;



    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeStrength = 0.08f;

    public string Color
    {
        get
        {
            return color;
        }
        set
        {
            color = value;
        }
    }


    public void OnMouseDown()
    {
        if (IsAnyAnimationPlaying) 
            return;
        OnCubeClicked?.Invoke(this);
    }


    public IEnumerator PlayShakeAnimation()
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float normalized = Mathf.Clamp01(elapsed / shakeDuration);

            // easing out 
            float strength = (1f - normalized) * shakeStrength;

            
            Vector2 offset2D = UnityEngine.Random.insideUnitCircle * strength;
            transform.localPosition = originalPos + new Vector3(offset2D.x, offset2D.y, 0f);

            yield return null;
        }

        // back to same position
        transform.localPosition = originalPos;
    }

}
