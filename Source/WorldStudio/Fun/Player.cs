using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace DoodleStudioWorld.WorldStudio
{
public class Player : MonoBehaviour
{
    public static System.Action<bool, InteractableTag> OnInteractableCandidateChanged;

    public ParentConstraint camTargetConstraint;
    public CharacterManualInput manualInput;
    new public CharacterAnimation animation;

    public CMF.AdvancedWalkerController walker;
    public Transform walkerTransform;
    public float sightRadius = 5;
    public GameObject playerMesh;

    [System.Serializable]
    public enum InteractableBehavior { None, Vehicle, Portal, UseButNotPosses, UseAndPosses, Script, Dialog }
    List<InteractableTag> interactablesNear;
    RaycastHit[] _hits;

    int current = 0;
    
    InteractableTag possessed;
    InteractableTag candidate;
     
    public static Player Instance;
    void OnEnable()
    {
        Instance = this;

        interactablesNear = new List<InteractableTag>();
        _hits = new RaycastHit[32];

        Room.OnLoadingStart += OnRoomLoadingStart;
        Room.OnLoaded += OnRoomLoaded;
    }
    void Start()
    {
        var src = camTargetConstraint.GetSource(0); 
        src.sourceTransform = walkerTransform;
        camTargetConstraint.SetSource(0, src);

        // #if UNITY_EDITOR
        // if (Application.isEditor && UnityEditor.Selection.activeGameObject && UnityEditor.Selection.activeGameObject.GetComponent<InteractableTag>())
        //     SetPossessed(UnityEditor.Selection.activeGameObject.GetComponent<InteractableTag>());
        // #endif
        OnInteractableCandidateChanged?.Invoke(false, null);
    }

    void Update()
    {
        walker.enabled = 
            WorldStudioMain.instance.PlayMode == WorldStudioMain.RuntimeMode.Play ||
            (WorldStudioMain.instance.cameraAndInput.CurrentCamera == CameraAndInputManager.CameraType.FPS && !possessed)
            ;
        
        if (playerMesh) playerMesh.SetActive(WorldStudioMain.instance.cameraAndInput.CurrentCamera != CameraAndInputManager.CameraType.FPS);

        if (!possessed)
        {
            interactablesNear.Clear();
            var prevCandidate = candidate;
            candidate = null;
            for(int i = 0; i < Physics.SphereCastNonAlloc(walker.transform.position, sightRadius, Vector3.up, _hits); i++)
            {
                var hit = _hits[i];
                if (hit.transform && hit.transform.TryGetComponent<InteractableTag>(out candidate))
                {
                    if (interactablesNear.Contains(candidate))
                        continue;
                    
                    if (candidate.behavior == InteractableBehavior.Portal &&
                        WorldStudioMain.instance.PlayMode != WorldStudioMain.RuntimeMode.Play)
                        continue;
                    
                    interactablesNear.Add(candidate);
                }
            }
            // Find closest
            candidate = null;
            for(int i = 0; i < interactablesNear.Count; i++)
            {
                if (!candidate)
                    candidate = interactablesNear[i];
                else if (
                    Vector3.Distance(interactablesNear[i].transform.position, walker.transform.position) <
                    Vector3.Distance(candidate.transform.position, walker.transform.position)
                )
                    candidate = interactablesNear[i];
            }
            if (!prevCandidate && candidate)
                OnInteractableCandidateChanged?.Invoke(true, candidate);
            else if (prevCandidate && !candidate)
                OnInteractableCandidateChanged?.Invoke(false, null);
        }
        else
        {
            if (possessed.behavior == InteractableBehavior.Vehicle &&
                possessed.TryGetComponent<PrometeoCarController>(out var car) &&
                manualThrottle != 0)
            {
                car.SetThrottle(manualThrottle);
                // if (manualThrottle > 0.1f)
                //     car.GoForward();
                // else if (manualThrottle < -0.1f)
                //     car.GoReverse();
            }
        }

        playerMesh.transform.forward = WorldStudioMain.instance.cameraAndInput.CameraForwardXZ;
        
        if (walker)
        {
            Move(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")));

            if (Input.GetKeyDown(KeyCode.E))
            {
                Interact();
            }
        }

        // constraint to CameraAndInpuitManager radius
        var p = new Vector2(walker.transform.position.x, walker.transform.position.z);
        var r = CameraAndInputManager.CAMERA_CONSTRAINT_RADIUS_XZ;
        if (p.magnitude > r)
        {
            p = p.normalized * r;
            SetPositionAndRotation(new Vector3(p.x, walker.transform.position.y, p.y), walkerTransform.localEulerAngles);
        }
        // SetPositionAndRotation(Vector3.zero, Vector3.zero);
    }

    float manualThrottle = 0;
    public void Move(Vector2 joystickAxis)
    {
        if (possessed && possessed.behavior == InteractableBehavior.Vehicle &&
            possessed.TryGetComponent<PrometeoCarController>(out var car))
        {
            car.SetSteering(joystickAxis.x);
            manualThrottle = joystickAxis.y;
        }
        else
        {
            manualInput.Set(joystickAxis);
        }
    }
    public void Turn(Vector2 joystickAxis)
    {
        if (!possessed)
        {
            walkerTransform.Rotate(new Vector3(0, joystickAxis.x * Time.deltaTime * 300, 0));
        }
    }

    void OnRoomLoadingStart(Room room)
    {
        interactablesNear.Clear();
        if (possessed)
        {
            possessed.StopInteract();
            possessed = null;
        }
    }
    void OnRoomLoaded(Room room)
    {
        interactablesNear.Clear();
    }

    void OnInteract(InteractableTag candidate)
    {
        if (possessed)
        {
            if (possessed.behavior == InteractableBehavior.Vehicle)
            {
                walker.transform.position = possessed.transform.position + Vector3.right * 1f +Vector3.up * .5f;
                if (possessed.TryGetComponent<PrometeoCarController>(out var car))
                {
                    car.Stop();
                }
            }
            possessed.StopInteract();
            possessed = null;

        } else if (candidate) {
            
            candidate.Interact();

            switch(candidate.behavior)
            {
                case InteractableBehavior.Vehicle:
                if (candidate.TryGetComponent<PrometeoCarController>(out var car))
                {
                    car.controlsEnabled = false;
                }
                possessed = candidate;
                break;

                case InteractableBehavior.Portal:
                if (candidate.TryGetComponent<PortalTag>(out var portal) && 
                    WorldStudioMain.instance.PlayMode == WorldStudioMain.RuntimeMode.Play)
                {
                    // TODO: don't lose room changes
                    // RoomFactory.CurrentEditable.SaveToFile();
                    if (RoomFactory.CurrentEditable.Room.TryGetPortal(portal.guid, out var placeable))
                        RoomLoader.Instance.TransitionToRoom(placeable.roomGUID);
                }
                break;
            }
        }

        walker.GetComponent<CMF.CharacterInput>().enabled = !possessed;
        walker.gameObject.SetActive(!possessed);

        var src = camTargetConstraint.GetSource(0);
        src.sourceTransform = possessed ? possessed.Transform : walkerTransform;
        camTargetConstraint.SetSource(0, src);

        manualThrottle = 0;
    }

    void OnDrawGizmos()
    {
        if (walker)
        {
            Gizmos.DrawWireSphere(walker.transform.position, sightRadius);

            if (interactablesNear != null)
            {
                foreach(var v in interactablesNear)
                    Debug.DrawLine(walker.transform.position, v.transform.position);
            }
        }
    }

    public void Interact()
    {
        if (!possessed && interactablesNear.Count > 0)
        {
            OnInteract(candidate);
        } else if (possessed)
        {
            OnInteract(null);
        }
    }

    internal void SetPositionAndRotation(Vector3 position, Vector3 rotation)
    {
        // no player start set, use default
        if ( Mathf.Approximately(position.magnitude,0) )
            position = Room.RoomDescriptor.DEFAULT.playerStartPosition;

        walker.gameObject.SetActive(false);
        walker.transform.position = position;
        walker.GetComponent<CMF.Mover>().SetVelocity(Vector3.zero);
        walker.GetComponent<CMF.AdvancedWalkerController>().SetVelocity(Vector3.zero);
        walker.GetComponent<CMF.AdvancedWalkerController>().SetMomentum(Vector3.zero);
        walkerTransform.localEulerAngles = rotation;
        walker.gameObject.SetActive(true);

    }
    internal void SetAnimation(string guidIdle, string guidWalk)
    {
        animation.animationIdle = guidIdle;
        animation.animationWalk = guidWalk;
        animation.Reset();
    }

    internal Vector3 GetWalkerPosition()
    {
        return walker.transform.position;
    }
    internal Vector3 GetWalkerRotation()
    {
        return walkerTransform.localEulerAngles;
    }
}
}