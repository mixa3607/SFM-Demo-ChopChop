using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace Sfm.DemoCapture
{
    [BepInPlugin("sfm.research.democapture", "SFM Demo Capture (IL2CPP)", "0.1.0")]
    public sealed class Plugin : BasePlugin
    {
        private DemoCaptureDriver _driver;

        public override void Load()
        {
            _driver = new DemoCaptureDriver();
            if (!_driver.IsEnabled)
            {
                Log.LogInfo("SFM_DEMO_OUT_DIR not set; DemoCapture idle.");
                return;
            }

            DemoCaptureBehaviour.Driver = _driver;
            AddComponent<DemoCaptureBehaviour>();
            Log.LogInfo("SFM DemoCapture IL2CPP driver active.");
        }

        private sealed class DemoCaptureBehaviour : MonoBehaviour
        {
            internal static DemoCaptureDriver Driver;

            private void Update()
            {
                if (Driver != null)
                {
                    Driver.TickUpdate();
                }
            }

            private void LateUpdate()
            {
                if (Driver != null)
                {
                    Driver.TickLateUpdate();
                }
            }
        }
    }
}
