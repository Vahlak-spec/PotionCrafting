using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDragController
{
    void AddPoundToTempIng(float v);
    void RemoveTempIngredient();
    void AddTempIngredientToCauldron();
}
