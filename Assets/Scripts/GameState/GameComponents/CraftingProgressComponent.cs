using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CraftingProgressComponent : MonoBehaviour, IGameComponent, IDragController
{
    [SerializeField] private IngredientDragObject _ingredientDragObject;
    [SerializeField] private IngredientDragZoneBase[] _ingredientZones;

    private Ingredient _tempIngredient;

    private MapComponent _map;
    private PotionController _potionController;
    private IngredintsComponent _ingredintsComponent;

    public void Bind(ComponentProvider componentProvider)
    {
        _map = componentProvider.GetGameComponent<MapComponent>();
        _potionController = componentProvider.GetGameComponent<PotionController>();
        _ingredintsComponent = componentProvider.GetGameComponent<IngredintsComponent>();

        _ingredientDragObject.Bind(this);
        _ingredientDragObject.Hide();

        foreach(var item in _ingredientZones)
            item.Bind(this);
    }

    public void OnCompleteRun() { }

    public void OnContinueState() { }

    public void OnLaunchState() { }

    public void OnStopState() { }

    public void CreateIngredient(IngredientData ingredientData)
    {
        RemoveTempIngredient();

        _tempIngredient = new Ingredient(ingredientData, _ingredientDragObject);
        _ingredientDragObject.ShowAndStartDrag();

        _map.SetHoldIngredient(_tempIngredient);
    }

    public void AddPoundToTempIng(float v)
    {
        _tempIngredient.AddPounds(v);
        _map.SetHoldIngredient(_tempIngredient);
    }

    public void RemoveTempIngredient()
    {
        _map.ClearHoldIngredient();

        foreach (var item in _ingredientZones)
            item.Clear();

        if (_tempIngredient != null)
        {
            _ingredintsComponent.RestoreIngredient(_tempIngredient.Data);
            _tempIngredient.Hide();
            _tempIngredient = null;
        }
    }
    public void AddEffectToPotion(EffectsEnum effect, int num)
    {
        SoundsManager.PlaySound("AddEffect");
        _potionController.AddEffects(effect, num);
    }

    public void AddTempIngredientToCauldron()
    {


        _map.ClearHoldIngredient();
        _map.AddIngredient(_tempIngredient);
        _map.ClearHoldIngredient();

        foreach (var item in _ingredientZones)
            item.Clear();

        if (_tempIngredient != null)
        {
            _tempIngredient.Hide();
            _tempIngredient = null;
        }
    }

    internal void CraftPostion(EffectsEnum[] tempEffects)
    {
        SoundsManager.PlaySound("Craft");
        RemoveTempIngredient();
        _map.Clear();
        int[] potion = new int[tempEffects.Length];
        for (int i = 0; i < tempEffects.Length; i++)
        {
            potion[i] = (int)tempEffects[i];
        }
        SaveManager.AddPotion(potion);
    }
}
