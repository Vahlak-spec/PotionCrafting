using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class CauldronZone : IngredientDragZoneBase
{
    [SerializeField] private RectTransform _jumpFinalPos;

    private IngredientDragObject _dragObject;

    private Sequence _jumpSequence;

    public override void Clear()
    {
        if (_jumpSequence != null)
        {
            _jumpSequence.Kill();
        }

        if (_dragObject != null)
            _dragObject = null;
    }

    public override void RemoveIngredient(IngredientDragObject ingredientDragObject)
    {
        if (_jumpSequence != null)
        {
            _jumpSequence.Kill();
        }
        if (_dragObject != null)
            _dragObject = null;
    }

    public override void SetIngredient(IngredientDragObject ingredientDragObject)
    {
        if (_jumpSequence != null)
        {
            _jumpSequence.Kill();
        }
        if (_dragObject != null)
            _dragObject = null;

        _dragObject = ingredientDragObject;

        _jumpSequence = DOTween.Sequence();

        _jumpSequence.Append(_dragObject.Rect.DOJumpAnchorPos(_jumpFinalPos.anchoredPosition, 200, 1, 1));
        _jumpSequence.InsertCallback(0.5f, () =>
        {
            _dragObject.SetAsFirstSibling();
        });
        _jumpSequence.OnComplete(() =>
        {
            _dragController.AddTempIngredientToCauldron();
            SoundsManager.PlaySound("Drop");
        });
    }

    protected override void OnBind()
    {

    }
}
