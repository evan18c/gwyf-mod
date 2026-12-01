using System;
using Team17;
using UnityEngine;

namespace MyFirstPlugin;

public class ModSpeedrun : MonoBehaviour {
    public ModSpeedrun(IntPtr ptr) : base(ptr) {}

    // Private vars
    private static Rect windowRect = new Rect(100, 100, 250, 250);

    // TAS Variables
    private static ModState modState = ModState.MENU;

    // MENU Window Variables
    private static string menuPath = "...";

    void OnGUI() {
        windowRect = GUI.Window(1008, windowRect, (GUI.WindowFunction)DrawWindow, "Tool Assisted Speedrun");
    }

    public static void DrawWindow(int id) {

        // Menu
        if (modState == ModState.MENU) {
            GUILayout.Label("File Path: (tas/...)");
            menuPath = GUILayout.TextField(menuPath);
            if (GUILayout.Button("Load")) {

            }
        }

        GUI.DragWindow(new Rect(0, 0, 250, 20));
    }

    public static void Load() {
        
    }
}

public enum ModState {
    INACTIVE,
    MENU,
    WAITING,
    PLAYING
}