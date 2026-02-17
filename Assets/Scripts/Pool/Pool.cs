using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pool : MonoBehaviour
{
    [SerializeField] private int _lenth;
    [SerializeField] private PoolObject _prefab;

    private PoolObject[] _pool;

    public void HideAll()
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            _pool[i].Hide();
        }
    }

    public void Init()
    {
        _pool = new PoolObject[_lenth];

        for (int i = 0; i < _pool.Length; i++)
        {
            _pool[i] = Instantiate(_prefab);
            _pool[i].Hide();
        }
    }

    public PoolObject Summon()
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (_pool[i].IsHide)
            {
                _pool[i].Summon();
                return _pool[i];
            }
        }
        return null;
    }
}
