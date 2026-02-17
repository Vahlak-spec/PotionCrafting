using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ZomeBar : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Image _image;
    [Space]
    [SerializeField] private float _minY = -165;
    [SerializeField] private float _maxY = 165;

    private float _value;
    private Coroutine _procces;

    public Action<float> onChangeValue;

    private void Start()
    {
        _value = 1;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _procces = StartCoroutine(Procces());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_procces != null)
            StopCoroutine(_procces);
    }

    private IEnumerator Procces()
    {
        Vector2 inputPosition;

        while (true)
        {
            inputPosition = Vector2.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButton(0))
            {
                inputPosition = Input.mousePosition;
            }
#else
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
                {
                    isDragging = true;
                    inputPosition = touch.position;
                }
            }
#endif

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _image.rectTransform.parent as RectTransform,
                inputPosition,
                Camera.main,
                out Vector2 localPoint
            );

            localPoint.x = _image.rectTransform.localPosition.x;

            if(localPoint.y > _maxY)
                localPoint.y = _maxY;
            if(localPoint.y < _minY)
                localPoint.y = _minY;

            _image.rectTransform.localPosition = localPoint;

            _value = (localPoint.y - _minY)/(_maxY - _minY);
            onChangeValue?.Invoke(_value);
            yield return null;
        }
    }
}
