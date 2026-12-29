using System.Collections;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public class EditorBase : MonoBehaviour
{
    internal virtual void Show() { }
    internal virtual void Hide() { }

    // internal bool GetPlacePositionAndNormal(Vector2 viewportPos, out Vector3 position, out Vector3 normal, out MeshRenderer renderer, out float size)
    // {
    //     // Position drawing quad
    //     var cam = WorldStudio.WorldStudioMain.instance.camera;

    //     position = normal = Vector3.zero;
    //     renderer = null;

    //     Ray ray = cam.ViewportPointToRay(viewportPos);
    //     size = 1;
    //     if (Editing.TryRaycastTouch(viewportPos, out RaycastHit hit))
    //     {
    //         position = hit.point + hit.normal * 0.05f;
    //         normal = hit.normal;

    //         hit.collider.TryGetComponent<MeshRenderer>(out renderer);

    //         if (hit.collider.gameObject.tag == "Sky")
    //         {
    //             size = Placement.SKY_STICKER_SIZE_MULTIPLIER;
    //             position = hit.point + hit.normal * 250;
    //         }

    //         return true;
    //     }
    //     // Did not hit anything
    //     return false;
    // }
    
}
}