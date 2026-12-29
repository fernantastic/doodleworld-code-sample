using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Animations;

namespace DoodleStudioWorld.WorldStudio
{
public class Vehicle : MonoBehaviour
{
    public UnityEvent OnPossess;
    public UnityEvent OnUnpossess;
    public Transform cameraPosition;

    public Player.InteractableBehavior behavior = Player.InteractableBehavior.Vehicle;

    public Transform Transform { get { return cameraPosition ? cameraPosition : transform; }}

    void Start()
    {
        if (!GetComponent<Collider>()) Debug.LogWarning("No collider for vehicle, we can't possess it!", gameObject);
        Unpossess();
    }

    internal void Possess()
    {
        OnPossess?.Invoke();
    }
    internal void Unpossess()
    {
        OnUnpossess?.Invoke();
    }
}
}