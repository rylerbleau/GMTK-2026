using UnityEngine;

public class LevelTarget : MonoBehaviour
{
    public delegate void OnColliderTriggered();
    public OnColliderTriggered onColliderTriggered;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("PlayerBullet")) return;
        
        onColliderTriggered?.Invoke();
    }
}
