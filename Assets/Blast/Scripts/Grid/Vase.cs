using UnityEngine;

public class Vase : GridItem
{
    private int damageCount = 0;
    public int DamageCount
    {
        
        get { return damageCount; }

     
        set { damageCount = value; }
    }

    [SerializeField] private Sprite damagedSprite;
    public void TakeDamage()
    {
        
        GetComponent<SpriteRenderer>().sprite = damagedSprite;
    }

      
    
}