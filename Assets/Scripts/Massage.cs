using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Massage : MonoBehaviour
{
    [SerializeField] private RectTransform _rect;
    [Space]
    [SerializeField] private Image _logo;
    [SerializeField] private TextMeshProUGUI _text;
    [Space]
    [SerializeField] private RectTransform _1;
    [SerializeField] private RectTransform _2;
    [SerializeField] private RectTransform _3;

    private void Start()
    {
        _rect.anchoredPosition = _1.anchoredPosition;
        _logo.DOFade(0, 0);
        _text.DOFade(0, 0);
    }

    public void Show(int value)
    {
        _text.text = "+" + value.ToString();
        _rect.anchoredPosition = _1.anchoredPosition;

        _logo.DOFade(0, 0);
        _text.DOFade(0, 0);

        _logo.DOFade(1, 0.25f);
        _text.DOFade(1, 0.25f);

        _rect.DOAnchorPos(_2.anchoredPosition, 0.25f).OnComplete(() => 
        {
            DOVirtual.DelayedCall(0.25f, () => 
            {
                _logo.DOFade(0, 0.25f);
                _text.DOFade(0, 0.25f);
                _rect.DOAnchorPos(_2.anchoredPosition, 0.25f);
            });
        });

    }
}
