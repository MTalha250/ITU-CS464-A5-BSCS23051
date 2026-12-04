using UnityEngine;
using UnityEngine.InputSystem;

// Lecture 11: the script decides when, the Animator Controller decides how. One bool, Open, is the
// whole interface; the swing, its ease and its overshoot live in the two clips.
public class DoorAnimator : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");   // hashed once, not per call

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;
    [SerializeField] bool oneWay;
    float leftAt = -1f;
    bool wasNear;                         // only close behind a player who came through

    public bool IsOpen { get; private set; }

    void Reset() => animator = GetComponent<Animator>();

    void Start()
    {
        if (player == null) player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null || animator == null) return;
        bool away = Vector3.SqrMagnitude(player.position - transform.position) > range * range;
        if (!IsOpen)
        {
            var keyboard = Keyboard.current;
            if (!away && keyboard != null && keyboard.eKey.wasPressedThisFrame) SetOpen(true);
            return;
        }
        if (oneWay) return;
        if (!away) { wasNear = true; leftAt = -1f; return; }
        if (!wasNear) return;             // opened from afar (the intro): wait for the player
        if (leftAt < 0f) { leftAt = Time.time; return; }
        if (Time.time - leftAt >= closeDelay) SetOpen(false);
    }

    // every way of opening the door comes through here: the E key and the level intro
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        if (!value) wasNear = false;
        animator.SetBool(OpenId, value);
    }
}
