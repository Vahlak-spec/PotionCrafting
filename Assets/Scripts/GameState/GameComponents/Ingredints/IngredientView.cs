using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IngredientView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image _logo;
    [SerializeField] private TextMeshProUGUI _numText;

    private IngredientData _ingredientData;

    public Action<IngredientData> onClick;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_ingredientData != null)
            onClick?.Invoke(_ingredientData);
    }

    public void SetIngredient(IngredientData ingredientData, int num)
    {
        _ingredientData = ingredientData;
        _logo.sprite = _ingredientData.sprite;
        _numText.text = num.ToString();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        _ingredientData = null;
    }
}
