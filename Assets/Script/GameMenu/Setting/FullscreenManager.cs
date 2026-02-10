using UnityEngine;
using UnityEngine.UI;

public class FullscreenManager : MonoBehaviour
{
    public Toggle _fullscreenToggle;
    public Dropdown _qualityDropdown;

    public Toggle _showFPSToggle;
    //public Toggle _cameraShakeToggle;

    public Button _applyButton;

    public void Start()
    {
        Time.timeScale = 1f;
        PauseMenu.GameIsPaused = false;

        LoadSettings();

        _fullscreenToggle.isOn = Screen.fullScreen;
        _applyButton.onClick.AddListener(Apply);

        _showFPSToggle.onValueChanged.AddListener((value) => SaveSettings());
        _qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    public void LoadSettings()
    {
        bool savedFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        _fullscreenToggle.isOn = savedFullscreen;
        Screen.fullScreen = savedFullscreen;

        int savedQuality = PlayerPrefs.GetInt("Quality", 1);
        _qualityDropdown.value = savedQuality;
        SetQuality(savedQuality);

        bool savedShowFPS = PlayerPrefs.GetInt("ShowFPS", 0) == 1;
        _showFPSToggle.isOn = savedShowFPS;

        //bool savedCameraShake = PlayerPrefs.GetInt("CameraShake", 1) == 1;
        //_cameraShakeToggle.isOn = savedCameraShake;

        Debug.Log("Настройки загружены");
    }

    public void Apply()
    {
        if (_fullscreenToggle.isOn)
        {
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }

        SaveSettings();
    }
    
    public void SetQuality(int level)
    {
        switch (level)
        {
            case 0:
                QualitySettings.SetQualityLevel(0);
                Application.targetFrameRate = 30;
                break;

            case 1:
                QualitySettings.SetQualityLevel(2);
                Application.targetFrameRate = 60;
                break;

            case 2:
                QualitySettings.SetQualityLevel(4);
                Application.targetFrameRate = -1;
                break;
        }

        SaveSettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("Fullscreen", _fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("Quality", _qualityDropdown.value);
        PlayerPrefs.SetInt("ShowFPS", _showFPSToggle.isOn ? 1 : 0);
        //PlayerPrefs.SetInt("CameraShake", _cameraShakeToggle.isOn ? 1 : 0);

        PlayerPrefs.Save();

        Debug.Log("Настройки сохранены в PlayerPrefs");
    }

    public static bool ShouldShowFPS()
    {
        return PlayerPrefs.GetInt("ShowFPS", 0) == 1;
    }

    //public static bool ShouldShakeCamera()
    //{
    //    return PlayerPrefs.GetInt("CameraShake", 1) == 1;
    //}
}