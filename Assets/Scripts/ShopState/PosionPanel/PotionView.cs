using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PotionView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image _potionImage;
    [SerializeField] private Image[] _effects;
    [SerializeField] private Sprite _emptySprite;
    private int _id;
    private int[] _potion;

    private PosionsShopComponent _posionsShopComponent;

    public void Bind(PosionsShopComponent posionsShopComponent)
    {
        _posionsShopComponent = posionsShopComponent;
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        _posionsShopComponent.CreatePotion(_id);
    }
    public void Show(int id, int[] postion)
    {

        for(int i = 0; i < postion.Length; i++)
        {
            Debug.Log(postion[i]);
        }

        _id = id;

        gameObject.SetActive(true);
        _potion = postion;

        Material mat = _potionImage.material;

        Color _lastColor = Color.clear;

        for(int i = 0; i < _potion.Length; i++)
        {
            if (_potion[i] == 0)
            {
                _effects[i].sprite = _emptySprite;
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
            else
            {
                _effects[i].sprite = _posionsShopComponent.GetEffectSprite(_potion[i]);
                _lastColor = _posionsShopComponent.GetEffectColor(_potion[i]);
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
        }
    }
}
