using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    private TextMeshProUGUI flowerText;
    public int value;
    private void Start()
    {
        flowerText = GameObject.FindWithTag("FlowerText").GetComponent<TextMeshProUGUI>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.coins += value;
            flowerText.text = player.coins.ToString();
            Destroy(gameObject);
        }
    }
}
