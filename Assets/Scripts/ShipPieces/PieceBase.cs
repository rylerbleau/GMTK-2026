using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public abstract class PieceBase : MonoBehaviour
{
    [SerializeField] protected GameObject spriteObject;
    [SerializeField] protected GameObject keySpriteObject;
    protected Sprite keySprite;

    protected Color activeColor = Color.green;
    protected Color inactiveColor = Color.white;
    protected float alpha = 0.6f;


    public abstract void ActivatePiece(bool active);
    public abstract void SetParentRigidbody(Rigidbody2D _rb);

    public void SetActiveKey(Sprite targetSprite)
    {
        keySpriteObject = new GameObject("keySpriteObject");
        keySpriteObject.transform.SetParent(transform, false);
        SpriteRenderer sr = keySpriteObject.AddComponent<SpriteRenderer>();
        sr.sprite = targetSprite;

        activeColor.a = alpha;
        inactiveColor.a = alpha;

        sr.color = inactiveColor;
        
        sr.sortingOrder = 5;
        keySpriteObject.transform.localScale = new Vector3(0.03f, 0.03f, 1);
        
    }

   

    protected void onFixedUpdate(float dt)
    {

        keySpriteObject.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, -transform.parent.rotation.z));
        // TODO orient label to be upright
    }

}
