using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PoundZone : IngredientDragZoneBase
{
    [SerializeField] private RectTransform _jumpFinalPos;
    [SerializeField] private InputPanel _poundButton;
    [SerializeField] private Animator _animator;

    private IngredientDragObject _tempIngredienView;
    private Coroutine _procces;

    private Sequence _jumpSequence;


    protected override void OnBind()
    {
        _poundButton.onDown = OnDown;
        _poundButton.onUp = OnUp;
    }

    private void OnDown()
    {
        if(_tempIngredienView == null) return;

        _animator.SetBool("IsPound", true);

        if (_procces != null)
            StopCoroutine(_procces);

        _procces = StartCoroutine(Procces());
    }
    private void OnUp()
    {
        _animator.SetBool("IsPound", false);

        if (_procces != null)
            StopCoroutine(_procces);
    }

    public override void Clear()
    {
        if (_procces != null)
            StopCoroutine(_procces);

        _tempIngredienView = null;

        if (_jumpSequence != null)
        {
            _jumpSequence.Kill();
        }
    }

    public override void RemoveIngredient(IngredientDragObject ingredientDragObject)
    {
        Clear();
    }

    public override void SetIngredient(IngredientDragObject ingredientDragObject)
    {
        _tempIngredienView = ingredientDragObject;

        _jumpSequence = DOTween.Sequence();

        _jumpSequence.Append(_tempIngredienView.Rect.DOJumpAnchorPos(_jumpFinalPos.anchoredPosition, 100, 1, 1));
        _jumpSequence.InsertCallback(0.5f, () =>
        {
            _tempIngredienView.SetAsFirstSibling();
        });
        _jumpSequence.OnComplete(() => { SoundsManager.PlaySound("Drop"); });
    }

    private IEnumerator Procces()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.05f);
            _dragController.AddPoundToTempIng(0.025f);
        }
    }
}
