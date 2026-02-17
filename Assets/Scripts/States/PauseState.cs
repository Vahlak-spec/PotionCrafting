using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Pause;

    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Button _continueButton;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _continueButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.ContinueState(GameStateType.Game);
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
