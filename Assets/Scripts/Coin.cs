using UnityEngine;

// The coin is only the pickup rule now; PickupSpin on it does the spin and the bob.
public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] AudioClip chime;
    [SerializeField] GameObject sparkle;   // a particle burst that destroys itself (Stop Action: Destroy)

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;   // the built-in Player tag, case-sensitive
        GameManager.Instance.AddScore(value);
        SfxPlayer.Instance.Play(chime);        // the SfxPlayer plays it, so it isn't cut off with the coin
        Instantiate(sparkle, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
