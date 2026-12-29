using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public static class EditUtils
{

    public static void AddCornerEditTriggers(this GameObject gameObject, bool bl = false, bool tl = false, bool tr = false, bool br = false, bool top = false, string tag = null)
    {
        if (bl)
        {
            gameObject.AddCornerEditTrigger(new Vector3(0,0,0), tag);
            if(top)
                gameObject.AddCornerEditTrigger(new Vector3(0,1,0), tag);
        }
        if (tl)
        {
            gameObject.AddCornerEditTrigger(new Vector3(0,0,1), tag);
            if(top)
                gameObject.AddCornerEditTrigger(new Vector3(0,1,1), tag);
        }
        if (tr)
        {
            gameObject.AddCornerEditTrigger(new Vector3(1,0,1), tag);
            if(top)
                gameObject.AddCornerEditTrigger(new Vector3(1,1,1), tag);
        }
        if (br)
        {
            gameObject.AddCornerEditTrigger(new Vector3(1,0,0), tag);
            if(top)
                gameObject.AddCornerEditTrigger(new Vector3(1,1,0), tag);
        }
    }

    public static SphereCollider AddCornerEditTrigger(this GameObject gameObject, Vector3 corner, string tag = null)
    {
        if (string.IsNullOrEmpty(tag))
            tag = Editing.TAG_EDITTRIGGER;
        var obj = new GameObject("EditTrigger");
        obj.transform.SetParent(gameObject.transform);
        obj.transform.ResetTRS();
        var c = obj.AddComponent<SphereCollider>();
        c.isTrigger = true;
        c.radius = 0.1f;
        obj.transform.localPosition = corner;
        if (!string.IsNullOrEmpty(tag))
            c.tag = tag;
        return c;
    }

    public static void DebugDrawTrigger(GameObject triggerObj)
    {
        var p = triggerObj.transform.position;
        Debug.DrawLine(p + Vector3.right * .5f, p + Vector3.left * .5f, Color.green, .05f);
        Debug.DrawLine(p + Vector3.up * .5f, p + Vector3.down * .5f, Color.green, .05f);
        Debug.DrawLine(p + Vector3.forward * .5f, p + Vector3.back * .5f, Color.green, .05f);
    }
}
}