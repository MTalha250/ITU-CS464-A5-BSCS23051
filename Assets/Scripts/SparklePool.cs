using System.Collections.Generic;
using UnityEngine;

// Lecture 11: make once, move after. The pickup sparkles are made at the start of the level and reused, so
// collecting a coin no longer instantiates a particle system (and nothing is left for the GC to collect).
public class SparklePool : MonoBehaviour
{
    public static SparklePool Instance { get; private set; }

    [SerializeField] ParticleSystem prefab;
    [SerializeField] int prewarm = 8;
    readonly Stack<ParticleSystem> free = new Stack<ParticleSystem>();

    void Awake()
    {
        Instance = this;
        for (int i = 0; i < prewarm; i++) free.Push(Make());
    }

    public void Play(Vector3 position)
    {
        ParticleSystem item = free.Count > 0 ? free.Pop() : Make();
        item.transform.position = position;
        item.gameObject.SetActive(true);
        item.Play();
    }

    public void Return(ParticleSystem item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }

    ParticleSystem Make()
    {
        ParticleSystem item = Instantiate(prefab, transform);
        var main = item.main;
        main.stopAction = ParticleSystemStopAction.Callback;     // tell the pool instead of destroying itself
        item.gameObject.AddComponent<PooledSparkle>().Pool = this;
        item.gameObject.SetActive(false);
        return item;
    }
}
