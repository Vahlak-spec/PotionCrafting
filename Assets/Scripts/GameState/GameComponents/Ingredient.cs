using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ingredient
{
    private float _poundValue;

    private IngredientDragObject _dragObject;
    private IngredientData _ingredientData;

    public IngredientData Data => _ingredientData;
    public Vector2[] TempPoints => _ingredientData.wayData.GetWay(0.5f + _poundValue * 0.5f);
    public Vector2[] MaxPoints => _ingredientData.wayData.GetWay(1);

    public Ingredient(IngredientData ingredientData, IngredientDragObject ingredientDragObject)
    {
        _poundValue = 0f;
        _dragObject = ingredientDragObject;
        _ingredientData = ingredientData;

        _dragObject.Sprite = _ingredientData.sprite;
        _dragObject.SetPound(0f);
    }
    public void AddPounds(float value)
    {
        _poundValue += value;
        
        if (_poundValue > 1)
            _poundValue = 1;

        _dragObject.SetPound(_poundValue);
    }

    public void Hide()
    {
        _dragObject?.Hide();
    }
}
