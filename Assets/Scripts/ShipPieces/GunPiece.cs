using UnityEngine;

public class GunPiece : PieceBase
{

    private Rigidbody2D parentRB;
    [SerializeField] private float bulletSpawnOffset;
    [SerializeField] private float bulletInitialVel;
    [SerializeField] private GameObject bulletPrefab;




    public override void ActivatePiece(bool active)
    {
        if (!active) return;

        FireGun();
        Debug.Log("Gun Fire");
        // TODO: visuals, sounds etc
    }


    public void FireGun()
    {
        Vector2 additiveVel = -transform.up * bulletInitialVel;
        GameObject bullet = Instantiate(bulletPrefab, transform.position + (-transform.up * bulletSpawnOffset), Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = parentRB.linearVelocity + additiveVel;

    }

    public override void SetParentRigidbody(Rigidbody2D _rb)
    {
        parentRB = _rb;
    }

}