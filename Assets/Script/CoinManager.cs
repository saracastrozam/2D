using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    private int coinRecolet;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            coinRecolet += 1;
            Debug.Log(coinRecolet);
        }
    }

  

}
