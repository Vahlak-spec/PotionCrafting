using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameStateBase[] _states;
    [SerializeField] private GameStateType _startstate;
    [Space]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _soundsGroup;
    [SerializeField] private AudioMixerGroup _musicGroup;
    [Space]
    [SerializeField] private Image _fade;

    public void Start()
    {
        _fade.gameObject.SetActive(false);
        _fade.DOFade(0, 0);

        SoundsManager.InitPool(_soundsGroup, _musicGroup, _audioMixer);
        SoundsManager.PlayMusic("GameMusic");
        foreach (var item in _states)
        {
            item.Init(this);
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == _startstate).LaunchState();
    }

    public void LaunchState(GameStateType state)
    {
        _fade.gameObject.SetActive(true);

        _fade.DOFade(1, 0.25f).OnComplete(() => 
        {
            foreach (var item in _states)
            {
                item.StopState();
            }

            Array.Find<GameStateBase>(_states, s => s.StateType == state).LaunchState();

            _fade.DOFade(0, 0.25f).OnComplete(() => 
            {
                _fade.gameObject.SetActive(false);
            });
        });
    }
    public void ContinueState(GameStateType state)
    {
        foreach (var item in _states)
        {
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == state).ContinState();
    }
}
