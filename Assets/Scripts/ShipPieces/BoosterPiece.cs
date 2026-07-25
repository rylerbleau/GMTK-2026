using UnityEngine;
using UnityEngine.UI;

public class BoosterPiece : PieceBase
{

    private bool boostActive;
    private float boostForce = 1.0f;

    Rigidbody2D parentRB;
    public override void ActivatePiece(bool active)
    {
        boostActive = active;
        

        // TODO: visuals, sounds etc
    }

 
    public override void SetParentRigidbody(Rigidbody2D _rb)
    {
        parentRB = _rb;
    }

    private void FixedUpdate()
    {
        if (!boostActive || parentRB == null) return;

        float angle = transform.rotation.eulerAngles.z + 90.0f;
        Vector2 direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad));

        Debug.Log(angle + " " + direction);

        Debug.DrawRay(transform.position, direction * 100.0f, Color.cyan);

        parentRB.AddForceAtPosition(transform.up * boostForce, transform.position);
        

    }
}
