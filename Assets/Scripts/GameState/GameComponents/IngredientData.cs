using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientData", menuName = "SO/IngredientData")]
public class IngredientData : ScriptableObject
{
    [field: SerializeField] public IngredientWayData wayData { get; private set; }
    [field: SerializeField] public Sprite sprite { get; private set; }
}
