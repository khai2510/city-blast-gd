// Runtime bootstrap: press Play in ANY scene (even the empty default one) and the game builds itself.
using UnityEngine;

namespace CityBlast
{
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (Object.FindFirstObjectByType<Game>() != null) return;
            // the default scene's camera and light would fight ours
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) Object.Destroy(c.gameObject);
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) Object.Destroy(l.gameObject);
            var g = new GameObject("CityBlast");
            Object.DontDestroyOnLoad(g);
            g.AddComponent<Game>();
        }
    }
}
