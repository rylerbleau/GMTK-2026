using UnityEngine;

public class GunPiece : PieceBase
{

    Rigidbody2D parentRB;
    [SerializeField] private Vector3 bulletSpawnOffset;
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
        GameObject bullet = Instantiate(bulletPrefab, transform.position + bulletSpawnOffset, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * bulletInitialVel;

    }

    public override void SetParentRigidbody(Rigidbody2D _rb)
    {
        parentRB = _rb;
    }
}
