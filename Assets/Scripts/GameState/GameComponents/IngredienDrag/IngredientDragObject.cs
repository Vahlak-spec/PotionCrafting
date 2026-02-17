using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IngredientDragObject : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private Image _image;

    private IngredientDragZoneBase _tempDragZone;

    private IDragController _dragController;

    private Coroutine _dragProcces;

    public RectTransform Rect => _rectTransform;
    public Sprite Sprite { set { _image.sprite = value; } }
    public void SetPound(float value) => _image.material.SetFloat("_CrushAmount", value);
    public void Bind(IDragController dragController)
    {
        _dragController = dragController;
    }
    public void ShowAndStartDrag()
    {
        gameObject.SetActive(true);

        _rectTransform.SetAsLastSibling();

        if (_tempDragZone != null)
        {
            _tempDragZone.RemoveIngredient(this);
        }
        _rectTransform.SetAsLastSibling();
        _dragProcces = StartCoroutine(DragProcces());
    }
    public void SetAsFirstSibling()
    {
        _rectTransform.SetAsFirstSibling();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_dragProcces != null)
        {
            StopCoroutine(_dragProcces);
        }

        if (_tempDragZone != null)
        {
            _tempDragZone.RemoveIngredient(this);
        }
        _rectTransform.SetAsLastSibling();
        _dragProcces = StartCoroutine(DragProcces());
    }
    internal void RemoveDragZone(IngredientDragZoneBase ingredientDragZoneBase)
    {
        if (_tempDragZone == ingredientDragZoneBase)
            _tempDragZone = null;
    }
    internal void SetDragZone(IngredientDragZoneBase ingredientDragZoneBase)
    {
        _tempDragZone = ingredientDragZoneBase;
    }
    private IEnumerator DragProcces()
    {
        bool isDragging;
        Vector2 inputPosition;

        while (true)
        {
            isDragging = false;
            inputPosition = Vector2.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButton(0))
            {
                isDragging = true;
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

            if (!isDragging)
            {
                if (_tempDragZone != null)
                {
                    _tempDragZone.SetIngredient(this);
                }
                else
                {
                    _dragController.RemoveTempIngredient();
                }
                yield break;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rectTransform.parent as RectTransform,
                inputPosition,
                Camera.main,
                out Vector2 localPoint
            );

            _rectTransform.localPosition = localPoint;

            yield return null;
        }
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        if (_dragProcces != null)
        {
            StopCoroutine(_dragProcces);
        }
    }
}
