using UnityEngine;
using UnityEngine.UI;

public class BoosterPiece : PieceBase
{
    
    public override void ActivatePiece(bool active)
    {
        
    }

    private void Start()
    {
        
        pieceName = "Booster";
        sprite = spriteObject.GetComponent<Sprite>();

        

    }
}
