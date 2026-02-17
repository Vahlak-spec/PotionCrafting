using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IngredintsComponent : MonoBehaviour, IGameComponent
{
    [SerializeField] private RectTransform _content;
    [SerializeField] private IngredientView[] _ingredientViews;
    [Space]
    [SerializeField] private IngredientData[] _ingredientDatas;

    private int[] _tempIngredients;

    private CraftingProgressComponent _craftingProgressComponent;

    public void Bind(ComponentProvider componentProvider)
    {
        _craftingProgressComponent = componentProvider.GetGameComponent<CraftingProgressComponent>();
    }

    public void OnCompleteRun()
    {

    }

    public void OnContinueState()
    {

    }

    public void OnLaunchState()
    {
        _tempIngredients = SaveManager.GetIngredients();

        UpdateIngredients();
    }

    public void OnStopState()
    {

    }

    public void CreateIngredient(IngredientData ingredientData)
    {
        int d = 0;

        for (int i = 0; i < _ingredientDatas.Length; i++)
        {
            if (_ingredientDatas[i] == ingredientData)
            {
                d = i;
                break;
            }
        }

        _tempIngredients[d]--;

        SaveManager.SetIngredients(_tempIngredients);

        UpdateIngredients();

        _craftingProgressComponent.CreateIngredient(ingredientData);
    }
    public void RestoreIngredient(IngredientData ingredientData)
    {
        int d = 0;

        for (int i = 0; i < _ingredientDatas.Length; i++)
        {
            if (_ingredientDatas[i] == ingredientData)
            {
                d = i;
                break;
            }
        }

        _tempIngredients[d]++;

        SaveManager.SetIngredients(_tempIngredients);

        UpdateIngredients();
    }

    private void UpdateIngredients()
    {
        foreach (var item in _ingredientViews)
        {
            item.Hide();
        }

        int d = 0;

        for (int i = 0; i < _tempIngredients.Length; i++)
        {
            if (_tempIngredients[i] > 0)
            {
                d++;
                _ingredientViews[i].SetIngredient(_ingredientDatas[i], _tempIngredients[i]);
                _ingredientViews[i].onClick = CreateIngredient;
            }
        }

        _content.sizeDelta = new Vector2(_content.sizeDelta.x, 175 * d);
    }
}
