using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosionsShopComponent : MonoBehaviour, IGameComponent
{
    [SerializeField] private PotionView[] _potionViews;
    [SerializeField] private EffectData[] _effects;
    [SerializeField] private RectTransform _content;
    [SerializeField] private PotionDragObject _dragObject;

    int[][] _poisons;

    public void Bind(ComponentProvider componentProvider)
    {
        _dragObject.Bind(this);
        _dragObject.Hide();

        foreach (var item in _potionViews)
            item.Bind(this);
    }

    public void OnCompleteRun() { }

    public void OnContinueState() { }

    public void OnLaunchState()
    {
        UpdatePotions();
    }

    public void OnStopState() { }

    internal void CreatePotion(int id)
    {
        _dragObject.ShowAndStartDrag(_poisons[id]);

        SaveManager.RemovePotion(id);

        UpdatePotions();
    }

    internal Color GetEffectColor(int v)
    {
        return Array.Find(_effects, ef => ef.effect == (EffectsEnum)v).color;
    }

    internal Sprite GetEffectSprite(int v)
    {
        return Array.Find(_effects, ef => ef.effect == (EffectsEnum)v).logo;
    }

    internal void RemoveTempPotion(int[] potion)
    {
        SaveManager.AddPotion(potion);
        _dragObject.Hide();
        UpdatePotions();
    }

    private void UpdatePotions()
    {
        _poisons = SaveManager.GetPotions();

        foreach (var item in _potionViews)
            item.Hide();

        int d = 0;

        for (int i = 0; i < _poisons.Length && i < _potionViews.Length; i++)
        {
            _potionViews[i].Show(i, _poisons[i]);
            d++;
        }

        _content.sizeDelta = new Vector2(_content.sizeDelta.x, 255 * d);
    }
}
