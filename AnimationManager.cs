using System;
using System.Collections.Generic;
using System.Linq;
using Team17;
using UnityEngine;

namespace MyFirstPlugin;

public class AnimationManager : MonoBehaviour {
    public AnimationManager(IntPtr ptr) : base(ptr) {}

    // Static vars
    public static List<AnimatedObject> animatedObjects;

    // Fetches all GameObjects with an Animator component
    public static void Fetch() {
        animatedObjects = new List<AnimatedObject>();
        foreach (StaticRotator sr in FindObjectsOfType<StaticRotator>()) {
            animatedObjects.Add(new AnimatedObject(sr));
        }
    }

    public static void Zero() {
        foreach (AnimatedObject ao in animatedObjects) {
            ao.SetAnimationPosition(0f);
        }
    }
}

// Manages all moving and animated objects
public class AnimatedObject {

    // Private vars
    private int aoType; // 1 = StaticRotator, 2 = Animator
    private StaticRotator sr;
    private Animator a;

    // StaticRotator Constructor
    public AnimatedObject(StaticRotator sr) {
        this.sr = sr;
        this.aoType = 1;
    }

    // Sets it's normalized animation position
    public void SetAnimationPosition(float position) {
        if (aoType == 1) {

            if (sr.rb == null) {
                return;
            }

            // yeah i found the issue here, these rotations are quaternions not euler angles, so fix that shit when ur not sleepy
            float newRotX = sr.rb.rotation.x;
            if (sr.m_rotSpeed.x > 0f) {
                newRotX = sr.m_rotSpeed.x * position;
            }

            float newRotY = sr.rb.rotation.y;
            if (sr.m_rotSpeed.y > 0f) {
                newRotY = sr.m_rotSpeed.y * position;
            }

            float newRotZ = sr.rb.rotation.z;
            if (sr.m_rotSpeed.z > 0f) {
                newRotZ = sr.m_rotSpeed.z * position;
            }

            sr.rb.rotation = Quaternion.Euler(newRotX, newRotY, newRotZ);

        } else {

        }
    }

}