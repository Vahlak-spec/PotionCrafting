using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopState : GameStateBase
{
    [SerializeField] private GameObject _UI;
    [Space]
    [SerializeField] private PosionsShopComponent _poisons;
    [SerializeField] private BalanseComponent _balanse;
    [SerializeField] private CustomersComponent _customers;
    [Space]
    [SerializeField] private Button _toGameButton;
    public override GameStateType StateType => GameStateType.Shop;

    private ComponentProvider _componentProvider;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _toGameButton.onClick.AddListener(() => 
        {
            _controller.LaunchState(GameStateType.Game);
        });

        _componentProvider = new ComponentProvider();

        _componentProvider.AddComponent(_poisons);
        _componentProvider.AddComponent(_balanse);
        _componentProvider.AddComponent(_customers);

        _componentProvider.Bind();
    }
    public override void LaunchState()
    {
        _UI.gameObject.SetActive(true);
        _componentProvider.OnLaunchState();
    }
    public override void StopState()
    {
        _UI.gameObject.SetActive(false);
        _componentProvider.OnStopState();
    }
}
