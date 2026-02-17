using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateObject : MonoBehaviour
{
    public abstract void Init();
    public abstract void Launch();
    public abstract void Continue();
    public abstract void Stop();
}
