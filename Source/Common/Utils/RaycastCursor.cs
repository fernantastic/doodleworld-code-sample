using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace DoodleStudioWorld
{
public class RaycastCursor : MonoBehaviour
{
    public Camera targetCamera;
    public Vector3 offset = new Vector3(0,0,.1f);

    public enum Origin { Center, MousePosition, Transform }
    public Origin origin = Origin.MousePosition;

    RaycastHit[] _hits;
    RaycastHit _lastHit;
    int _lastHitsCount;
    GameObject _lastGameObject;
    Vector3 lastCursorPos;
    bool wasOnGui;
    internal bool OnGUI { get { return wasOnGui; }}

    internal RaycastHit[] Hits { get { return _hits; }}
    internal RaycastHit Hit { get { return _lastHit; }}
    internal int HitsCount { get { return _lastHitsCount; }}
    internal GameObject HitGameObject { get { return _lastGameObject; }}

    Vector3 cursorPos;

    void Start()
    {
        _hits = new RaycastHit[32];
    }

    Ray GetRay()
    {
        switch(origin)
        {
            case Origin.MousePosition:
            return targetCamera.ScreenPointToRay(Input.mousePosition);
            case Origin.Center:
            return targetCamera.ViewportPointToRay(new Vector3(.5f,.5f,1));
            case Origin.Transform:
            return new Ray(transform.position, transform.forward);
        }
        return new Ray(targetCamera.transform.position, targetCamera.transform.forward);
    }

    internal void Update()
    {
        _lastHitsCount = Physics.RaycastNonAlloc(GetRay(), _hits, float.MaxValue);
        
        cursorPos = lastCursorPos;
        Vector3 cursorNormal = Vector3.up;
        for(int i = 0; i < _lastHitsCount; i++)
        {
            var hit = _hits[i];
            if ( i == 0 ||
                Vector3.Distance(targetCamera.transform.position, hit.point) <
                Vector3.Distance(targetCamera.transform.position, cursorPos))
            {                
                cursorPos = hit.point + Vector3.Scale(offset, hit.normal);
                cursorNormal = hit.normal;
                _lastGameObject = hit.transform ? hit.transform.gameObject : null;
                _lastHit = hit;
            }
        }

        transform.position = cursorPos;
        transform.rotation = Quaternion.LookRotation(cursorNormal);

        bool onGUI = UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();

        lastCursorPos = cursorPos;

    }


}
}