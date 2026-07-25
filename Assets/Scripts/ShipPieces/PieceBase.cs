using UnityEngine;
using UnityEngine.UI;


public abstract class PieceBase : MonoBehaviour
{
    [SerializeField] protected GameObject spriteObject;
    protected Sprite keySprite;


    public abstract void ActivatePiece(bool active);
    public abstract void SetParentRigidbody(Rigidbody2D _rb);

    public void SetActiveKey(Sprite targetSprite)
    {
        GameObject g = new GameObject("spriteKeyObject");
        SpriteRenderer sr = new SpriteRenderer();
        
        
    }

   

    protected void onFixedUpdate(float dt)
    {
        // TODO orient label to be upright
    }

}
