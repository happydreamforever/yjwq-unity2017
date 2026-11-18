
using UnityEngine;

namespace EditorSupport
{
    public static class LayerName
    {
        public const string Walkable = "Walkable";
        public const string ReceiveShadow = "ReceiveShadow";
    }

    public static class LayerDefine
    {
        public readonly static int Walkable = UnityEngine.LayerMask.NameToLayer(LayerName.Walkable);
        public readonly static int ReceiveShadow = UnityEngine.LayerMask.NameToLayer(LayerName.ReceiveShadow);

    }

    public static class LayerMask
    {
        public readonly static int Walkable = 1 << LayerDefine.Walkable;
        public readonly static int ReceiveShadow = 1 << LayerDefine.ReceiveShadow;
    }
}

