using UnityEngine;

public class Keys : MonoBehaviour
{
    private bool keyFound;
    private Collider2D keyTrigger;
    private Collider2D doorTrigger;
    private Collider2D door;
    private void Start()
    {
        keyFound = false;
        keyTrigger = transform.Find("Key").GetComponent<Collider2D>();
        doorTrigger = transform.Find("Door").GetComponent<CircleCollider2D>();
        door = transform.Find("Door").GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Player") return;

        if(keyTrigger != null && keyTrigger.IsTouching(collision))
        {
            keyFound = true;
            Destroy(keyTrigger.gameObject);
        } else if (keyFound == true && doorTrigger.IsTouching(collision))
        {
            door.enabled = false;
        }
    }

}
