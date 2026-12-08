using UnityEngine;
using TMPro;
using System;

public class Coin : MonoBehaviour
{
    public TextMeshProUGUI flowerText;
    public int value;
    private void Start()
    {
        flowerText = GameObject.FindWithTag("FlowerText").GetComponent<TextMeshProUGUI>();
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
