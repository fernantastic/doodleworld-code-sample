using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
public static class RectTransformUtils
{
    // Local point in screen space, returns 0-1 clamped to the rt rect
    // Assumes rt pivot is 0,0! 
    // TODO: Works regardless of rt pivot
    public static Vector2 GetLocalPointNormalized(this RectTransform rt, Vector2 localPoint)
    {
        var x = Mathf.Clamp(localPoint.x, rt.rect.xMin, rt.rect
        .xMax);
        x /= rt.rect.width;
        var y = Mathf.Clamp(localPoint.y, rt.rect.yMin, rt.rect
        .yMax);
        y /= rt.rect.height;
        y = 1-y;

        return new Vector2(x, y);
    }
    

    public static void SetPositionInParentNormalized(RectTransform child, RectTransform parent, float x01, float y01)
    {
        var offset = new Vector2();
        
        offset.x = x01 * parent.rect.width;
        offset.y = y01 * parent.rect.height;

        child.anchoredPosition = offset;
    }
    public static void SetPositionAndSizeInParent(RectTransform child, RectTransform parent, float x01, float y01)
    {
        var offset = new Vector2();
        
        offset.x = x01 * parent.rect.width;
        offset.y = y01 * parent.rect.height;

        child.anchoredPosition = offset;

        var size = new Vector2();


        
        child.sizeDelta = size;
    }

    static public void DestroyAllChildren(this Transform transform) {
        if (transform.childCount > 0) {
            var gameObjects = new List<GameObject>();
            foreach (Transform t in transform)
                gameObjects.Add(t.gameObject);
            foreach (GameObject gobj in gameObjects)
                #if UNITY_EDITOR
                if (Application.isEditor)
                    Object.DestroyImmediate(gobj);
                else
                #endif
                Object.Destroy (gobj);
        }
    }

    static public void ResetTRS(this Transform transform) {
        transform.localPosition = Vector3.zero;
        transform.localEulerAngles = Vector3.zero;
        transform.localScale = Vector3.one;
    }

    public static Rect GetScreenRect(this Bounds bounds, Camera cam) {
            Vector3 cen = bounds.center;
            Vector3 ext = bounds.extents;
            float screenheight = cam.pixelHeight;
    
            Vector2 min = cam.WorldToScreenPoint(new Vector3(cen.x - ext.x, cen.y - ext.y, cen.z - ext.z));
            Vector2 max = min;
    
    
            //0
            Vector2 point = min;
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //1
            point = cam.WorldToScreenPoint(new Vector3(cen.x + ext.x, cen.y - ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
    
            //2
            point = cam.WorldToScreenPoint(new Vector3(cen.x - ext.x, cen.y - ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //3
            point = cam.WorldToScreenPoint(new Vector3(cen.x + ext.x, cen.y - ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //4
            point = cam.WorldToScreenPoint(new Vector3(cen.x - ext.x, cen.y + ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //5
            point = cam.WorldToScreenPoint(new Vector3(cen.x + ext.x, cen.y + ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //6
            point = cam.WorldToScreenPoint(new Vector3(cen.x - ext.x, cen.y + ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //7
            point = cam.WorldToScreenPoint(new Vector3(cen.x + ext.x, cen.y + ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }
        public static Rect GetViewRect(this Bounds bounds, Camera cam) {
            Vector3 cen = bounds.center;
            Vector3 ext = bounds.extents;
            float screenheight = cam.pixelHeight;
    
            Vector2 min = cam.WorldToViewportPoint(new Vector3(cen.x - ext.x, cen.y - ext.y, cen.z - ext.z));
            Vector2 max = min;
    
    
            //0
            Vector2 point = min;
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //1
            point = cam.WorldToViewportPoint(new Vector3(cen.x + ext.x, cen.y - ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
    
            //2
            point = cam.WorldToViewportPoint(new Vector3(cen.x - ext.x, cen.y - ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //3
            point = cam.WorldToViewportPoint(new Vector3(cen.x + ext.x, cen.y - ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //4
            point = cam.WorldToViewportPoint(new Vector3(cen.x - ext.x, cen.y + ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //5
            point = cam.WorldToViewportPoint(new Vector3(cen.x + ext.x, cen.y + ext.y, cen.z - ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //6
            point = cam.WorldToViewportPoint(new Vector3(cen.x - ext.x, cen.y + ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            //7
            point = cam.WorldToViewportPoint(new Vector3(cen.x + ext.x, cen.y + ext.y, cen.z + ext.z));
            min = new Vector2(min.x >= point.x ? point.x : min.x, min.y >= point.y ? point.y : min.y);
            max = new Vector2(max.x <= point.x ? point.x : max.x, max.y <= point.y ? point.y : max.y);
    
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }

    static public void ResizeToObject(this RectTransform rectTransform, Bounds bounds, 
        CanvasScaler canvasScaler, Camera camera
    )
    {
        if (camera == null)
            camera = Camera.main;

        var res = canvasScaler.referenceResolution;
        
        var rect = bounds.GetViewRect(camera);

        // set anchor to bottom left corner
        rectTransform.anchorMin = new Vector2(0,0);
        rectTransform.anchorMax = new Vector2(0,0);

        rect.x = (rect.x + rect.width * .5f) * res.x;
        rect.y = (rect.y + rect.height * .5f) * res.y;
        rect.width *= res.x;
        rect.height *= res.y;
        
        rectTransform.anchoredPosition = new Vector2(rect.x, rect.y);
        rectTransform.sizeDelta = new Vector2(rect.width, rect.height);
    }

    static public void SetLeft(this RectTransform rt, float left)
    {
        rt.offsetMin = new Vector2(left, rt.offsetMin.y);
    }
    static public void SetRight(this RectTransform rt, float right)
    {
        rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
    }
    static public void SetTop(this RectTransform rt, float top)
    {
        rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
    }
    static public void SetBottom(this RectTransform rt, float bottom)
    {
        rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
    }
    static public void SetWidth(this RectTransform rt, float width)
    {
        rt.sizeDelta = new Vector2(width, rt.sizeDelta.y);
    }
    static public void SetHeight(this RectTransform rt, float height)
    {
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
    }
}
}