using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapComponent : MonoBehaviour, IGameComponent
{
    [SerializeField] private TextMeshProUGUI _maxEffects;
    [Space]
    [SerializeField] private RectTransform _mapRect;
    [SerializeField] private InputPanel _mixPanel;
    [SerializeField] private Animator _mixAnimator;
    [Space]
    [SerializeField] private InputPanel _craftPanel;
    [SerializeField] private float _craftingTime;
    [SerializeField] private Image _cratFill;
    [Space]
    [SerializeField] private InputPanel _waterPanel;
    [SerializeField] private float _waterSpeed = 25;
    [SerializeField] private Animator _waterAnimator;
    [Space]
    [SerializeField] private RectTransform[] _fullPoints;
    [SerializeField] private RectTransform[] _mayPoints;
    [SerializeField] private RectTransform _crossPoint;
    [Space]
    [SerializeField] private EffectView[] _effectViews;
    [Space]
    [SerializeField] private EffectCraftData[] _effectCraftDatas;
    [Space]
    [SerializeField] private Transform[] _scaleTransforms;
    [SerializeField] private float _maxScale;
    [SerializeField] private float _minScale;
    [Space]
    [SerializeField] private DangerZone[] _zones;

    private const float _mapModif = 100;
    private const float _timePerPoint = 0.2f;
    private float _maxCraftingDistValue;

    private List<Vector2> _tempPoints;
    private List<Vector2> _tempIngresientOpenPoints;
    private List<Vector2> _tempIngredientMayPoints;

    private Coroutine _mixProcces;
    private Coroutine _waterProcces;
    private Coroutine _craftProcces;

    private CraftingProgressComponent _craftProgressComponent;

    public void Bind(ComponentProvider componentProvider)
    {
        foreach (var item in _zones)
            item.Bind(this);

        _cratFill.fillAmount = 0;

        _mapRect.anchoredPosition = Vector3.zero;

        _tempPoints = new List<Vector2>();
        _tempIngresientOpenPoints = new List<Vector2>();
        _tempIngredientMayPoints = new List<Vector2>();

        UpdatePointsView();

        _mixPanel.onDown = StartMixing;
        _mixPanel.onUp = StopMixing;

        _waterPanel.onDown = StartWater;
        _waterPanel.onUp = StopWater;

        _craftPanel.onDown = StartCrafting;
        _craftPanel.onUp = StopCrafting;

        _maxCraftingDistValue = float.MinValue;

        foreach (var item in _effectCraftDatas)
        {
            _maxCraftingDistValue = item.dist > _maxCraftingDistValue ? item.dist : _maxCraftingDistValue;
        }
        _craftProgressComponent = componentProvider.GetGameComponent<CraftingProgressComponent>();

        UpdateMaxEffectsText();
    }
    private void SetScale(float value)
    {
        foreach (var item in _scaleTransforms)
        {
            item.transform.localScale = (_minScale + (_maxScale - _minScale) * value) * Vector3.one;
        }
    }
    public void Clear()
    {
        _oldPos = Vector2.zero;

        _tempPoints.Clear();
        _tempIngresientOpenPoints.Clear();
        _tempIngredientMayPoints.Clear();

        _mapRect.DOAnchorPos(Vector3.zero, 0.2f);

        StopMixing();
        StopWater();
        StopCrafting();

        UpdateMaxEffectsText();
        UpdatePointsView();

    }
    private void StartMixing()
    {
        StopMixing();
        _mixAnimator.SetBool("IsMix", true);
        _mixProcces = StartCoroutine(MixProcces());
    }
    private void StopMixing()
    {
        _mixAnimator.SetBool("IsMix", false);
        if (_mixProcces != null)
            StopCoroutine(_mixProcces);
    }
    private void StartWater()
    {
        StopWater();
        _waterAnimator.SetBool("IsLake", true);
        _waterProcces = StartCoroutine(AddWaterProcces());
    }
    private void StopWater()
    {
        _waterAnimator.SetBool("IsLake", false);
        if (_waterProcces != null)
            StopCoroutine(_waterProcces);
    }
    private void StartCrafting()
    {
        if (CanCraft())
            _craftProcces = StartCoroutine(CraftProcces());
    }
    private void StopCrafting()
    {
        if (_craftProcces != null)
            StopCoroutine(_craftProcces);

        _cratFill.fillAmount = 0;
    }
    public void OnCompleteRun()
    {

    }
    public void OnContinueState() { }
    public void OnLaunchState()
    {

    }
    public void OnStopState()
    {

    }
    public void AddIngredient(Ingredient ingredient)
    {
        Vector2 lastPos = -_mapRect.anchoredPosition;

        if (_tempPoints.Count != 0)
            lastPos = _tempPoints[_tempPoints.Count - 1];

        for (int i = 0; i < ingredient.TempPoints.Length; i++)
        {
            _tempPoints.Add(lastPos + ingredient.TempPoints[i] * _mapModif);
        }

        UpdatePointsView();
    }
    public void SetHoldIngredient(Ingredient ingredient)
    {
        _tempIngresientOpenPoints.Clear();
        _tempIngredientMayPoints.Clear();

        Vector2 lastPos = -_mapRect.anchoredPosition;

        if (_tempPoints.Count != 0)
            lastPos = _tempPoints[_tempPoints.Count - 1];

        for (int i = 0; i < ingredient.TempPoints.Length; i++)
        {
            _tempIngresientOpenPoints.Add(lastPos + ingredient.TempPoints[i] * _mapModif);
        }
        for (int i = 0; i < ingredient.MaxPoints.Length; i++)
        {
            _tempIngredientMayPoints.Add(lastPos + ingredient.MaxPoints[i] * _mapModif);
        }

        UpdatePointsView();
    }
    public void ClearHoldIngredient()
    {
        _tempIngresientOpenPoints.Clear();
        _tempIngredientMayPoints.Clear();

        UpdatePointsView();
    }
    private void UpdatePointsView()
    {
        foreach (var item in _fullPoints)
            item.gameObject.SetActive(false);

        foreach (var item in _mayPoints)
            item.gameObject.SetActive(false);

        _crossPoint.gameObject.SetActive(false);

        int i = 0;

        if (_tempPoints.Count != 0)
            for (i = 0; i < _tempPoints.Count - 1; i++)
            {
                _fullPoints[i].gameObject.SetActive(true);
                _fullPoints[i].anchoredPosition = _tempPoints[i];
            }

        if (_tempIngredientMayPoints.Count != 0)
        {
            _crossPoint.gameObject.SetActive(true);
            _crossPoint.anchoredPosition = _tempIngredientMayPoints[_tempIngredientMayPoints.Count - 1];
        }
        else if (_tempPoints.Count != 0)
        {
            _crossPoint.gameObject.SetActive(true);
            _crossPoint.anchoredPosition = _tempPoints[_tempPoints.Count - 1];
        }

        if (_tempIngredientMayPoints.Count == 0) return;

        for (int j = 0; j < _tempIngresientOpenPoints.Count - 1; j++, i++)
        {
            _fullPoints[i].gameObject.SetActive(true);
            _fullPoints[i].anchoredPosition = _tempIngresientOpenPoints[j];
        }

        for (i = 0; i < _tempIngredientMayPoints.Count - 1; i++)
        {
            _mayPoints[i].gameObject.SetActive(true);
            _mayPoints[i].anchoredPosition = _tempIngredientMayPoints[i];
        }
    }
    private float _tempTime;
    private Vector2 _oldPos = Vector2.zero;
    private IEnumerator MixProcces()
    {
        while (_tempPoints.Count > 0)
        {
            _tempTime += Time.deltaTime;

            _mapRect.anchoredPosition = -Vector2.Lerp(_oldPos, _tempPoints[0], _tempTime / _timePerPoint);

            if (_tempTime >= _timePerPoint)
            {
                _oldPos = _tempPoints[0];
                _tempTime = 0;
                _tempPoints.RemoveAt(0);
                UpdatePointsView();
            }

            UpdateMaxEffectsText();
            yield return new WaitForEndOfFrame();
        }
    }
    private IEnumerator CraftProcces()
    {
        float time = 0;

        while (time < _craftingTime)
        {
            time += Time.deltaTime;
            _cratFill.fillAmount = time / _craftingTime;
            yield return new WaitForEndOfFrame();
        }

        _craftProgressComponent.AddEffectToPotion(nearEffect.effects, GetMaxEffects());
    }
    Vector2 newAnchor = Vector2.zero;
    Vector2 anchorChange = Vector2.zero;
    private IEnumerator AddWaterProcces()
    {
        while (_mapRect.anchoredPosition.magnitude > 2)
        {
            newAnchor = _mapRect.anchoredPosition;
            anchorChange = (-_mapRect.anchoredPosition.normalized * Time.deltaTime * _waterSpeed);
            newAnchor += anchorChange;

            _mapRect.anchoredPosition = newAnchor;

            for (int i = 0; i < _tempPoints.Count; i++)
            {
                _tempPoints[i] -= anchorChange;
            }
            for (int i = 0; i < _tempIngresientOpenPoints.Count; i++)
            {
                _tempIngresientOpenPoints[i] -= anchorChange;
            }
            for (int i = 0; i < _tempIngredientMayPoints.Count; i++)
            {
                _tempIngredientMayPoints[i] -= anchorChange;
            }
            _oldPos -= anchorChange;

            UpdatePointsView();

            UpdateMaxEffectsText();
            yield return new WaitForEndOfFrame();
        }
    }

    private EffectView nearEffect;

    private void UpdateMaxEffectsText()
    {
        if (!CanCraft())
        {
            _maxEffects.text = string.Empty;
            return;
        }

        _maxEffects.text = GetMaxEffects().ToString();
    }
    private bool CanCraft()
    {
        float minDist = float.MaxValue;
        float tempDist;
        Vector2 velocity = Vector2.zero;

        for (int i = 0; i < _effectViews.Length; i++)
        {
            velocity = _effectViews[i].Anchor + _mapRect.anchoredPosition;
            tempDist = velocity.magnitude;

            if (tempDist < minDist)
            {
                minDist = tempDist;
                nearEffect = _effectViews[i];
            }
        }

        if (minDist < _maxCraftingDistValue)
            return true;

        return false;
    }
    private int GetMaxEffects()
    {
        float dist = (nearEffect.Anchor + _mapRect.anchoredPosition).magnitude;
        int num = 0;

        foreach (var item in _effectCraftDatas)
        {
            if (dist < item.dist)
            {
                num = item.effectNum;
            }
        }

        return num;
    }

    [System.Serializable]
    private class EffectCraftData
    {
        [field: SerializeField] public float dist { get; private set; }
        [field: SerializeField] public int effectNum { get; private set; }
    }
}
