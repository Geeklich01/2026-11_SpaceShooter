using UnityEditor;
using UnityEngine;

public class ForceReserializeTool
{
    [MenuItem("Tools/Force Reserialize All Assets")]
    public static void ReserializeAll()
    {
        AssetDatabase.ForceReserializeAssets();
        Debug.Log("All assets and .meta files have been reserialized.");
    }

    [MenuItem("Assets/Force Reserialize Selected")]
    public static void ReserializedSelected()
    {
        var paths = new string[Selection.assetGUIDs.Length];
        for (int i = 0; i < Selection.assetGUIDs.Length; i++)
        {
            paths[i] = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[i]);
        }

        AssetDatabase.ForceReserializeAssets(paths);
        Debug.Log("Selected assets and .meta files have been reserialized");
    }
}
