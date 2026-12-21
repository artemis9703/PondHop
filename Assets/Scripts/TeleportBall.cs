using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class TeleportBall : MonoBehaviour
{
    public GameObject ball;
    public Collider2D ballCollider;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            ball.transform.position = new Vector3(66, 35, 0);
        }
    }
}