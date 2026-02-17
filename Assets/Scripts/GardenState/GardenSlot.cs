using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GardenSlot : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image[] _images;
    [Space]
    [SerializeField] private int _minValue;
    [SerializeField] private int _maxValue;
    [Space]
    [SerializeField] private int _ingredientKey;
    [Space]
    [SerializeField] private Massage _massage;
    [Space]
    [SerializeField] private SaveManager.SaveKey _havePlaneKey;

    private GardenState _controller;

    public void Bind(GardenState controller)
    {
        _controller = controller;

        if (SaveManager.GetInt(_havePlaneKey) == 1)
        {
            foreach (var item in _images)
                item.gameObject.SetActive(true);
        }
        else
        {
            foreach (var item in _images)
                item.gameObject.SetActive(false);
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        SoundsManager.PlaySound("Cut");

        foreach(var item in _images)
            item.gameObject.SetActive(false);

        int value = UnityEngine.Random.Range(_minValue, _maxValue);

        SaveManager.SaveInt(_havePlaneKey, 0);
        _massage.Show(value);
        _controller.AddIngredients(_ingredientKey, value);
    }
    public void Show()
    {
        foreach (var item in _images)
            item.gameObject.SetActive(true);

        SaveManager.SaveInt(_havePlaneKey, 1);
    }
}
