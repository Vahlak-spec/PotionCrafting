using UnityEngine;

public interface IGameComponent
{
    public void Bind(ComponentProvider componentProvider);
    public void OnContinueState();
    public void OnLaunchState();
    public void OnStopState();
    public void OnCompleteRun();
}
