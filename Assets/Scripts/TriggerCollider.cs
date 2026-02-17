using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCollider : MonoBehaviour
{

    private Collider2D _collider;

    private Action<GameObject> _enterAction;
    private Action<Collider2D> _checkEnterCollision;

    private Action<GameObject> _exitAction;
    private Action<Collider2D> _checkExitCollision;

    private void Start()
    {
        _collider = gameObject.GetComponent<Collider2D>();
    }

    public void SetActiveCollider(bool value)
    {
        if(_collider == null)
            _collider = gameObject.GetComponent<Collider2D>();

        _collider.enabled = value;
    } 

    public void SetEnterAction<T>(Action<GameObject> action)
    {
        _checkEnterCollision = CheckEnterCollision<T>;
        _enterAction = action;
    }
    public void SetExitAction<T>(Action<GameObject> action)
    {
        _checkExitCollision = CheckExitCollision<T>;
        _exitAction = action;
    }

    private void CheckEnterCollision<T>(Collider2D collision)
    {
        if (collision.GetComponent<T>() != null)
        {
            _enterAction.Invoke(collision.gameObject);
        }
    }
    private void CheckExitCollision<T>(Collider2D collision)
    {
        if (collision.GetComponent<T>() != null)
        {
            _exitAction.Invoke(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _checkEnterCollision?.Invoke(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _checkExitCollision?.Invoke(collision);
    }
}
