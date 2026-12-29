using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Animations;

namespace DoodleStudioWorld.WorldStudio
{
public class InteractableTag : MonoBehaviour
{
    public UnityEvent OnInteract;
    public UnityEvent OnStopInteract;
    public UnityEvent OnStartPlacing;
    public UnityEvent OnPlace;

    public Transform cameraPosition;

    public Player.InteractableBehavior behavior = Player.InteractableBehavior.Vehicle;

    public Transform Transform { get { return cameraPosition ? cameraPosition : transform; }}

    void Start()
    {
        if (!GetComponentInChildren<Collider>())
        {
            Debug.LogWarning("No collider for interactable, adding one, but this is undesirable", gameObject);
            var col = gameObject.AddComponent<BoxCollider>();
            col.isTrigger = true;
        }
        if (!TryGetComponent<Rigidbody>(out var rb))
        {
            Debug.LogWarning("No rigidbody for interactable, adding one, but this is undesirable", gameObject);
            rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }
        StopInteract();
    }

    internal void Interact()
    {
        OnInteract?.Invoke();
    }
    internal void StopInteract()
    {
        OnStopInteract?.Invoke();
    }
    
    // Workaround for when the prop is placed as a preview but not placed in the world (so we can disable rigidbody)
    internal void OnStartedPlacing()
    {
        OnStartPlacing?.Invoke();
    }
    internal void OnPlaced()
    {
        OnPlace?.Invoke();
    }
}
}