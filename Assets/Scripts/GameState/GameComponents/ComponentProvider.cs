using System;
using System.Collections.Generic;
using UnityEngine;

public class ComponentProvider
{
    private readonly Dictionary<Type, IGameComponent> _gameComponents;

    public ComponentProvider()
    {
        _gameComponents = new Dictionary<Type, IGameComponent>();
    }

    public void AddComponent(IGameComponent gameComponent)
    {
        var type = gameComponent.GetType();

        if (_gameComponents.ContainsKey(type))
            throw new InvalidOperationException($"Компонент {type.Name} вже є!");

        _gameComponents.Add(type, gameComponent);
    }

    public T GetGameComponent<T>() where T : class, IGameComponent
    {
        if (_gameComponents.TryGetValue(typeof(T), out var component))
        {
            return component as T;
        }

        throw new KeyNotFoundException($"Компонент типа {typeof(T).Name} не знайдено!");
    }

    public void Bind()
    {
        foreach (var component in _gameComponents.Values)
            component.Bind(this);
    }
    public void OnContinueState()
    {
        foreach (var component in _gameComponents.Values)
            component.OnContinueState();
    }
    public void OnLaunchState()
    {
        foreach (var component in _gameComponents.Values)
            component.OnLaunchState();
    }
    public void OnStopState()
    {
        foreach (var component in _gameComponents.Values)
            component.OnStopState();
    }
}
