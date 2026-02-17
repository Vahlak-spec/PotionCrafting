using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomersComponent : MonoBehaviour, IGameComponent
{
    [SerializeField] private CustomerZone[] _customers;
    [SerializeField] private int _customersToSeller;
    [SerializeField] private EffectData[] _effectData;

    private int _tempCustomer;

    private BalanseComponent _balanseComponent;
    public void Bind(ComponentProvider componentProvider)
    {
        _balanseComponent = componentProvider.GetGameComponent<BalanseComponent>();

        foreach (var customer in _customers)
            customer.Bind(this);

        _tempCustomer = SaveManager.GetInt(SaveManager.SaveKey.TempCustomer);
    }

    public void OnCompleteRun() { }
    public void OnContinueState() { }
    public void OnLaunchState()
    {
        _customers[_tempCustomer].Show();
    }
    public void OnStopState() { }
    internal void AddCoins(int v)
    {
        _balanseComponent.AddMoney(v);
    }

    internal Sprite GetEffectSprite(int effect)
    {
        return Array.Find(_effectData, ef => ef.effect == (EffectsEnum)effect).logo;
    }

    internal void NextCustomer()
    {
        _customers[_tempCustomer].Hide();

        _tempCustomer++;
        if(_tempCustomer >= _customers.Length)
            _tempCustomer = 0;

        SaveManager.SaveInt(SaveManager.SaveKey.TempCustomer, _tempCustomer);
        _customers[_tempCustomer].Show();
    }
}
