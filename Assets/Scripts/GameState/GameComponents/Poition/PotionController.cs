using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PotionController : MonoBehaviour, IGameComponent
{
    [SerializeField] private Image _potionImage;
    [SerializeField] private Image[] _effectImages;
    [Space]
    [SerializeField] private InputPanel _craftPanel;
    [SerializeField] private float _craftTime;
    [SerializeField] private Image _fillImage;
    [Space]
    [SerializeField] private EffectData[] _effectDatas;
    [Space]
    [SerializeField] private Sprite _emptySprite;


    private EffectsEnum[] _tempEffects;

    private CraftingProgressComponent _progressComponent;
    private Coroutine _craftProcces;

    public void Bind(ComponentProvider componentProvider)
    {
        _tempEffects = new EffectsEnum[5];

        _progressComponent = componentProvider.GetGameComponent<CraftingProgressComponent>();

        _craftPanel.onDown = StartCrafting;
        _craftPanel.onUp = StopCrafting;

        _fillImage.fillAmount = 0;

        UpdateVisual();
    }

    private void StartCrafting()
    {
        if(!CanCraft())return;

        StopCrafting();
        _craftProcces = StartCoroutine(CraftProcces());
    }
    private void StopCrafting()
    {
        _fillImage.fillAmount = 0;

        if (_craftProcces != null)
            StopCoroutine(_craftProcces);
    }
    public void OnCompleteRun() { }
    public void OnContinueState() { }
    public void OnLaunchState() { }
    public void OnStopState() { }
    public void AddEffects(EffectsEnum effect, int num)
    {
        int left = num;

        for(int i = 0; i < _tempEffects.Length && left > 0; i++)
        {
            if (_tempEffects[i] == EffectsEnum.NONE)
            {
                _tempEffects[i] = effect;
                left--;
            }
        }

        if(left > 0)
        {
            for(int i = _tempEffects.Length - 1; i >= 0 && left > 0; i--)
            {
                if (_tempEffects[i] != effect)
                {
                    _tempEffects[i] = effect;
                    left --;
                }
            }
        }

        UpdateVisual();
    }

    private Color _lastColor;
    private void UpdateVisual()
    {
        Material mat = _potionImage.material;

        _lastColor = Color.white;

        for (int i = 0; i < _tempEffects.Length; i++)
        {
            if (_tempEffects[i] != EffectsEnum.NONE)
            {
                _effectImages[i].sprite = Array.Find(_effectDatas, d => d.effect == _tempEffects[i]).logo;
                _lastColor = Array.Find(_effectDatas, d => d.effect == _tempEffects[i]).color;
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
            else
            {
                _effectImages[i].sprite = _emptySprite;
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
        }
        _potionImage.enabled = false;
        _potionImage.enabled = true;
    }
    private IEnumerator CraftProcces()
    {
        float time = 0;

        while(time < _craftTime)
        {
            time += Time.deltaTime;
            _fillImage.fillAmount = time / _craftTime;
            yield return new WaitForEndOfFrame();
        }

        _progressComponent.CraftPostion(_tempEffects);

        for (int i = 0; i < _tempEffects.Length; i++)
        {
            _tempEffects[i] = EffectsEnum.NONE;
        }

        UpdateVisual();
    }
    private bool CanCraft()
    {
        foreach (var effect in _tempEffects)
            if (effect != EffectsEnum.NONE)
                return true;

        return false;
    }
}
