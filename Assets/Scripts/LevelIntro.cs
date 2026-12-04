using System.Collections;
using UnityEngine;

// Lecture 11: the level opens rather than appears. The sun comes up over 1.5 s and the door opens 0.9 s in,
// both on coroutines, so the player can move the whole time.
public class LevelIntro : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] float fadeSeconds = 1.5f;
    [SerializeField] DoorAnimator door;
    [SerializeField] float doorAtSeconds = 0.9f;

    void Start()
    {
        if (sun != null) StartCoroutine(Rise(sun.intensity));   // LevelLighting set the target in Awake
        if (door != null) StartCoroutine(OpenDoor());
    }

    IEnumerator Rise(float target)
    {
        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, target, t / fadeSeconds);
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true);                                       // the same call the E key uses
    }
}
