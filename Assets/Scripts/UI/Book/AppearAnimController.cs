using UnityEngine;
using UnityEngine.Events;

public class AppearAnimController : MonoBehaviour
{
    public UnityEvent onAppear;
    public UnityEvent onDisappear;

    public void OnAppearFinished()
    {
        onAppear?.Invoke();
    }

    public void OnDisappearFinished()
    {
        onDisappear?.Invoke();
    }
}