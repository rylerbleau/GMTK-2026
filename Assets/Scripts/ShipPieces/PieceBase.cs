using UnityEngine;
using UnityEngine.UI;


public abstract class PieceBase : MonoBehaviour
{
    protected string pieceName;
    [SerializeField] protected GameObject spriteObject;
    protected Sprite sprite;

    public abstract void ActivatePiece(bool active);
    
    

}
