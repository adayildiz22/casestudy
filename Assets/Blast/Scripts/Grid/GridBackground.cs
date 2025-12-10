using UnityEngine;

public class GridBackground : MonoBehaviour
{
    public enum GridOriginType
    {
        BottomLeftCorner,  
        CellCenter         
    }

    [Header("References")]
    [SerializeField] private Transform gridRoot;          // grid baþlangýç noktasý
    [SerializeField] private SpriteRenderer borderRenderer; // sadece çerçeve

    [Header("Padding (world units)")]
    [SerializeField] private float paddingX = 0.2f;   // sað/sol pay
    [SerializeField] private float paddingY = 0.2f;   // üst/alt pay

    [Header("Extra bottom padding")]
    [SerializeField] private float extraBottom = 0.0f; // sadece aþaðýya ekstra pay

    [Header("Origin Type")]
    [SerializeField] private GridOriginType originType = GridOriginType.CellCenter;

    
    public void Setup(int width, int height, float cellSize)
    {
        if (gridRoot == null)
        {
            Debug.LogError("GridBackground: gridRoot is not assigned!");
            return;
        }

        
        float boardWidth = width * cellSize;
        float boardHeight = height * cellSize;

        
        Vector3 centerOffset;

        if (originType == GridOriginType.CellCenter)
        {
            
            centerOffset = new Vector3(
                (width - 1) * 0.5f * cellSize,
                (height - 1) * 0.5f * cellSize,
                0f
            );
        }
        else // BottomLeftCorner
        {
            
            centerOffset = new Vector3(
                width * 0.5f * cellSize,
                height * 0.5f * cellSize,
                0f
            );
        }

       
        float totalHeight = boardHeight + paddingY + extraBottom;

        Vector3 center = gridRoot.position + centerOffset;
        center.y -= extraBottom * 0.5f; // sadece aþaðý doðru geniþlemesi için

       
        transform.position = center;

       
        Vector2 targetSize = new Vector2(
            boardWidth + paddingX,
            totalHeight
        );

       
        if (borderRenderer != null)
        {
            SetRendererSize(borderRenderer, targetSize);
        }
    }

    private void SetRendererSize(SpriteRenderer sr, Vector2 targetSize)
    {
        if (sr == null || sr.sprite == null) return;

        else
        {
           
            Vector2 spriteWorldSize = sr.sprite.bounds.size;

            sr.transform.localScale = new Vector3(
                targetSize.x / spriteWorldSize.x,
                targetSize.y / spriteWorldSize.y,
                1f
            );
        }
    }
}
