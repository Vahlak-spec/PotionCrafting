using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectView : MonoBehaviour
{
    public Vector2 Anchor => _rect.anchoredPosition;

    [SerializeField] private RectTransform _rect;
    [field: SerializeField] public EffectsEnum effects {  get; private set; }

}
