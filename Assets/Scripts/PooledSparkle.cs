using UnityEngine;

// Sits on each pooled sparkle: when its burst finishes, it goes back to the pool instead of being destroyed.
public class PooledSparkle : MonoBehaviour
{
    public SparklePool Pool;
    ParticleSystem ps;

    void Awake() => ps = GetComponent<ParticleSystem>();
    void OnParticleSystemStopped() => Pool.Return(ps);
}
