using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DoodleStudioWorld.DoodleStudio;
using DoodleStudioWorld.WorldStudio;
using System.Linq;

namespace DoodleStudioWorld
{
using RuntimeAnimationBrush = SplineFactory.RuntimeAnimationBrush;
public class DebugHelper : MonoBehaviour
{
    [System.Serializable]
    public class UndoDrawingData {
        public Undo.UndoData data;
        public List<Texture2D> textures;

        internal void Populate(Undo.UndoData data)
        {
            this.data = data;
            
            textures = new List<Texture2D>();
            if (data.objectToPreserve is List<Color32[]>)
            {
                foreach(var pixels in (List<Color32[]>)data.objectToPreserve)
                {
                    if (pixels.Length == 0)
                        continue;
                    var tex = new Texture2D(AnimationFactory.CurrentDrawableAnimation.Animation.Width, AnimationFactory.CurrentDrawableAnimation.Animation.Height);
                    tex.SetPixels32(pixels);
                    tex.Apply();
                    textures.Add(tex);
                }
            } else if (data.objectToPreserve is Color32[])
            {
                var pixels = (Color32[])data.objectToPreserve;
                if (pixels.Length == 0)
                    return;
                var tex = new Texture2D(AnimationFactory.CurrentDrawableAnimation.Animation.Width, AnimationFactory.CurrentDrawableAnimation.Animation.Height);
                tex.SetPixelData(pixels, 0);
                tex.Apply();
                textures.Add(tex);
            }
        }
    }
    [Header("Doodle")]
    public List<UndoDrawingData> _undoStackDrawData = new List<UndoDrawingData>();
    public List<UndoDrawingData> _redoStackDrawData = new List<UndoDrawingData>();
    List<Undo.UndoData> _undoStackDraw;
    List<Undo.UndoData> _redoStackDraw;

    public DoodleStudio.Animation currentAnimEditable;

    [Header("World")]
    public string selection;
    public SelectableTag selectedTag;
    public List<Undo.UndoData> _undoStackWorld;
    public List<Undo.UndoData> _redoStackWorld;
    public Project currentProjectEditable;
    public Room currentRoomEditable;
    public RoomLoaderInfo roomLoaderInfo;

    [Header("Raycast")]
    public GameObject[] raycastHits = new GameObject[32];
    public GameObject raycastTest;


    [System.Serializable]
    public class RoomLoaderInfo
    {
        [System.Serializable]
        public class DictRef<T> { public string guid; public T value; }

        public List<DictRef<StickerTag>> stickers = new List<DictRef<StickerTag>>();
        public List<DictRef<SplineTag>> brushes = new List<DictRef<SplineTag>>();
        public List<DictRef<PaintableTag>> paintables = new List<DictRef<PaintableTag>>();
        public List<DictRef<PropTag>> props = new List<DictRef<PropTag>>();
        public List<DictRef<PortalTag>> portals = new List<DictRef<PortalTag>>();
        public List<DictRef<BuildingFactory.RuntimeBuilding>> buildings = new List<DictRef<BuildingFactory.RuntimeBuilding>>();
        public List<DictRef<ScriptTag>> scriptTriggers = new List<DictRef<ScriptTag>>();


        public void Update()
        {
            RoomLoader.Instance.DebugDicts(out var stickers, out var brushes, out var paintables, out var props, out var portals, out var buildings, out var scripts);

            this.stickers = stickers.Select(s => new RoomLoaderInfo.DictRef<StickerTag> { guid = s.Key, value = s.Value }).ToList();
            this.brushes = brushes.Select(b => new RoomLoaderInfo.DictRef<SplineTag> { guid = b.Key, value = b.Value }).ToList();
            this.paintables = paintables.Select(p => new RoomLoaderInfo.DictRef<PaintableTag> { guid = p.Key, value = p.Value }).ToList();
            this.props = props.Select(p => new RoomLoaderInfo.DictRef<PropTag> { guid = p.Key, value = p.Value }).ToList();
            this.portals = portals.Select(p => new RoomLoaderInfo.DictRef<PortalTag> { guid = p.Key, value = p.Value }).ToList();
            this.buildings = buildings.Select(p => new RoomLoaderInfo.DictRef<BuildingFactory.RuntimeBuilding> { guid = p.Key, value = p.Value }).ToList();
            this.scriptTriggers = scripts.Select(p => new RoomLoaderInfo.DictRef<ScriptTag> { guid = p.Key, value = p.Value }).ToList();
        }
    }

    void Start()
    {
        if (!Application.isEditor)
        {
            enabled = false;
            return;
        }

        roomLoaderInfo = new RoomLoaderInfo();

        Undo.Doodle.onUndoRedoStackChanged += () => {
            Undo.Doodle.DebugStacks(ref _undoStackDraw, ref _redoStackDraw);
            foreach (var u in _undoStackDrawData)
            {
                if (u.textures != null)
                    u.textures.ForEach(t => Destroy(t));
            }
            _undoStackDrawData.Clear();
            foreach (var u in _undoStackDraw)
            {
                var d = new UndoDrawingData();
                d.Populate(u);
                _undoStackDrawData.Add(d);
            }
            foreach (var u in _redoStackDrawData)
            {
                if (u.textures != null)
                    u.textures.ForEach(t => Destroy(t));
            }
            _redoStackDrawData.Clear();
            foreach (var u in _redoStackDraw)
            {
                var d = new UndoDrawingData();
                d.Populate(u);
                _redoStackDrawData.Add(d);
            }
        };

        Undo.World.onUndoRedoStackChanged += () => Undo.World.DebugStacks(ref _undoStackWorld, ref _redoStackWorld);

        
    }

    void Update()
    {
        

        currentRoomEditable = RoomFactory.CurrentEditable != null ? RoomFactory.CurrentEditable.Room : null;
        currentAnimEditable = AnimationFactory.CurrentDrawableAnimation != null ? AnimationFactory.CurrentDrawableAnimation.Animation : null;
        currentProjectEditable = ProjectFactory.CurrentEditable != null ? ProjectFactory.CurrentEditable.Project : null;

        roomLoaderInfo.Update();

        selection = Editing.Selection.GUID;
        Editing.Selection.TryGetSelectedInstantiatedObject(out selectedTag);

        var cam = WorldStudioMain.instance.camera;
        var p = new Vector2(Input.mousePosition.x / Screen.width, Input.mousePosition.y / Screen.height);
        Editing.TryRaycastTouchAll(p, out var hitCount);
        System.Array.Resize(ref raycastHits, Mathf.Max(32, hitCount));
        for(int i = 0; i < hitCount; i++)
        {
            raycastHits[i] = Editing.Hits[i].collider.gameObject;
        }

        raycastTest = null;
        if (Editing.TryRaycastTouch(p, out var hit, Editing.Tags.Player))
            raycastTest = hit.transform.gameObject;


    }
}
}