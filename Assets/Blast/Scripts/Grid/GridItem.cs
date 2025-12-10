using UnityEngine;
using System.Collections;

public abstract class GridItem : MonoBehaviour
{

    [SerializeField] private Vector2 gridPos;
    [SerializeField] private SpriteRenderer spriteRenderer;   // own sprite of the item
    [SerializeField] private GameObject explosionPrefab;     // parent blast prefab
    [SerializeField] private Sprite[] explosionSprites;         // piece  sprites of the object 
    
    [SerializeField] private bool canFall = true;
    private float fallSpeed = 5f;
    public float FallSpeed => fallSpeed;
    public virtual bool CanFall => canFall;

    // same for all instances 
    public static bool IsAnyAnimationPlaying { get; private set; }

    public Vector2 GridPos
    {
        get => gridPos;
        set => gridPos = value;
    }

    

    public static void SetGlobalAnimating(bool value)
    {
        IsAnyAnimationPlaying = value;
    }


    public IEnumerator PlayBlastAnimation()
    {
      
        // making thecube dissappear
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        if (explosionPrefab != null && explosionSprites != null)
        {
            var go = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            var explosion = go.GetComponent<BlastVFX>();
            if (explosion != null)
            {
                foreach (Sprite explosionSprite in explosionSprites)
                {
                    explosion.Play(explosionSprite);
                }
                
                yield return new WaitForSeconds(explosion.Duration);
            }
            else
            {
                yield return new WaitForSeconds(0.4f);
            }
        } else
        {
            // if no prefab or sprite - wait a bit anyways
            yield return new WaitForSeconds(0.2f);
        }
        

    }



    public IEnumerator PlayFallAnimation(Vector3 finalPosition)
    {

        while ((transform.position - finalPosition).sqrMagnitude > 0.0001f)
        {

            Debug.Log("Current Fall Speed: " + fallSpeed);
            transform.position = Vector3.MoveTowards(
                transform.position,
                finalPosition,
                fallSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = finalPosition;
    }




}
