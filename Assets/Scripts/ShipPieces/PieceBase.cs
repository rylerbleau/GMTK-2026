using UnityEngine;
using UnityEngine.UI;


public abstract class PieceBase : MonoBehaviour
{
    [SerializeField] protected GameObject spriteObject;
    


    public abstract void ActivatePiece(bool active);
    public abstract void SetParentRigidbody(Rigidbody2D _rb);
    

}
