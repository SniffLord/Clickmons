#if (UNITY_EDITOR)

using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.SceneManagement;
using System.Threading.Tasks;

using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

namespace WakaTime
{
    [InitializeOnLoad]
    public class Plugin
    {
        public const string API_KEY_PREF = "WakaTime/APIKey";
        public const string API_URL_PREF = "WakaTime/APIUrl";
        public const string ENABLED_PREF = "WakaTime/Enabled";
        public const string DEBUG_PREF = "WakaTime/Debug";
        public const string WAKATIME_PROJECT_FILE = ".wakatime-project";

        public static string ProjectName { get; private set; }

        private static string _apiKey = "";
        private static string _apiUrl = "https://hackatime.hackclub.com/api/hackatime/v1/";
        private static bool _enabled = true;
        private static bool _debug = true;

        private const string URL_PREFIX = "https://hackatime.hackclub.com/api/hackatime/v1/";
        private const int HEARTBEAT_COOLDOWN = 5;
        private const float MIN_HEARTBEAT_INTERVAL_SECONDS = 5f;

        private static HeartbeatResponse _lastHeartbeat;
        private static float _lastHeartbeatCompletedAt;
        private static bool _heartbeatRequestInFlight;
        private static bool _cooldownActive;
        private static bool _pendingHeartbeatRequested;
        private static bool _pendingFromSave;

        static Plugin()
        {
            Initialize();
        }

        public static void Initialize()
        {
            if (EditorPrefs.HasKey(ENABLED_PREF))
                _enabled = EditorPrefs.GetBool(ENABLED_PREF);

            if (EditorPrefs.HasKey(DEBUG_PREF))
                _debug = EditorPrefs.GetBool(DEBUG_PREF);

            if (!_enabled)
            {
                if (_debug) Debug.Log("<HackaTime> Explicitly disabled, skipping initialization...");
                return;
            }

            if (EditorPrefs.HasKey(API_KEY_PREF))
            {
                _apiKey = EditorPrefs.GetString(API_KEY_PREF);
            }

            if (EditorPrefs.HasKey(API_URL_PREF))
            {
                _apiUrl = EditorPrefs.GetString(API_URL_PREF);
            }

            if (_apiKey == string.Empty)
            {
                Debug.LogWarning("<HackaTime> API key is not set, skipping initialization...");
                return;
            }

            if (_apiUrl == string.Empty)
            {
                Debug.LogWarning("<HackaTime> API URL is not set, skipping initialization...");
                return;
            }

            ProjectName = GetProjectName();

            if (_debug) Debug.Log("<HackaTime> Initializing...");

            SendHeartbeat();
            LinkCallbacks();
        }

        public static string[] GetProjectFile() =>
          !File.Exists(WAKATIME_PROJECT_FILE) ? null : File.ReadAllLines(WAKATIME_PROJECT_FILE);

        public static void SetProjectFile(string[] content)
        {
            File.WriteAllLines(WAKATIME_PROJECT_FILE, content);
        }

        [Serializable]
        struct Response<T>
        {
            public string error;
            public T data;
        }

        [Serializable]
        struct HeartbeatResponse
        {
            public string id;
            public string entity;
            public string type;
            public float time;
        }

        struct Heartbeat
        {
            public string entity;
            public string type;
            public float time;
            public string project;
            public string branch;
            public string plugin;
            public string language;
            public bool is_write;
            public bool is_debugging;

            public Heartbeat(string file, bool save = false)
            {
                entity = file == string.Empty ? "Unsaved Scene" : file;
                type = "file";
                time = (float)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
                project = ProjectName;
                plugin = "unity-hackatime";
                branch = "main";
                language = "unity";
                is_write = save;
                is_debugging = _debug;
            }
        }

