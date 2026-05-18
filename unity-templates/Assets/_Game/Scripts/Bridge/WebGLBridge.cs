using System.Runtime.InteropServices;
using UnityEngine;

public class WebGLBridge : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void SendRaceResultToJS(string json);

    public static void SendRaceResult(string json)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendRaceResultToJS(json);
#else
        Debug.Log("[WebGLBridge] " + json);
#endif
    }

    public void ReceiveCarColor(string color)
    {
        Debug.Log("[WebGLBridge] ReceiveCarColor: " + color);
        // Unity Editor setup required:
        // Wire this to your car material/color selector in the real Unity project.
    }
}
