using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    public TextMeshProUGUI flowerText;
    public int value;
    private static int allFlowers = 0;
    private void Start()
    {
        flowerText = GameObject.FindWithTag("FlowerText").GetComponent<TextMeshProUGUI>();
        allFlowers = 0;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            //TriggerSignal();
            allFlowers += value;
            flowerText.text = allFlowers.ToString();
            Destroy(gameObject);
        }
    }

    /*public static event Action<GameObject> OnSignalSent;

    public void TriggerSignal()
    {
        OnSignalSent?.Invoke(gameObject);
    }*/
}
