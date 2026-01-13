using UnityEngine;

public class SimplePortal : MonoBehaviour
{
    public Transform destination;
    public float cooldown = 2f;
    
    private float lastTime;

    void Start()
    {
        if (destination == null)
        {
            GameObject destObj = GameObject.Find("SpawnPoint_Mountain");
            if (destObj != null) destination = destObj.transform;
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
