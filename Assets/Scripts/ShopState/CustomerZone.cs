using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CustomerZone : MonoBehaviour
{
    [SerializeField] private Image _customerImage;
    [SerializeField] private Sprite[] _sprites;
    [Space]
    [SerializeField] private RectTransform _moweRect;
    [Space]
    [SerializeField] private Collider2D _collider;
    [Space]
    [SerializeField] private RectTransform _startPos;
    [SerializeField] private RectTransform _shopPos;
    [SerializeField] private RectTransform _hidePos;
    [Space]
    [SerializeField] private SaveManager.SaveKey _haveDataKey;
    [SerializeField] private SaveManager.SaveKey _outfitCustomersKey;
    [SerializeField] private SaveManager.SaveKey _posonDataKey;
    [Space]
    [SerializeField] private OrdersData _ordersData;
    [Space]
    [SerializeField] private Image _cloudImage;
    [SerializeField] private Image[] _effects;
    [SerializeField] private Sprite _emptySprite;

    private CustomersComponent _customersController;
    private int _tempPosionIndex;

    public void Show()
    {
        if (_collider.enabled) return;

        _cloudImage.rectTransform.localScale = Vector3.zero;

        _moweRect.anchoredPosition = _startPos.anchoredPosition;

        if (SaveManager.GetInt(_haveDataKey) == 1)
        {
            _tempPosionIndex = SaveManager.GetInt(_posonDataKey);

            _tempPosion = _ordersData.GetPotionByIndex(_tempPosionIndex);
            _customerImage.sprite = _sprites[SaveManager.GetInt(_outfitCustomersKey)];
        }
        else
        {
            _tempPosion = _ordersData.GetRandomPotion(SaveManager.GetInt(SaveManager.SaveKey.Reputation), out _tempPosionIndex);

            int outfit = UnityEngine.Random.Range(0, _sprites.Length);
            _customerImage.sprite = _sprites[outfit];

            SaveManager.SaveInt(_outfitCustomersKey, outfit);
            SaveManager.SaveInt(_posonDataKey, _tempPosionIndex);

            SaveManager.SaveInt(_haveDataKey, 1);
        }


        CreateWalkSequence(_moweRect, _shopPos.anchoredPosition, 2, 15f, 5)
    .OnComplete(() =>
    {
        _collider.enabled = true;
        _cloudImage.rectTransform.DOScale(1, 0.5f);
        for (int i = 0; i < _tempPosion.Length; i++)
        {
            if (_tempPosion[i] == 0)
            {
                _effects[i].sprite = _emptySprite;
            }
            else
            {
                _effects[i].sprite = _customersController.GetEffectSprite(_tempPosion[i]);
            }
        }
    });
    }
    public void Hide()
    {
        _collider.enabled = false;
        _cloudImage.rectTransform.DOScale(0, 0.5f);
        CreateWalkSequence(_moweRect, _hidePos.anchoredPosition, 3, 15f, 6);
    }
    public void Bind(CustomersComponent customersComponent)
    {
        _collider.enabled = false;
        _customersController = customersComponent;
    }

    private int[] _tempPosion;
    public bool TrySell(int[] potion)
    {
        Dictionary<int, int> requiredEffects = new Dictionary<int, int>();
        Dictionary<int, int> offeredEffects = new Dictionary<int, int>();

        foreach (int effect in _tempPosion)
        {
            if (effect != 0)
            {
                if (requiredEffects.ContainsKey(effect))
                    requiredEffects[effect]++;
                else
                    requiredEffects[effect] = 1;
            }
        }

        foreach (int effect in potion)
        {
            if (effect != 0)
            {
                if (offeredEffects.ContainsKey(effect))
                    offeredEffects[effect]++;
                else
                    offeredEffects[effect] = 1;
            }
        }

        foreach (var kvp in requiredEffects)
        {
            int effectType = kvp.Key;
            int requiredCount = kvp.Value;

            if (!offeredEffects.ContainsKey(effectType) || offeredEffects[effectType] < requiredCount)
            {
                return false;
            }
        }

        SaveManager.SaveInt(_haveDataKey, 0);
        _customersController.NextCustomer();
        _customersController.AddCoins(_ordersData.GetPricePerIndex(_tempPosionIndex));
        return true;
    }

    private Sequence CreateWalkSequence(RectTransform rect, Vector2 targetPos, float duration, float bobHeight = 20f, int steps = 4)
    {
        Vector2 startPos = rect.anchoredPosition;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(rect.DOAnchorPos(targetPos, duration).SetEase(Ease.Linear));

        sequence.Join(DOTween.To(() => 0f, value =>
        {
            float bobOffset = Mathf.Sin(value * Mathf.PI * 2 * steps) * bobHeight;
            Vector2 currentProgress = Vector2.Lerp(startPos, targetPos, value);
            rect.anchoredPosition = new Vector2(currentProgress.x, currentProgress.y + bobOffset);
        }, 1f, duration).SetEase(Ease.Linear));

        return sequence;
    }
}
