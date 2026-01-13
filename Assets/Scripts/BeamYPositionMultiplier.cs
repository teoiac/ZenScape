using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;


public class BeamYPositionMultiplier : MonoBehaviour
{
    [MenuItem("Tools/Multiply Beam Y Position by 2")]
    public static void MultiplyBeamYPositions()
    {
        string[] beamPrefabPaths = new string[]
        {
            "Assets/EmaceArt/Fences 2026/Prefabs/Fence/Beam",
            "Assets/EmaceArt/Fences 2026/Prefabs/Fence/SolidBeam"
        };

        int modifiedCount = 0;

        foreach (string folderPath in beamPrefabPaths)
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { folderPath });
            
            foreach (string guid in prefabGuids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                
                if (prefab != null)
                {
                    Vector3 currentPos = prefab.transform.localPosition;
                    prefab.transform.localPosition = new Vector3(currentPos.x, currentPos.y * 2f, currentPos.z);
                    
                    EditorUtility.SetDirty(prefab);
                    modifiedCount++;
                    Debug.Log($"Modified: {prefabPath} - Y: {currentPos.y} -> {currentPos.y * 2f}");
                }
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Total prefabs modified: {modifiedCount}");
    }
}
#endif
