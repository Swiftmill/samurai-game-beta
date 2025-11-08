using UnityEngine;
using UnityEngine.SceneManagement;

namespace SamuraiDuel.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private string arenaSceneName = "Arena";

        public void OnPlayClicked()
        {
            SceneManager.LoadScene(arenaSceneName);
        }

        public void OnOptionsClicked(GameObject optionsPanel)
        {
            optionsPanel.SetActive(true);
        }

        public void OnQuitClicked()
        {
            Application.Quit();
        }
    }
}
