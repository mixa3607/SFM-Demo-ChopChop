using System;
using System.IO;
using System.Reflection;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace Sfm.DemoCapture
{
    /// <summary>
    /// Deterministic frame-locked capture driver shared between Original (IL2CPP) and Rebuilt (Mono).
    /// Driven via environment variables:
    ///   SFM_DEMO_OUT_DIR  - output directory for PNG frames and capture.log (required to activate)
    ///   SFM_DEMO_LABEL    - label for log lines ("original" or "rebuilt")
    ///   SFM_DEMO_FPS      - capture framerate (default 60)
    /// </summary>
    public sealed class DemoCaptureDriver
    {
        private enum Phase
        {
            Disabled,
            WaitForMainMenu,
            SettleMainMenu,
            RecordMainMenu,
            WaitForBeach,
            SettleBeach,
            RecordBeach,
            FlushAndQuit,
            Done
        }

        private const int TargetWidth = 1280;
        private const int TargetHeight = 720;

        private const float MenuSettleSeconds = 1.5f;
        private const float MenuClipSeconds = 2.0f;

        private const float BeachSettleSeconds = 2.0f;
        private const float BeachClipSeconds = 14.0f;

        private readonly string _outDir;
        private readonly string _label;
        private readonly int _fps;
        private readonly string _menuDir;
        private readonly string _beachDir;
        private readonly string _logPath;

        private Phase _phase;
        private int _phaseFrames;
        private int _clipFrame;
        private int _menuSettleTarget;
        private int _menuFramesTarget;
        private int _beachSettleTarget;
        private int _beachFramesTarget;
        private string _lastCapturedPath;
        private float _flushStartRealTime;

        private Protagonist _protagonist;
        private CameraManager _cameraManager;
        private InputReader _inputReader;
        private float _camBaseY;

        // Track discrete event edges on the Beach timeline
        private int _timelineStep;

        public DemoCaptureDriver()
        {
            _outDir = Environment.GetEnvironmentVariable("SFM_DEMO_OUT_DIR") ?? string.Empty;
            _label = Environment.GetEnvironmentVariable("SFM_DEMO_LABEL") ?? "unknown";
            var fpsRaw = Environment.GetEnvironmentVariable("SFM_DEMO_FPS");
            if (!int.TryParse(fpsRaw, out _fps) || _fps < 10 || _fps > 120)
            {
                _fps = 60;
            }

            if (string.IsNullOrEmpty(_outDir))
            {
                _phase = Phase.Disabled;
                return;
            }

            Directory.CreateDirectory(_outDir);
            _menuDir = Path.Combine(_outDir, "clip1_menu");
            _beachDir = Path.Combine(_outDir, "clip2_beach");
            Directory.CreateDirectory(_menuDir);
            Directory.CreateDirectory(_beachDir);
            _logPath = Path.Combine(_outDir, "capture.log");

            _menuSettleTarget = Mathf.RoundToInt(MenuSettleSeconds * _fps);
            _menuFramesTarget = Mathf.RoundToInt(MenuClipSeconds * _fps);
            _beachSettleTarget = Mathf.RoundToInt(BeachSettleSeconds * _fps);
            _beachFramesTarget = Mathf.RoundToInt(BeachClipSeconds * _fps);
            _phase = Phase.WaitForMainMenu;

            Log("Initialized driver: label=" + _label + ", fps=" + _fps + ", out=" + _outDir);
            NormalizeDisplay();
        }

        public bool IsEnabled => _phase != Phase.Disabled;

        private void NormalizeDisplay()
        {
            try
            {
                Application.runInBackground = true;
                QualitySettings.vSyncCount = 0;
                var qualityCount = QualitySettings.names != null ? QualitySettings.names.Length : 0;
                if (qualityCount > 0)
                {
                    QualitySettings.SetQualityLevel(qualityCount - 1, true);
                }

                if (Screen.width != TargetWidth || Screen.height != TargetHeight || Screen.fullScreen)
                {
                    Screen.SetResolution(TargetWidth, TargetHeight, FullScreenMode.Windowed);
                }

                Cursor.visible = false;
            }
            catch (Exception ex)
            {
                Log("NormalizeDisplay warning: " + ex);
            }
        }

        public void TickUpdate()
        {
            if (_phase == Phase.Disabled || _phase == Phase.Done)
            {
                return;
            }

            try
            {
                Cursor.visible = false;
                switch (_phase)
                {
                    case Phase.WaitForMainMenu:
                        UpdateWaitForMainMenu();
                        break;
                    case Phase.SettleMainMenu:
                        UpdateSettleMainMenu();
                        break;
                    case Phase.RecordMainMenu:
                        UpdateRecordMainMenu();
                        break;
                    case Phase.WaitForBeach:
                        UpdateWaitForBeach();
                        break;
                    case Phase.SettleBeach:
                        UpdateSettleBeach();
                        break;
                    case Phase.RecordBeach:
                        UpdateRecordBeach();
                        break;
                    case Phase.FlushAndQuit:
                        UpdateFlushAndQuit();
                        break;
                }
            }
            catch (Exception ex)
            {
                Log("FATAL in phase " + _phase + ": " + ex);
                _phase = Phase.FlushAndQuit;
                _flushStartRealTime = Time.realtimeSinceStartup;
            }
        }

        public void TickLateUpdate()
        {
            if (_phase == Phase.RecordMainMenu)
            {
                var path = Path.Combine(_menuDir, string.Format("frame_{0:D5}.png", _clipFrame));
                ScreenCapture.CaptureScreenshot(path);
                _lastCapturedPath = path;
                _clipFrame++;
            }
            else if (_phase == Phase.RecordBeach)
            {
                var path = Path.Combine(_beachDir, string.Format("frame_{0:D5}.png", _clipFrame));
                ScreenCapture.CaptureScreenshot(path);
                _lastCapturedPath = path;
                _clipFrame++;
            }
        }

        private void UpdateWaitForMainMenu()
        {
            Time.captureFramerate = 0;
            var activeScene = SceneManager.GetActiveScene().name;
            if (!string.Equals(activeScene, "MainMenu", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var mainMenu = UnityEngine.Object.FindObjectOfType<UIMainMenu>();
            var startGame = UnityEngine.Object.FindObjectOfType<StartGame>();
            if (mainMenu == null || startGame == null)
            {
                return;
            }

            NormalizeDisplay();
            UnityEngine.Random.InitState(1337);
            Time.captureFramerate = _fps;
            _phaseFrames = 0;
            _phase = Phase.SettleMainMenu;
            Log("MainMenu active (" + Screen.width + "x" + Screen.height + "). Settling for " + _menuSettleTarget + " frames...");
        }

        private void UpdateSettleMainMenu()
        {
            _phaseFrames++;
            if (_phaseFrames >= _menuSettleTarget)
            {
                _clipFrame = 0;
                _phase = Phase.RecordMainMenu;
                Log("Recording clip1_menu (" + _menuFramesTarget + " frames)...");
            }
        }

        private void UpdateRecordMainMenu()
        {
            if (_clipFrame < _menuFramesTarget)
            {
                return;
            }

            Log("Finished clip1_menu (" + _clipFrame + " frames). Requesting Beach load...");
            Time.captureFramerate = 0;
            TriggerNewGameInMemory();
            _phaseFrames = 0;
            _phase = Phase.WaitForBeach;
        }

        private void TriggerNewGameInMemory()
        {
            var startGame = UnityEngine.Object.FindObjectOfType<StartGame>();
            if (startGame == null)
            {
                throw new InvalidOperationException("StartGame not found in MainMenu");
            }

            var saveSystem = GetMemberValue(startGame, "_saveSystem") as SaveSystem;
            var locationsToLoad = GetMemberValue(startGame, "_locationsToLoad") as GameSceneSO;
            var loadLocation = GetMemberValue(startGame, "_loadLocation") as LoadEventChannelSO;

            if (saveSystem != null)
            {
                // Reset inventory & questlines in memory WITHOUT overwriting user's save.chop on disk
                saveSystem.SetNewGameData();
            }

            if (loadLocation == null || locationsToLoad == null)
            {
                throw new InvalidOperationException("StartGame missing _loadLocation or _locationsToLoad");
            }

            loadLocation.RaiseEvent(locationsToLoad, false, true);
        }

        private void UpdateWaitForBeach()
        {
            Time.captureFramerate = 0;
            var activeScene = SceneManager.GetActiveScene().name;
            if (!string.Equals(activeScene, "Beach", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var protagonist = UnityEngine.Object.FindObjectOfType<Protagonist>();
            var cameraManager = UnityEngine.Object.FindObjectOfType<CameraManager>();
            if (protagonist == null || cameraManager == null)
            {
                return;
            }

            _protagonist = protagonist;
            _cameraManager = cameraManager;
            _inputReader = cameraManager.inputReader;
            if (_inputReader == null)
            {
                _inputReader = GetMemberValue(protagonist, "_inputReader") as InputReader;
            }

            // Stop any intro cutscene so both builds start in identical interactive Gameplay state
            StopAllCutscenes();

            if (_inputReader != null)
            {
                _inputReader.EnableGameplayInput();
            }

            var gameManager = UnityEngine.Object.FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                var gameState = GetMemberValue(gameManager, "_gameState") as GameStateSO;
                if (gameState != null)
                {
                    gameState.UpdateGameState(GameState.Gameplay);
                }
            }

            // Position Hamlet on the wide open sunlit main beach near PotOverFire (campfire, ocean bay, palms & cliffs)
            PlaceProtagonistOnMainBeach();

            // Lock CinemachineFreeLook to WorldSpace so m_XAxis is an absolute compass angle (0 deg drift across runs/FPS)
            ResetCameraAngle(30f, 0.40f);

            UnityEngine.Random.InitState(4242);
            Time.captureFramerate = _fps;
            _phaseFrames = 0;
            _phase = Phase.SettleBeach;
            Log("Beach ready. Player pos=" + FormatVec(_protagonist.transform.position) + ". Settling " + _beachSettleTarget + " frames...");
        }

        private void PlaceProtagonistOnMainBeach()
        {
            if (_protagonist == null)
            {
                return;
            }

            var pot = GameObject.Find("PotOverFire");
            if (pot == null)
            {
                Log("PotOverFire not found; keeping default spawn.");
                return;
            }

            var potPos = pot.transform.position;
            Log("Found PotOverFire at " + FormatVec(potPos) + " forward=" + FormatVec(pot.transform.forward));

            // Stand ~5m away from PotOverFire on open flat sand, looking toward the campfire, palms & bay
            var candidate = potPos + new Vector3(-4.5f, 0f, -4.0f);
            if (Physics.Raycast(candidate + Vector3.up * 15f, Vector3.down, out var hit, 40f))
            {
                candidate = hit.point + Vector3.up * 0.1f;
            }
            else
            {
                candidate.y = potPos.y + 0.1f;
            }

            var cc = _protagonist.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }

            _protagonist.transform.position = candidate;
            var lookDir = potPos - candidate;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                _protagonist.transform.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            }

            if (cc != null)
            {
                cc.enabled = true;
            }
        }

        private void StopAllCutscenes()
        {
            try
            {
                var triggers = UnityEngine.Object.FindObjectsOfType<CutsceneTrigger>();
                if (triggers != null)
                {
                    foreach (var t in triggers)
                    {
                        if (t != null)
                        {
                            t.enabled = false;
                        }
                    }
                }

                var directors = UnityEngine.Object.FindObjectsOfType<PlayableDirector>();
                if (directors != null)
                {
                    foreach (var d in directors)
                    {
                        if (d != null && d.state == PlayState.Playing)
                        {
                            d.Stop();
                            Log("Stopped PlayableDirector: " + d.gameObject.name);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("StopAllCutscenes warning: " + ex.Message);
            }
        }

        private void ResetCameraAngle(float xAxis, float yAxis)
        {
            if (_cameraManager == null || _cameraManager.freeLookVCam == null)
            {
                return;
            }

            var vcam = _cameraManager.freeLookVCam;
            vcam.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;

            var x = vcam.m_XAxis;
            x.Value = xAxis;
            x.m_InputAxisValue = 0f;
            vcam.m_XAxis = x;

            var y = vcam.m_YAxis;
            y.Value = yAxis;
            y.m_InputAxisValue = 0f;
            vcam.m_YAxis = y;

            _cameraManager.SetupProtagonistVirtualCamera();
            vcam.PreviousStateIsValid = false;
        }

        private void UpdateSettleBeach()
        {
            // Keep cutscenes suppressed and hold exact WorldSpace camera angle during settle
            // so Cinemachine damping converges identically before frame 0 of RecordBeach.
            if (_phaseFrames == 1 || _phaseFrames == 15)
            {
                StopAllCutscenes();
                if (_inputReader != null)
                {
                    _inputReader.EnableGameplayInput();
                }
            }

            if (_cameraManager != null && _cameraManager.freeLookVCam != null)
            {
                var vcam = _cameraManager.freeLookVCam;
                vcam.m_BindingMode = CinemachineTransposer.BindingMode.WorldSpace;

                var x = vcam.m_XAxis;
                x.m_InputAxisValue = 0f;
                x.Value = 30f;
                vcam.m_XAxis = x;

                var y = vcam.m_YAxis;
                y.m_InputAxisValue = 0f;
                y.Value = 0.40f;
                vcam.m_YAxis = y;
            }

            _phaseFrames++;
            if (_phaseFrames >= _beachSettleTarget)
            {
                _camBaseY = 0.40f;
                _clipFrame = 0;
                _timelineStep = 0;
                _phase = Phase.RecordBeach;
                Log("Recording clip2_beach (" + _beachFramesTarget + " frames) from pos=" + FormatVec(_protagonist.transform.position)
                    + " camX=" + _cameraManager.freeLookVCam.m_XAxis.Value.ToString("F2"));
            }
        }

        private void UpdateRecordBeach()
        {
            if (_clipFrame >= _beachFramesTarget)
            {
                SendMove(Vector2.zero);
                InvokeInputAction("StoppedRunning");
                Log("Finished clip2_beach (" + _clipFrame + " frames). Final pos=" + FormatVec(_protagonist.transform.position));
                Time.captureFramerate = 0;
                _flushStartRealTime = Time.realtimeSinceStartup;
                _phase = Phase.FlushAndQuit;
                return;
            }

            float t = _clipFrame / (float)_fps;

            // Smooth deterministic camera orbit curve over the 14s gameplay clip
            ApplyCameraCurve(t);

            // Discrete gameplay choreography
            // Step 0 -> 1 at t >= 1.50s: Start running forward along the sunlit sandy beach
            if (_timelineStep == 0 && t >= 1.50f)
            {
                _timelineStep = 1;
                InvokeInputAction("StartedRunning");
                SendMove(new Vector2(0f, 1f));
                Log("t=" + t.ToString("F2") + " Start run forward, pos=" + FormatVec(_protagonist.transform.position)
                    + " camX=" + _cameraManager.freeLookVCam.m_XAxis.Value.ToString("F2"));
            }
            // Step 1 -> 2 at t >= 4.00s: Jump mid-run
            else if (_timelineStep == 1 && t >= 4.00f)
            {
                _timelineStep = 2;
                InvokeInputAction("JumpEvent");
                Log("t=" + t.ToString("F2") + " Jump start, pos=" + FormatVec(_protagonist.transform.position)
                    + " camX=" + _cameraManager.freeLookVCam.m_XAxis.Value.ToString("F2"));
            }
            // Step 2 -> 3 at t >= 4.40s: Release jump
            else if (_timelineStep == 2 && t >= 4.40f)
            {
                _timelineStep = 3;
                InvokeInputAction("JumpCanceledEvent");
            }
            // Step 3 -> 4 at t >= 5.10s: Gentle steer slightly inland
            else if (_timelineStep == 3 && t >= 5.10f)
            {
                _timelineStep = 4;
                SendMove(new Vector2(0.25f, 0.95f));
            }
            // Step 4 -> 5 at t >= 6.10s: Stop and prepare melee showcase
            else if (_timelineStep == 4 && t >= 6.10f)
            {
                _timelineStep = 5;
                InvokeInputAction("StoppedRunning");
                SendMove(Vector2.zero);
                Log("t=" + t.ToString("F2") + " Stop for combat combo, pos=" + FormatVec(_protagonist.transform.position)
                    + " camX=" + _cameraManager.freeLookVCam.m_XAxis.Value.ToString("F2"));
            }
            // Step 5 -> 6 at t >= 6.35s: Attack 1
            else if (_timelineStep == 5 && t >= 6.35f)
            {
                _timelineStep = 6;
                InvokeInputAction("AttackEvent");
            }
            else if (_timelineStep == 6 && t >= 6.50f)
            {
                _timelineStep = 7;
                InvokeInputAction("AttackCanceledEvent");
            }
            // Step 7 -> 8 at t >= 7.00s: Attack 2
            else if (_timelineStep == 7 && t >= 7.00f)
            {
                _timelineStep = 8;
                InvokeInputAction("AttackEvent");
            }
            else if (_timelineStep == 8 && t >= 7.15f)
            {
                _timelineStep = 9;
                InvokeInputAction("AttackCanceledEvent");
            }
            // Step 9 -> 10 at t >= 7.65s: Attack 3
            else if (_timelineStep == 9 && t >= 7.65f)
            {
                _timelineStep = 10;
                InvokeInputAction("AttackEvent");
            }
            else if (_timelineStep == 10 && t >= 7.80f)
            {
                _timelineStep = 11;
                InvokeInputAction("AttackCanceledEvent");
            }
            // Step 11 -> 12 at t >= 8.30s: Open Inventory UI (Addressables + Localization showcase)
            else if (_timelineStep == 11 && t >= 8.30f)
            {
                _timelineStep = 12;
                InvokeInputAction("OpenInventoryEvent");
                Log("t=" + t.ToString("F2") + " Open Inventory");
            }
            // Step 12 -> 13 at t >= 9.50s: Switch inventory tab
            else if (_timelineStep == 12 && t >= 9.50f)
            {
                _timelineStep = 13;
                InvokeInputFloat("TabSwitched", 1f);
                Log("t=" + t.ToString("F2") + " Switch Inventory Tab");
            }
            // Step 13 -> 14 at t >= 10.70s: Close Inventory UI
            else if (_timelineStep == 13 && t >= 10.70f)
            {
                _timelineStep = 14;
                InvokeInputAction("CloseInventoryEvent");
                Log("t=" + t.ToString("F2") + " Close Inventory");
            }
            // Step 14 -> 15 at t >= 11.10s: Final sprint arc along beach
            else if (_timelineStep == 14 && t >= 11.10f)
            {
                _timelineStep = 15;
                InvokeInputAction("StartedRunning");
                SendMove(new Vector2(0.15f, 1f));
            }
            // Step 15 -> 16 at t >= 12.00s: Final jump
            else if (_timelineStep == 15 && t >= 12.00f)
            {
                _timelineStep = 16;
                InvokeInputAction("JumpEvent");
            }
            else if (_timelineStep == 16 && t >= 12.35f)
            {
                _timelineStep = 17;
                InvokeInputAction("JumpCanceledEvent");
            }
            // Step 17 -> 18 at t >= 13.00s: Stop and closing hero strike
            else if (_timelineStep == 17 && t >= 13.00f)
            {
                _timelineStep = 18;
                InvokeInputAction("StoppedRunning");
                SendMove(Vector2.zero);
                Log("t=" + t.ToString("F2") + " Closing stop, pos=" + FormatVec(_protagonist.transform.position));
            }
            else if (_timelineStep == 18 && t >= 13.30f)
            {
                _timelineStep = 19;
                InvokeInputAction("AttackEvent");
            }
            else if (_timelineStep == 19 && t >= 13.45f)
            {
                _timelineStep = 20;
                InvokeInputAction("AttackCanceledEvent");
            }
        }

        private void ApplyCameraCurve(float t)
        {
            if (_cameraManager == null || _cameraManager.freeLookVCam == null)
            {
                return;
            }

            float targetX;
            float targetY = _camBaseY;

            if (t < 1.5f)
            {
                // Smooth scenic pan onto the campfire, palm trees, rabbit NPC & cliffs (+30 -> +58 deg WorldSpace)
                float u = SmoothStep01(t / 1.5f);
                targetX = Mathf.Lerp(30f, 58f, u);
                targetY = Mathf.Lerp(0.40f, 0.44f, u);
            }
            else if (t < 4.8f)
            {
                // Track Hamlet sprinting & jumping across the open sunlit beach (+58 -> +78 deg)
                float u = SmoothStep01((t - 1.5f) / 3.3f);
                targetX = Mathf.Lerp(58f, 78f, u);
                targetY = Mathf.Lerp(0.44f, 0.45f, u);
            }
            else if (t < 8.3f)
            {
                // Orbit around to look back across the beach toward the turquoise ocean & boat (+78 -> +165 deg)
                float u = SmoothStep01((t - 4.8f) / 3.5f);
                targetX = Mathf.Lerp(78f, 165f, u);
                targetY = Mathf.Lerp(0.45f, 0.42f, u);
            }
            else if (t < 10.7f)
            {
                // Hold steady while inventory is open
                targetX = 165f;
                targetY = 0.42f;
            }
            else
            {
                // Sweeping finale orbit back toward campfire, palms & cliffs (+165 -> +75 deg)
                float u = SmoothStep01((t - 10.7f) / 3.3f);
                targetX = Mathf.Lerp(165f, 75f, u);
                targetY = Mathf.Lerp(0.42f, 0.44f, u);
            }

            var vcam = _cameraManager.freeLookVCam;
            var x = vcam.m_XAxis;
            x.m_InputAxisValue = 0f;
            x.Value = targetX;
            vcam.m_XAxis = x;

            var y = vcam.m_YAxis;
            y.m_InputAxisValue = 0f;
            y.Value = targetY;
            vcam.m_YAxis = y;
        }

        private void UpdateFlushAndQuit()
        {
            float elapsed = Time.realtimeSinceStartup - _flushStartRealTime;
            bool lastReady = string.IsNullOrEmpty(_lastCapturedPath)
                || (File.Exists(_lastCapturedPath) && new FileInfo(_lastCapturedPath).Length > 0);

            if ((lastReady && elapsed >= 0.5f) || elapsed >= 6.0f)
            {
                _phase = Phase.Done;
                var summary = "label=" + _label
                    + "\nmenu_frames=" + CountPngs(_menuDir)
                    + "\nbeach_frames=" + CountPngs(_beachDir)
                    + "\nfinal_pos=" + (_protagonist != null ? FormatVec(_protagonist.transform.position) : "n/a")
                    + "\n";
                File.WriteAllText(Path.Combine(_outDir, "done.txt"), summary);
                Log("Capture complete. Quitting.\n" + summary);
                Application.Quit();
            }
        }

        private void SendMove(Vector2 move)
        {
            if (_inputReader == null)
            {
                return;
            }

            var del = GetMemberValue(_inputReader, "MoveEvent") as UnityAction<Vector2>;
            if (del != null)
            {
                del.Invoke(move);
            }
        }

        private void InvokeInputAction(string eventName)
        {
            if (_inputReader == null)
            {
                return;
            }

            var del = GetMemberValue(_inputReader, eventName) as UnityAction;
            if (del != null)
            {
                del.Invoke();
            }
            else
            {
                Log("Warning: could not resolve UnityAction '" + eventName + "' on InputReader");
            }
        }

        private void InvokeInputFloat(string eventName, float value)
        {
            if (_inputReader == null)
            {
                return;
            }

            var del = GetMemberValue(_inputReader, eventName) as UnityAction<float>;
            if (del != null)
            {
                del.Invoke(value);
            }
            else
            {
                Log("Warning: could not resolve UnityAction<float> '" + eventName + "' on InputReader");
            }
        }

        private static object GetMemberValue(object instance, string name)
        {
            if (instance == null)
            {
                return null;
            }

            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = instance.GetType();
            while (type != null)
            {
                var prop = type.GetProperty(name, flags);
                if (prop != null && prop.CanRead)
                {
                    return prop.GetValue(instance, null);
                }

                var field = type.GetField(name, flags);
                if (field != null)
                {
                    return field.GetValue(instance);
                }

                type = type.BaseType;
            }

            return null;
        }

        private static float SmoothStep01(float x)
        {
            x = Mathf.Clamp01(x);
            return x * x * (3f - 2f * x);
        }

        private static int CountPngs(string dir)
        {
            return Directory.Exists(dir) ? Directory.GetFiles(dir, "*.png").Length : 0;
        }

        private static string FormatVec(Vector3 v)
        {
            return string.Format("({0:F3}, {1:F3}, {2:F3})", v.x, v.y, v.z);
        }

        private void Log(string msg)
        {
            var line = "[" + DateTime.UtcNow.ToString("HH:mm:ss.fff") + "][" + _label + "] " + msg;
            try
            {
                Debug.Log("[SfmDemoCapture] " + line);
                if (!string.IsNullOrEmpty(_logPath))
                {
                    File.AppendAllText(_logPath, line + Environment.NewLine);
                }
            }
            catch
            {
                // Ignore logging errors during shutdown
            }
        }
    }
}
