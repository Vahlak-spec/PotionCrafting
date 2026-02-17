using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundButton : MonoBehaviour
{
    [SerializeField] private string _presSound = "Click";

    private void Start()
    {
        if(gameObject.TryGetComponent<Button>(out Button button))
        {
            button.onClick.AddListener(() => 
            {
                SoundsManager.PlaySound(_presSound);
            });
        }
    }
}
