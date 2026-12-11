using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Rujukan scene untuk langkah cutscene: titik tujuan, aktor, lampu, prefab efek, dan event bernama.
    public class CutsceneContext
    {
        public readonly Dictionary<string, Transform> Anchors = new Dictionary<string, Transform>();
        public readonly Dictionary<string, GameObject> Actors = new Dictionary<string, GameObject>();
        public readonly Dictionary<string, Light2D> Lights = new Dictionary<string, Light2D>();
        public readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();
        public CameraFollow Camera;
        public CameraShake Shake;
        public event Action<string> Invoked;

        internal CutscenePlayer Player; // diisi pemutar: kanvas letterbox, dialog, flash, fade

        public void Invoke(string key) => Invoked?.Invoke(key);

        public Vector3 Point(string key) =>
            Anchors.TryGetValue(key, out var t) && t != null ? t.position
            : Actors.TryGetValue(key, out var a) && a != null ? a.transform.position : Vector3.zero;
    }
}
