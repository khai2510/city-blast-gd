// Runtime bootstrap: press Play in ANY scene (Assets/Scenes/Main.unity is empty on purpose) and the game builds itself.
using UnityEngine;

namespace CityBlast
{
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (Object.FindFirstObjectByType<App>() != null) return;
            // a scene's own camera / light would fight ours
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) Object.Destroy(c.gameObject);
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) Object.Destroy(l.gameObject);
            foreach (var a in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) Object.Destroy(a);
            var g = new GameObject("CityBlast");
            Object.DontDestroyOnLoad(g);
            g.AddComponent<App>();
        }
    }
}
