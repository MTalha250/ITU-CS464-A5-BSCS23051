using TMPro;
using Unity.Profiling;
using UnityEngine;

// Lecture 11: what the Profiler says, on the HUD of a development build. Each line is a ProfilerRecorder
// reading a counter the Profiler already tracks. The text is rebuilt four times a second with SetText and
// numbers only, so the overlay doesn't allocate the garbage it measures.
public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;
    float smoothMs = 16.7f;
    float nextTextAt;

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        smoothMs += (Time.unscaledDeltaTime * 1000f - smoothMs) * 0.1f;
        if (Time.unscaledTime < nextTextAt) return;
        nextTextAt = Time.unscaledTime + 0.25f;                  // four labels a second
        label.SetText("{0:1} ms  ({1:0} fps)\nSetPass calls  {2:0}\nGC this frame  {3:0} B",
            smoothMs, 1000f / Mathf.Max(smoothMs, 0.1f), batches.LastValue, gcAlloc.LastValue);
    }
}
