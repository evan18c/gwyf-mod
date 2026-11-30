using System;
using Team17;
using UnityEngine;

namespace MyFirstPlugin;

public class ModExactShot : MonoBehaviour {
    public ModExactShot(IntPtr ptr) : base(ptr) {}

    // Private vars
    private static Rect windowRect = new Rect(800, 700, 250, 175);

    // Fields
    private static string powerField = "0";
    private static string angleField = "0";

    void OnGUI() {
        if (State.isInGame && State.isPaused) {
            windowRect = GUI.Window(1007, windowRect, (GUI.WindowFunction)DrawWindow, "Exact Shot");
        }
    }

    public static void DrawWindow(int id) {
        GUILayout.Label("Power:");
        powerField = GUILayout.TextField(powerField);
        GUILayout.Label("Angle:");
        angleField = GUILayout.TextField(angleField);
        GUI.DragWindow(new Rect(0, 0, 250, 20));
        if (GUILayout.Button("Shoot")) {
            Shoot();
        }
    }

    public static void Shoot() {
        float power = float.Parse(powerField);
        float angle = float.Parse(angleField);
        ModReuseLastShot.Shoot(power, new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)));
    }
}