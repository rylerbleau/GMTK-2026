using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float bulletLifetime;
    private float timeTilDeath;

    private void Start()
    {
        timeTilDeath = bulletLifetime;
    }

    private void FixedUpdate()
    {
        timeTilDeath -= Time.deltaTime;
        if (timeTilDeath < 0)
        {
            Destroy(gameObject);
        }
    }
}