        static async void SendHeartbeat(bool fromSave = false)
        {
            if (_debug) Debug.Log("<HackaTime> Sending heartbeat...");

            if (_heartbeatRequestInFlight || _cooldownActive)
            {
                _pendingHeartbeatRequested = true;
                _pendingFromSave |= fromSave;
                if (_debug) Debug.Log("<HackaTime> Queue heartbeat after cooldown");
                return;
            }

            var currentScene = EditorSceneManager.GetActiveScene().path;
            var file = currentScene != string.Empty
              ? Application.dataPath + "/" + currentScene.Substring("Assets/".Length)
              : string.Empty;

            var heartbeat = new Heartbeat(file, fromSave);

            if ((heartbeat.time - _lastHeartbeat.time < HEARTBEAT_COOLDOWN) && !fromSave &&
              (heartbeat.entity == _lastHeartbeat.entity))
            {
                if (_debug) Debug.Log("<HackaTime> Skip this heartbeat");
                return;
            }

            var heartbeatJSON = JsonUtility.ToJson(heartbeat);

            // NETWORKING CHANGE:
            // Windows curl replaces UnityWebRequest.
            // Original heartbeat timing and activity logic remain unchanged.

            _heartbeatRequestInFlight = true;

            string responseText = string.Empty;
            int statusCode = 0;

            try
            {
                string url = _apiUrl.TrimEnd('/') +
                  "/users/current/heartbeats?api_key=" +
                  Uri.EscapeDataString(_apiKey);

                var result = await Task.Run(
                  () => SendWithCurl(url, heartbeatJSON)
                );

                responseText = result.Body;
                statusCode = result.StatusCode;

                if (_debug)
                    Debug.Log("<HackaTime> HTTP Status: " + statusCode);
            }
            catch (Exception e)
            {
                Debug.LogError(
                  "<HackaTime> Connection failed: " +
                  Redact(e.Message)
                );
            }

            _lastHeartbeatCompletedAt = (float)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
            _heartbeatRequestInFlight = false;

            try
            {
                if (statusCode == 0 || responseText == string.Empty)
                {
                    Debug.LogWarning(
                      "<HackaTime> Network is unreachable or the response is empty."
                    );
                }
                else
                {
                    if (_debug)
                        Debug.Log("<HackaTime> Got response\n" + Redact(responseText));

                    var response =
                      JsonUtility.FromJson<Response<HeartbeatResponse>>(
                        responseText);

                    if (response.error != null)
                    {
                        if (response.error == "Duplicate")
                        {
                            if (_debug) Debug.LogWarning("<HackaTime> Duplicate heartbeat");
                        }
                        else
                        {
                            Debug.LogError(
                              "<HackaTime> Failed to send heartbeat to HackaTime!\n" +
                              Redact(response.error));
                        }
                    }
                    else if (statusCode >= 200 && statusCode < 300)
                    {
                        if (_debug) Debug.Log("<HackaTime> Sent heartbeat!");
                        _lastHeartbeat = response.data;
                    }
                    else
                    {
                        Debug.LogWarning(
                          "<HackaTime> HTTP request failed: " + statusCode
                        );
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(
                  "<HackaTime> Response error: " +
                  Redact(e.Message)
                );
            }

            _cooldownActive = true;
            await Task.Delay(TimeSpan.FromSeconds(MIN_HEARTBEAT_INTERVAL_SECONDS));
            _cooldownActive = false;
            if (_pendingHeartbeatRequested)
            {
                var pf = _pendingFromSave;
                _pendingHeartbeatRequested = false;
                _pendingFromSave = false;
                SendHeartbeat(pf);
            }
        }

        // Windows curl networking implementation.

        private class CurlResponse
        {
            public string Body;
            public int StatusCode;
        }

        private static CurlResponse SendWithCurl(string url, string json)
        {
            string curlPath = Path.Combine(
              Environment.GetFolderPath(
                Environment.SpecialFolder.System),
              "curl.exe"
            );

            if (!File.Exists(curlPath))
            {
                throw new FileNotFoundException(
                  "Windows curl.exe was not found."
                );
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = curlPath,

                Arguments =
                "--disable --silent --show-error " +
                "--connect-timeout 10 --max-time 20 " +
                "--proto =https --config -",

                UseShellExecute = false,
                CreateNoWindow = true,

                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,

                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using (var process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();

                var outputTask =
                  process.StandardOutput.ReadToEndAsync();

                var errorTask =
                  process.StandardError.ReadToEndAsync();

                string config =
                  "url = \"" + EscapeCurl(url) + "\"\n" +
                  "request = \"POST\"\n" +
                  "header = \"Content-Type: application/json\"\n" +
                  "data-binary = \"" + EscapeCurl(json) + "\"\n" +
                  "write-out = \"\\n%{http_code}\"\n";

                process.StandardInput.Write(config);
                process.StandardInput.Close();

                if (!process.WaitForExit(25000))
                {
                    process.Kill();

                    throw new TimeoutException(
                      "Hackatime connection timed out."
                    );
                }

                string output =
                  outputTask.GetAwaiter().GetResult();

                string error =
                  errorTask.GetAwaiter().GetResult();

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                      "curl connection failed: " + error
                    );
                }

                output = output.TrimEnd();

                int separator = output.LastIndexOf('\n');

                string statusText = separator >= 0
                  ? output.Substring(separator + 1).Trim()
                  : output.Trim();

                string body = separator >= 0
                  ? output.Substring(0, separator).Trim()
                  : string.Empty;

                if (!int.TryParse(statusText, out int status))
                {
                    throw new Exception(
                      "Could not read HTTP status."
                    );
                }

                return new CurlResponse
                {
                    Body = body,
                    StatusCode = status
                };
            }
        }

        private static string EscapeCurl(string value)
        {
            return value
              .Replace("\\", "\\\\")
              .Replace("\"", "\\\"")
              .Replace("\r", "\\r")
              .Replace("\n", "\\n");
        }

        private static string Redact(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (string.IsNullOrEmpty(_apiKey))
                return value;

            return value
              .Replace(_apiKey, "[REDACTED]")
              .Replace(
                Uri.EscapeDataString(_apiKey),
                "[REDACTED]"
              );
        }

        [DidReloadScripts]
        static void OnScriptReload()
        {
            Initialize();
        }

        static void OnPlaymodeStateChanged(PlayModeStateChange change)
        {
            SendHeartbeat();
        }

        static void OnPropertyContextMenu(GenericMenu menu, SerializedProperty property)
        {
            SendHeartbeat();
        }

        static void OnHierarchyWindowChanged()
        {
            SendHeartbeat();
        }

        static void OnSceneSaved(Scene scene)
        {
            SendHeartbeat(true);
        }

        static void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            SendHeartbeat();
        }

