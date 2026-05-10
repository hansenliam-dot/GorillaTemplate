using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Normal.GorillaTemplate
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        private string _mainSceneName = "Main";

        private static bool _initialized;

        private async void Awake()
        {
            // Prevent duplicate bootstrap objects
            if (_initialized)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);

            try
            {
                Debug.Log("Initializing services...");

                //
                // Initialize Meta Platform
                //
                if (MetaPlatformManager.isConfigured)
                {
                    await MetaPlatformManager.InitializeAsync();
                    Debug.Log("Meta Platform initialized.");
                }
                else
                {
                    Debug.LogWarning("Meta Platform is not configured.");
                }

                //
                // Initialize PlayFab
                //
                if (PlayFabManager.isConfigured)
                {
                    await PlayFabManager.InitializeAsync();
                    Debug.Log("PlayFab initialized.");
                }
                else
                {
                    Debug.LogWarning("PlayFab is not configured.");
                }

                _initialized = true;

                Debug.Log("All services initialized.");

                //
                // Load your main scene AFTER initialization
                //
                if (!string.IsNullOrEmpty(_mainSceneName))
                {
                    SceneManager.LoadScene(_mainSceneName);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Bootstrap initialization failed: {ex}");
            }
        }
    }
}