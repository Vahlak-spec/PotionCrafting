using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuState : GameStateBase
{
    public override GameStateType StateType => GameStateType.MainMenu;

    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _exitButton;
    [Space]
    [SerializeField] private Toggle _musicToggle;
    [SerializeField] private Toggle _soundToggle;

    public override void Init(GameController controller)
    {
        base.Init(controller);
        _uiGO.SetActive(false);
        _playButton.onClick.AddListener(InfinityPlayButtonClick);
        _exitButton.onClick.AddListener(ExitButtonClick);

        int soundValue = (int)SaveManager.GetFloat(SaveManager.SaveKey.SoundFalue);
        int musicValue = (int)SaveManager.GetFloat(SaveManager.SaveKey.MusicValue);

        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, soundValue);
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, musicValue);

        _soundToggle.isOn = soundValue == 1;
        _musicToggle.isOn = musicValue == 1;

        _soundToggle.onValueChanged.AddListener(ChangeSoundToggle);
        _musicToggle.onValueChanged.AddListener(ChangeMusicToggle);
    }
    public override void ContinState()
    {
        SoundsManager.PlayMusic("MainMenuMusic");
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        SoundsManager.PlayMusic("MainMenuMusic");
        _uiGO.SetActive(true);
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }

    private void InfinityPlayButtonClick()
    {
        SaveManager.SaveInt(SaveManager.SaveKey.TempLevel, 0);
        _controller.LaunchState(GameStateType.Game);
    }
    private void ExitButtonClick()
    {
        Debug.Log("ExitButtonClick");
        Application.Quit();
    }

    private void ChangeSoundToggle(bool value)
    {
        int soundValue = value ? 1 : 0;

        SaveManager.SaveFloat(SaveManager.SaveKey.SoundFalue, soundValue);
        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, soundValue);
    }

    private void ChangeMusicToggle(bool value)
    {
        int musicValue = value ? 1 : 0;

        SaveManager.SaveFloat(SaveManager.SaveKey.MusicValue, musicValue);
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, musicValue);
    }
}
