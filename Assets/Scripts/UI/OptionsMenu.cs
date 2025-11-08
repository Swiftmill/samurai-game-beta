using UnityEngine;
using UnityEngine.UI;

namespace SamuraiDuel.UI
{
    public class OptionsMenu : MonoBehaviour
    {
        [SerializeField] private Slider mouseSensitivitySlider;
        [SerializeField] private Slider volumeSlider;

        private void Start()
        {
            float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
            float volume = PlayerPrefs.GetFloat("MasterVolume", 1f);

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.value = sensitivity;
                mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
            }

            if (volumeSlider != null)
            {
                volumeSlider.value = volume;
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
        }

        private void OnDestroy()
        {
            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.onValueChanged.RemoveListener(OnMouseSensitivityChanged);
            }

            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
            }
        }

        private void OnMouseSensitivityChanged(float value)
        {
            PlayerPrefs.SetFloat("MouseSensitivity", value);
        }

        private void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
        }
    }
}
