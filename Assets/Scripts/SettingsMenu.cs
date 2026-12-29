using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] Slider MasterVolumeSlider;
    [SerializeField] Slider SFXVolumeSlider;
    [SerializeField] Slider BGMVolumeSlider;
    [SerializeField] Toggle MasterMuteToggle;
    [SerializeField] Toggle SFXMuteToggle;
    [SerializeField] Toggle BGMMuteToggle;

    private void Awake()
    {
        InitializeSettings();
    }

    public void OnMasterVolumeChange (float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
    }

    public void OnBGMVolumeChange (float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
    }

    public void OnSFXVolumeChange (float value)
    {
        AudioManager.Instance.SetSoundVolume(value);
    }

    public void OnMasterMuteToggle (bool value)
    {
        if (value) AudioManager.Instance.MuteMaster();
        else AudioManager.Instance.UnmuteMaster();
    }

    public void OnMusicMuteToggle (bool value)
    {
        if (value) AudioManager.Instance.MuteMusic();
        else AudioManager.Instance.UnmuteMusic();
    }

    public void OnSoundMuteToggle (bool value)
    {
        if (value) AudioManager.Instance.MuteSound();
        else AudioManager.Instance.UnmuteSound();
    }

    public void InitializeSettings ()
    {
        float masterVolume = AudioManager.Instance.masterVolume;
        float musicVolume = AudioManager.Instance.musicVolume;
        float soundVolume = AudioManager.Instance.sfxVolume;

        MasterVolumeSlider.value = masterVolume;
        BGMVolumeSlider.value = musicVolume;
        SFXVolumeSlider.value = soundVolume;

        MasterMuteToggle.isOn = AudioManager.Instance.isMasterMuted;
        SFXMuteToggle.isOn = AudioManager.Instance.isSoundMuted;
        BGMMuteToggle.isOn = AudioManager.Instance.isMusicMuted;
    }

    public void SetFirstSelectedObject()
    {
        InputManager.Instance.SetSelectedGameObjectOnUI(MasterVolumeSlider.gameObject);
    }
}
