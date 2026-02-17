using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Win;

    [SerializeField] private TextMeshProUGUI _levelText;
    [Space]
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _toMainMenuButton;
    [Space]
    [SerializeField] private GameObject _uiGO;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _restartButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.Game);
        }));
        _toMainMenuButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.MainMenu);
        }));
    }
    public override void ContinState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
}
