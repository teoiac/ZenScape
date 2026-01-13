using UnityEngine;
using System.Linq;

[ExecuteAlways]
public class McpTest : MonoBehaviour
{
    void OnEnable()
    {
        // Search for objects with "Fence_Beam" (case insensitive interaction)
        // or just "Fence" and "Beam"
        var all = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        var found = all
            .Where(g => g.name.Contains("Fence") || g.name.Contains("Beam"))
            .OrderBy(g => g.name)
            .ToList();

        Debug.Log($"[McpTest] Found {found.Count} matches for 'Fence' or 'Beam'.");
        foreach (var f in found)
        {
            Debug.Log($"[McpTest] Found: {f.name} (ID: {f.GetInstanceID()}) at {f.transform.position}");
        }
    }
}