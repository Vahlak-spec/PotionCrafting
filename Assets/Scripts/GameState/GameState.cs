using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class GameState : GameStateBase
{
    [SerializeField] private GameObject _UI;
    [SerializeField] private CraftingProgressComponent _craftingProgressComponent;
    [SerializeField] private IngredintsComponent _ingredintsComponent;
    [SerializeField] private MapComponent _mapComponent;
    [SerializeField] private PotionController _potionController;
    [Space]
    [SerializeField] private Button _toShopButton;
    [SerializeField] private Button _toGardenButton;

    public override GameStateType StateType => GameStateType.Game;

    private ComponentProvider _componentProvider;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _toShopButton.onClick.AddListener(() =>
        {
            _controller.LaunchState(GameStateType.Shop);
        });
        _toGardenButton.onClick.AddListener(() =>
        {
            _controller.LaunchState(GameStateType.Garden);
        });

        _componentProvider = new ComponentProvider();

        _componentProvider.AddComponent(_craftingProgressComponent);
        _componentProvider.AddComponent(_ingredintsComponent);
        _componentProvider.AddComponent(_mapComponent);
        _componentProvider.AddComponent(_potionController);

        _componentProvider.Bind();
    }
    public override void ContinState()
    {
        _componentProvider.OnContinueState();
    }
    public override void LaunchState()
    {
        _UI.SetActive(true);
        _componentProvider.OnLaunchState();
    }
    public override void StopState()
    {
        _UI.SetActive(false);
        _componentProvider.OnStopState();
    }
}
