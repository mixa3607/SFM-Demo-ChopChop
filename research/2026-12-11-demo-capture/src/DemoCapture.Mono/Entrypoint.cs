using System;
using System.IO;
using System.Reflection;
using Sfm.DemoCapture;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Doorstop
{
    /// <summary>
    /// Unity Doorstop 4 entrypoint for the rebuilt Mono build.
    /// Waits for Assembly-CSharp to load, then attaches a persistent MonoBehaviour on first sceneLoaded.
    /// </summary>
    public static class Entrypoint
    {
        private static bool _hookedScene;
        private static bool _attached;

        public static void Start()
        {
            var outDir = Environment.GetEnvironmentVariable("SFM_DEMO_OUT_DIR");
            if (string.IsNullOrEmpty(outDir))
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(outDir);
                File.AppendAllText(Path.Combine(outDir, "doorstop-boot.log"),
                    "[" + DateTime.UtcNow.ToString("HH:mm:ss.fff") + "] Doorstop.Entrypoint.Start invoked\n");
            }
            catch
            {
                // Best-effort early boot trace
            }

            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
        }

        private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
        {
            if (_hookedScene)
            {
                return;
            }

            var name = args.LoadedAssembly.GetName().Name;
            if (string.Equals(name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase))
            {
                _hookedScene = true;
                AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
                HookSceneLoaded();
            }
        }

        // Separate method so UnityEngine.CoreModule isn't resolved before it's loaded
        private static void HookSceneLoaded()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (_attached)
            {
                return;
            }

            _attached = true;
            SceneManager.sceneLoaded -= OnSceneLoaded;

            var go = new GameObject("SfmDemoCaptureRunner");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<DemoCaptureMonoBehaviour>();
        }
    }

    internal sealed class DemoCaptureMonoBehaviour : MonoBehaviour
    {
        private DemoCaptureDriver _driver;

        private void Awake()
        {
            _driver = new DemoCaptureDriver();
        }

        private void Update()
        {
            if (_driver != null)
            {
                _driver.TickUpdate();
            }
        }

        private void LateUpdate()
        {
            if (_driver != null)
            {
                _driver.TickLateUpdate();
            }
        }
    }
}
