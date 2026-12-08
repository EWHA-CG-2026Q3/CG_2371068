using UnityEditor;
using UnityEngine;

namespace SilentPavilion.Final
{
    [CustomEditor(typeof(FinalMask))]
    public sealed class FinalMaskInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (!DrawDefaultInspector() || EditorApplication.isPlayingOrWillChangePlaymode) return;
            var mask = (FinalMask)target;
            Mesh asset = mask.GetComponent<MeshFilter>().sharedMesh;
            if (asset == null || !AssetDatabase.Contains(asset)) return;
            Mesh update = mask.Build();
            update.name = asset.name;
            Undo.RecordObject(asset, "Reshape carved mask");
            EditorUtility.CopySerialized(update, asset);
            DestroyImmediate(update);
            EditorUtility.SetDirty(asset);
        }
    }
}
