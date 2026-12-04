using System;
using System.Collections;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

// My measuring tool for the development build. Start the build with -bench <level> -out <file> and it loads that
// level, waits 2 s for it to settle, then records 600 frames while the player is moved onto a coin every 30 frames
// (so pickups happen; -still leaves the player at the start, for a clean screenshot), and writes the average frame, the worst frame, SetPass calls and GC bytes to the file.
// VSync is off for the run, so the numbers are what a frame costs rather than the screen's refresh.
public class Bench : MonoBehaviour
{
    const int Frames = 600;
    int level;
    string outPath, shotPath;
    bool still;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-bench");
        if (i < 0 || i + 1 >= args.Length) return;
        Application.runInBackground = true;      // a Mac build pauses when its window isn't focused
        var b = new GameObject("Bench").AddComponent<Bench>();
        DontDestroyOnLoad(b.gameObject);
        b.level = int.Parse(args[i + 1]);
        b.outPath = Arg(args, "-out");
        b.shotPath = Arg(args, "-shot");
        b.still = Array.IndexOf(args, "-still") >= 0;
    }

    static string Arg(string[] args, string name)
    {
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    IEnumerator Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        SceneManager.LoadScene(level);
        yield return null;
        yield return new WaitForSecondsRealtime(2f);

        var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        var coins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        var coinPositions = new Vector3[coins.Length];
        for (int c = 0; c < coins.Length; c++) coinPositions[c] = coins[c].transform.position;
        var player = GameObject.FindWithTag("Player").GetComponent<Rigidbody>();
        var times = new float[Frames];
        long batchSum = 0, gcSum = 0, gcMax = 0;
        int gcFrames = 0, next = 0;

        for (int f = 0; f < Frames; f++)
        {
            if (!still && f % 30 == 0 && next < coinPositions.Length)
            {
                player.position = coinPositions[next++];
                player.linearVelocity = Vector3.zero;
            }
            yield return null;
            times[f] = Time.unscaledDeltaTime * 1000f;
            batchSum += batches.LastValue;
            long g = gc.LastValue;
            gcSum += g;
            if (g > 0) gcFrames++;
            if (g > gcMax) gcMax = g;
        }

        float sum = 0f, worst = 0f;
        int worstAt = 0;
        for (int f = 0; f < Frames; f++)
        {
            sum += times[f];
            if (times[f] > worst) { worst = times[f]; worstAt = f; }
        }
        string report = $"level {level}\nframes {Frames}\naverage {sum / Frames:F2} ms\nworst {worst:F2} ms at frame {worstAt}\n" +
                        $"setpass {batchSum / Frames}\nGC total {gcSum} B over {gcFrames} frames, biggest {gcMax} B\npickups {next}\n";
        Debug.Log("BENCH\n" + report);
        if (outPath != null) File.WriteAllText(outPath, report);
        batches.Dispose();
        gc.Dispose();
        if (shotPath != null)
        {
            ScreenCapture.CaptureScreenshot(shotPath);
            yield return new WaitForSecondsRealtime(1f);
        }
        Application.Quit();
    }
}