        static void OnSceneClosing(Scene scene, bool removingScene)
        {
            SendHeartbeat();
        }

        static void OnSceneCreated(Scene scene, NewSceneSetup setup, NewSceneMode mode)
        {
            SendHeartbeat();
        }

        static void LinkCallbacks(bool clean = false)
        {
            if (clean)
            {
                EditorApplication.playModeStateChanged -= OnPlaymodeStateChanged;
                EditorApplication.contextualPropertyMenu -= OnPropertyContextMenu;
#if UNITY_2018_1_OR_NEWER
                EditorApplication.hierarchyChanged -= OnHierarchyWindowChanged;
#else
          EditorApplication.hierarchyWindowChanged -= OnHierarchyWindowChanged;
#endif
                EditorSceneManager.sceneSaved -= OnSceneSaved;
                EditorSceneManager.sceneOpened -= OnSceneOpened;
                EditorSceneManager.sceneClosing -= OnSceneClosing;
                EditorSceneManager.newSceneCreated -= OnSceneCreated;
            }

            EditorApplication.playModeStateChanged += OnPlaymodeStateChanged;
            EditorApplication.contextualPropertyMenu += OnPropertyContextMenu;
#if UNITY_2018_1_OR_NEWER
            EditorApplication.hierarchyChanged += OnHierarchyWindowChanged;
#else
        EditorApplication.hierarchyWindowChanged += OnHierarchyWindowChanged;
#endif
            EditorSceneManager.sceneSaved += OnSceneSaved;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            EditorSceneManager.sceneClosing += OnSceneClosing;
            EditorSceneManager.newSceneCreated += OnSceneCreated;
        }

        private static string GetProjectName() =>
          File.Exists(WAKATIME_PROJECT_FILE)
            ? File.ReadAllLines(WAKATIME_PROJECT_FILE)[0]
            : Application.productName;
    }
}

#endif

