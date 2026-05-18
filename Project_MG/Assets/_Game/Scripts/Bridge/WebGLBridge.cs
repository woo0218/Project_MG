using System.Runtime.InteropServices;
using UnityEngine;

public static class WebGLBridge
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendRaceResultToJS(string json);
#endif

    public static void SendRaceResult(string json)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendRaceResultToJS(json);
#else
        Debug.Log("[WebGLBridge] Race result JSON: " + json);
#endif
    }
}
