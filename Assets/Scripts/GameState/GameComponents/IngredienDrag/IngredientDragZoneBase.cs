using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IngredientDragZoneBase : MonoBehaviour
{

    protected IDragController _dragController;
    public void Bind(IDragController dragController)
    {
        _dragController = dragController;
        OnBind();
    }
    protected abstract void OnBind();
    public abstract void RemoveIngredient(IngredientDragObject ingredientDragObject);

    public abstract void SetIngredient(IngredientDragObject ingredientDragObject);
    public abstract void Clear();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<IngredientDragObject>(out IngredientDragObject ingredient))
        {
            ingredient.SetDragZone(this);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IngredientDragObject>(out IngredientDragObject ingredient))
        {
            ingredient.RemoveDragZone(this);
        }
    }
}
