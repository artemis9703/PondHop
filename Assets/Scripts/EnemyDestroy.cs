using UnityEngine;

public class EnemyDestroy : MonoBehaviour
{
    private void onTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
    }
}
