using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using System;

public class PoolObject : MonoBehaviour
{
    public bool IsHide { get; private set; }

    public Action<PoolObject> onHide;

    public virtual void Summon()
    {
        IsHide = false;
    }
    public virtual void Hide()
    {
        IsHide = true;
        onHide?.Invoke(this);
        onHide = null;
    }
}
