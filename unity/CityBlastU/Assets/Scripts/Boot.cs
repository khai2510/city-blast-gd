// Runtime bootstrap: press Play in ANY scene (Assets/Scenes/Main.unity is empty on purpose) and the game builds itself.
using UnityEngine;

namespace CityBlast
{
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (App.I != null) return;
            // a scene's own camera / light / listener would fight ours
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var go in scene.GetRootGameObjects())
            {
                foreach (var c in go.GetComponentsInChildren<Camera>(true)) Object.Destroy(c.gameObject);
                foreach (var l in go.GetComponentsInChildren<Light>(true)) Object.Destroy(l.gameObject);
                foreach (var a in go.GetComponentsInChildren<AudioListener>(true)) Object.Destroy(a);
            }
            var g = new GameObject("CityBlast");
            Object.DontDestroyOnLoad(g);
            g.AddComponent<App>();
        }
    }
}
