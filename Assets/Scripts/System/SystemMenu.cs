using UnityEngine;
using UnityEngine.SceneManagement;

namespace SamuraiDuel.System
{
    /// <summary>
    /// Handles pause menu, main menu buttons, and victory/game over logic.
    /// </summary>
    public class SystemMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject defeatPanel;

        public static bool IsPaused { get; private set; }

        private static SystemMenu instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public static void ShowVictory()
        {
            if (instance == null) return;
            instance.victoryPanel?.SetActive(true);
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public static void ShowGameOver()
        {
            if (instance == null) return;
            instance.defeatPanel?.SetActive(true);
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void OnMouseSensitivityChanged(float value)
        {
            PlayerPrefs.SetFloat("MouseSensitivity", value);
        }

        public void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
        }
    }
}
