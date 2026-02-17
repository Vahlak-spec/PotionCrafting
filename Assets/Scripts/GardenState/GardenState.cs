using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GardenState : GameStateBase
{
    [SerializeField] private GameObject _UI;
    [SerializeField] private Button _toGame;
    [Space]
    [SerializeField] private GardenSlot[] _slots;
    [SerializeField] private int _gardenUpdateTime;

    private const string TIMER_START_KEY = "GardenTimerStart";
    private Coroutine _updateCoroutine;
    private bool _isTimerActive;

    public override GameStateType StateType => GameStateType.Garden;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        foreach (var item in _slots)
            item.Bind(this);
        Debug.Log("[Garden] Init");

        _toGame.onClick.AddListener(() => 
        {
            _controller.LaunchState(GameStateType.Game);
        });
    }

    public override void LaunchState()
    {
        base.LaunchState();
        _UI.SetActive(true);
        Debug.Log("[Garden] LaunchState");
        CheckOfflineProgress();

        if (_isTimerActive)
        {
            ContinueTimer();
        }
    }

    public override void StopState()
    {
        Debug.Log("[Garden] StopState");
        _UI.SetActive(false);
        if (_updateCoroutine != null)
        {
            StopCoroutine(_updateCoroutine);
            _updateCoroutine = null;
        }
        base.StopState();
    }

    private void CheckOfflineProgress()
    {
        if (!PlayerPrefs.HasKey(TIMER_START_KEY))
            return;

        string startTimeStr = PlayerPrefs.GetString(TIMER_START_KEY);
        // ИСПРАВЛЕНИЕ: явно указываем стиль парсинга для UTC
        DateTime startTime = DateTime.Parse(startTimeStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
        DateTime currentTime = DateTime.UtcNow;

        double elapsedSeconds = (currentTime - startTime).TotalSeconds;

        Debug.Log($"[Garden] Elapsed: {elapsedSeconds:F2}s / {_gardenUpdateTime}s");

        if (elapsedSeconds >= _gardenUpdateTime)
        {
            UpdateGarden();
            PlayerPrefs.DeleteKey(TIMER_START_KEY);
            _isTimerActive = false;
        }
        else
        {
            _isTimerActive = true;
        }
    }

    private void LaunchTimer()
    {
        if (_isTimerActive)
            return;

        _isTimerActive = true;

        string startTime = DateTime.UtcNow.ToString("o"); // ISO 8601 с UTC
        PlayerPrefs.SetString(TIMER_START_KEY, startTime);
        PlayerPrefs.Save();

        Debug.Log($"[Garden] Timer started for {_gardenUpdateTime}s");

        ContinueTimer();
    }

    private void ContinueTimer()
    {
        if (_updateCoroutine != null)
        {
            StopCoroutine(_updateCoroutine);
        }

        if (PlayerPrefs.HasKey(TIMER_START_KEY))
        {
            string startTimeStr = PlayerPrefs.GetString(TIMER_START_KEY);
            // ИСПРАВЛЕНИЕ: явно указываем стиль парсинга для UTC
            DateTime startTime = DateTime.Parse(startTimeStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
            DateTime currentTime = DateTime.UtcNow;

            double elapsedSeconds = (currentTime - startTime).TotalSeconds;
            float remainingTime = _gardenUpdateTime - (float)elapsedSeconds;

            Debug.Log($"[Garden] Remaining time: {remainingTime:F2}s");

            if (remainingTime > 0)
            {
                _updateCoroutine = StartCoroutine(UpdateGardenCoroutine(remainingTime));
            }
            else
            {
                UpdateGarden();
            }
        }
    }

    private System.Collections.IEnumerator UpdateGardenCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        UpdateGarden();
    }

    private void UpdateGarden()
    {
        Debug.Log($"=== GARDEN UPDATED! Slots: {_slots?.Length ?? 0} ===");

        if (_slots != null)
        {
            foreach (var slot in _slots)
            {
                if (slot != null)
                {
                    slot.Show();
                }
            }
        }

        PlayerPrefs.DeleteKey(TIMER_START_KEY);
        PlayerPrefs.Save();
        _isTimerActive = false;
        _updateCoroutine = null;
    }

    internal void AddIngredients(int ingredientKey, int value)
    {
        int[] ingredient = SaveManager.GetIngredients();
        ingredient[ingredientKey] += value;
        SaveManager.SetIngredients(ingredient);
        LaunchTimer();
    }
}