using UnityEngine;

public class Stone : GridItem
{
    [SerializeField] public override bool CanFall => false;
}
