using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InputPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image _image;
    [Space]
    [SerializeField] private Sprite _default;
    [SerializeField] private Sprite _pressed;
    [Space]
    [SerializeField] private GameObject _text;

    public Action onDown;
    public Action onUp;
    private void Start()
    {
        _text.SetActive(true);
        _image.sprite = _default;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        SoundsManager.PlaySound("Click");
        _text.SetActive(false);
        _image.sprite = _pressed;
        onDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _text.SetActive(true);
        _image.sprite = _default;
        onUp?.Invoke();
    }

}
