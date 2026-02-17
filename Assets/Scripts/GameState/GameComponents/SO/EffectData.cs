using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EffectData", menuName = "SO/EffectData")]
public class EffectData : ScriptableObject
{
    [field: SerializeField] public EffectsEnum effect { get; private set; }
    [field: SerializeField] public Sprite logo {  get; private set; }
    [field: SerializeField] public Color color { get; private set; } = Color.white;
}
