using UnityEngine;
using UnityEngine.UI;


public abstract class PieceBase : MonoBehaviour
{
    protected string pieceName;
    [SerializeField] protected GameObject spriteObject;
    [SerializeField] protected Vector3 spriteScale;
    [SerializeField] protected Vector3 spriteOffset;
    protected Sprite sprite;

    public abstract void ActivatePiece(bool active);
    
    

}
