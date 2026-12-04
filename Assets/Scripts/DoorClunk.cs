using UnityEngine;

// Lecture 11: the clips call this through an Animation Event, so the sound is on the frame it belongs to:
// the latch as Door_Open starts (0.02 s), the thud as Door_Close meets the frame (0.58 s).
public class DoorClunk : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip latch, thud;

    public void Clunk(string what)
    {
        bool shut = what == "door-shut";
        AudioClip clip = shut ? thud : latch;
        if (source != null && clip != null) source.PlayOneShot(clip, shut ? 1f : 0.6f);
    }
}
