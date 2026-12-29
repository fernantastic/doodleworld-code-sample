using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DoodleStudioWorld
{
public class OnActivateTrigger : MonoBehaviour
{
    public UnityEvent<bool> OnActivate;
    public UnityEvent OnActivated;
    public UnityEvent OnDeactivated;

    void OnEnable()
    {
        OnActivate?.Invoke(true);
        OnActivated?.Invoke();
    }

    void OnDisable()
    {
        OnActivate?.Invoke(false);
        OnDeactivated?.Invoke();
    }
}
}