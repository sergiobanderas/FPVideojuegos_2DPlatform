using UnityEngine;

public class CoinPickUp : MonoBehaviour
{
    [SerializeField] private int coinValue = 100; // The value of the coin
    [SerializeField] private AudioClip coinSound; // Sound effect for collecting the coin


    bool isCollected = false; // Flag to prevent multiple collections

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isCollected && collision.CompareTag("Player"))
        {
            isCollected = true; // Mark the coin as collected
            GameManager.Instance.Score += coinValue; // Increase the score            
            GameManager.Instance.RefreshGameHUD(); // Update the HUD to reflect the new score

            AudioSource.PlayClipAtPoint(coinSound, transform.position); // Play the coin collection sound

            //TODO Coin Sound Effect

            gameObject.SetActive(false); // Optionally deactivate the coin instead of destroying it

            Invoke(nameof(DestroyCoin), 0.1f); // Destroy the coin object after a short delay
        }
    }

    private void DestroyCoin()
    {
        Destroy(gameObject);
    }

}
