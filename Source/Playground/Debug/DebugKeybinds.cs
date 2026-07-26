extern alias Silksong;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using HornetInHallownest.Modules;
using HornetInHallownest.Util;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HornetInHallownest.Playground;

// B  - toggle infinite silk
// 8  - toggle collider height
// F9 - toggle per-frame state trace to a TSV
internal static class DebugKeybinds {
    private static GameObject? go;

    internal static void Install() {
        if (go != null) return;
        go = new GameObject("HornetInHallownest.DebugKeybinds");
        go.AddComponent<DebugKeybindsBehaviour>();
        Object.DontDestroyOnLoad(go);
    }

    internal static void Cleanup() {
        if (go != null) Object.Destroy(go);
        go = null;
    }

    internal static object ToggleTrace() => go!.GetComponent<DebugKeybindsBehaviour>().ToggleTrace();
}

internal sealed class DebugKeybindsBehaviour : MonoBehaviour {
    // F9 trace: Hornet's per-frame state (finer than the HTTP poll), written as a TSV on stop.
    private const string TracePath = "/tmp/hornet_trace_live.tsv";

    private bool infiniteSilk;
    private List<string>? traceBuf;
    private float traceT0;
    private bool tracing;

    private void Update() {
        if (Input.GetKeyDown(KeyCode.B)) {
            infiniteSilk = !infiniteSilk;
            Log.Debug($"[DebugKeybinds] infinite silk: {infiniteSilk}");
        }

        if (Input.GetKeyDown(KeyCode.Alpha8)) {
            var knightHeight = HornetSpawner.ToggleColliderHeight();
            Log.Debug($"[DebugKeybinds] collider height: {(knightHeight ? "Knight (1.28)" : "Hornet full (2.08)")}");
        }

        if (infiniteSilk) {
            var spd = Silksong::PlayerData.instance;
            if (spd.silk < spd.silkMax) spd.silk = spd.silkMax;
        }

        TraceTick();
    }

    internal object ToggleTrace() {
        if (!tracing) {
            tracing = true;
            traceT0 = Time.realtimeSinceStartup;
            traceBuf = new List<string> { "t\tscene\ttransState\theroState\tonGround\tcReq\taccept\tvx\tvy\tx\ty\tcamMode\tcamX\tcamY\tctX\tctY\tctMode" };
            Log.Debug("[Trace] recording started (F9 to stop)");
            return new { tracing };
        }

        tracing = false;
        File.WriteAllLines(TracePath, traceBuf!);
        var frames = traceBuf!.Count - 1;
        Log.Debug($"[Trace] wrote {frames} frames -> {TracePath}");
        traceBuf = null;
        return new { tracing, frames, path = TracePath };
    }

    private void TraceTick() {
        if (Input.GetKeyDown(KeyCode.F9)) ToggleTrace();

        if (!tracing) return;
        var hc = BundleSpike.Hornet;
        if (!hc) return;
        var p = hc.transform.position;
        var rb = hc.GetComponent<Rigidbody2D>();
        var v = rb ? rb.GetVelocity() : Vector2.zero;
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        var gc = GameCameras.instance;
        var cam = gc.cameraController.transform.position;
        var ct = gc.cameraTarget.transform.position;
        traceBuf!.Add(string.Format(CultureInfo.InvariantCulture,
            "{0:F2}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7:F1}\t{8:F1}\t{9:F1}\t{10:F1}\t{11}\t{12:F1}\t{13:F1}\t{14:F1}\t{15:F1}\t{16}",
            Time.realtimeSinceStartup - traceT0, scene, hc.transitionState, hc.hero_state,
            hc.cState.onGround, hc.controlReqlinquished, hc.acceptingInput, v.x, v.y, p.x, p.y,
            gc.cameraController.mode, cam.x, cam.y, ct.x, ct.y, gc.cameraTarget.mode));
    }
}
