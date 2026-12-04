using UnityEngine;

// Lecture 11: a pickup that animates with arithmetic. Degrees a second, so it turns once every 4 s at any
// frame rate; a sine for the bob; a phase so a row of coins is not in step. No clip, no Animator.
public class PickupSpin : MonoBehaviour
{
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;
    [SerializeField] float bobPhase;
    [SerializeField] Transform visual;
    Vector3 restingPosition;

    void Awake()
    {
        if (visual == null) visual = transform;
        restingPosition = visual.localPosition;
    }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = restingPosition + Vector3.up * bob;
    }
}
