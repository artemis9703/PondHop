using UnityEngine;
using TMPro;
using System;

public class Key : MonoBehaviour
{
    private void Start()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            TriggerSignal();
            Destroy(gameObject);
        }
    }

    public static event Action<GameObject> OnSignalSent;

    public void TriggerSignal()
    {
        OnSignalSent?.Invoke(gameObject);
    }
}
