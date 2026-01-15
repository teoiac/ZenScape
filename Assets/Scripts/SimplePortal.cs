using UnityEngine;

public class SimplePortal : MonoBehaviour
{
    public Transform destination;
    public float cooldown = 2f;
    
    private float lastTime;

    public string targetSpawnName;

    void Start()
    {
        if (destination == null)
        {
            // 1. Try manual override name
            if (!string.IsNullOrEmpty(targetSpawnName))
            {
                GameObject obj = GameObject.Find(targetSpawnName);
                if (obj != null) destination = obj.transform;
            }

            // 2. Auto-discovery based on Portal Name
            if (destination == null)
            {
                string lowerName = name.ToLower();
                if (lowerName.Contains("main"))
                {
                    GameObject obj = GameObject.Find("SpawnPoint_Main") ?? GameObject.Find("MainSpawn");
                    if (obj != null) destination = obj.transform;
                }
                else if (lowerName.Contains("mountain") || lowerName.Contains("island"))
                {
                    GameObject obj = GameObject.Find("SpawnPoint_Mountain");
                    if (obj != null) destination = obj.transform;
                }
            }

            // 3. Fallback/Warning
            if (destination == null)
            {
                Debug.LogWarning($"SimplePortal '{name}' has no destination! Please assign one in Inspector or name a SpawnPoint correctly.");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < lastTime + cooldown) return;
        
        if (other.CompareTag("Player") || other.name.Contains("XR") || other.name.Contains("Player"))
        {
            Transform root = other.transform;
            if (root.parent != null && root.parent.name.Contains("XR"))
                root = root.parent;
            
            // Reset velocity
            Rigidbody rb = root.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            // Teleport
            root.position = destination.position;
            root.rotation = destination.rotation;
            
            // Trigger cutscene
            IslandCutscene cut = destination.GetComponent<IslandCutscene>();
            if (cut != null) cut.TriggerSequence();
            
            lastTime = Time.time;
        }
    }
}
