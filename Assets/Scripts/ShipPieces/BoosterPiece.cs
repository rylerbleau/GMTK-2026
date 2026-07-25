using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BoosterPiece : PieceBase
{
    [SerializeField] private GameObject flameSpriteObject1;
    [SerializeField] private GameObject flameSpriteObject2;
    [SerializeField] private float flameSwapTime;

    private bool boostActive;
    private float boostForce = 1.0f;

    private float time = 0.0f;

    private bool flame1Active = true;

    Rigidbody2D parentRB;
    public override void ActivatePiece(bool active)
    {
        boostActive = active;
        

        // TODO: visuals, sounds etc
    }

    private void Start()
    {
        time = 0.0f;
    }


    public override void SetParentRigidbody(Rigidbody2D _rb)
    {
        parentRB = _rb;
    }

    private void FixedUpdate()
    {
        if (!boostActive || parentRB == null)
        {

            flameSpriteObject2.SetActive(false);
            flameSpriteObject1.SetActive(false);
            return;
        }

        float angle = transform.rotation.eulerAngles.z + 90.0f;
        Vector2 direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad));

        Debug.Log(angle + " " + direction);

        Debug.DrawRay(transform.position, direction * 100.0f, Color.cyan);

        parentRB.AddForceAtPosition(transform.up * boostForce, transform.position);
        

        if(GameManager.instance.State == GAME_STATE.SHIP)
        {
            Debug.Log("setting sprites");
            time += Time.deltaTime;
            if(time >= flameSwapTime)
            {
                flame1Active = !flame1Active;
                time = 0.0f;
            }
            flameSpriteObject1.SetActive(flame1Active);
            flameSpriteObject2.SetActive(!flame1Active);
        }
    }
}
