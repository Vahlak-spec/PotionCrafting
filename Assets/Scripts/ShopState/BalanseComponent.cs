using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BalanseComponent : MonoBehaviour, IGameComponent
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Massage _massage;

    public void Bind(ComponentProvider componentProvider)
    {
        _text.text = SaveManager.GetInt(SaveManager.SaveKey.Gold).ToString();
    }

    public void OnCompleteRun() { }

    public void OnContinueState() { }

    public void OnLaunchState() { }

    public void OnStopState() { }

    public void AddMoney(int value)
    {
        _massage.Show(value);
        SoundsManager.PlaySound("Coin");
        int balance = SaveManager.GetInt(SaveManager.SaveKey.Gold);
        balance += value;
        SaveManager.SaveInt(SaveManager.SaveKey.Gold, balance);
        _text.text = balance.ToString();
    }
}
