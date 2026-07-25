using UnityEngine;

public class LevelTarget : MonoBehaviour
{
    


    private void OnTriggerEnter2D(Collider2D collision)
    {

        
        if (!collision.CompareTag("PlayerBullet")) return;

        LevelManager.instance.LevelTargetHit();
        this.gameObject.SetActive(false);
    }
}
