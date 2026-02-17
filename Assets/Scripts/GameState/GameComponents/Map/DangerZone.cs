using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DangerZone : MonoBehaviour
{
    private MapComponent _mComponent;

    public void Bind(MapComponent mapComponent)
    {
        _mComponent = mapComponent;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerMark>(out PlayerMark playerMark))
        {
            _mComponent.Clear();
        }
    }
}
