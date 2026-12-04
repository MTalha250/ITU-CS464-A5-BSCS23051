using UnityEngine;

// The coin is only the pickup rule; PickupSpin on it does the spin and the bob.
// Collecting it switches it off and borrows a sparkle from the pool, so nothing is created or destroyed.
public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] AudioClip chime;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;   // the built-in Player tag, case-sensitive
        GameManager.Instance.AddScore(value);
        SfxPlayer.Instance.Play(chime);        // the SfxPlayer plays it, so it isn't cut off with the coin
        SparklePool.Instance.Play(transform.position);
        gameObject.SetActive(false);
    }
}
