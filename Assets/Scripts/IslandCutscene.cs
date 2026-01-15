using UnityEngine;
using System.Collections;

public class IslandCutscene : MonoBehaviour
{
    public AudioSource sound1;
    public AudioSource sound2;
    public Transform baseMan;
    public GameObject creeper;
    
    public float riseHeight = 10.0f; // Increased depth
    public float riseDuration = 10.0f; // Slower rise

    [Header("Falling Texts")]
    public int textCount = 10;
    public float fallStartHeight = 900f;
    public float fallEndHeight = 50f;
    public float spawnRadius = 15f;

    private Vector3 originalPos;
    private bool triggered = false;

    void Awake()
    {
        // Auto-Wire References
        if (baseMan == null) {
            GameObject obj = GameObject.Find("Man_Mesh") ?? GameObject.Find("BaseMan");
            if (obj != null) baseMan = obj.transform;
        }
        
        if (creeper == null) {
            GameObject obj = GameObject.Find("FloatingWordCreeper");
            if (obj != null) creeper = obj;
        }

        if (sound1 == null || sound2 == null) {
            AudioSource[] srcs = GetComponents<AudioSource>();
            if (srcs.Length < 2) {
                 GameObject audioObj = GameObject.Find("IslandAudioSource");
                 if (audioObj != null) srcs = audioObj.GetComponents<AudioSource>();
            }
            if (srcs.Length > 0 && sound1 == null) sound1 = srcs[0];
            if (srcs.Length > 1 && sound2 == null) sound2 = srcs[1];
        }

        // Setup BaseMan (Hidden initially)
        if (baseMan != null)
        {
            originalPos = baseMan.position; // Capture final position
            baseMan.gameObject.SetActive(false);
        }
        
        // Hide Creeper initially (Template)
        if (creeper != null)
            creeper.SetActive(false);
            
        // Stop audio if playing
        if (sound1 != null) { sound1.playOnAwake = false; sound1.Stop(); }
        if (sound2 != null) { sound2.playOnAwake = false; sound2.Stop(); }
    }

    public void TriggerSequence()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(Cutscene());
    }

    IEnumerator Cutscene()
    {
        // 1. Immediate Action: Sound 1 (Loop, 2D) & Words
        if (sound1 != null) {
            Debug.Log($"IslandCutscene: Playing Sound 1. Clip: {(sound1.clip != null ? sound1.clip.name : "NULL")}");
            sound1.spatialBlend = 0f; // 2D Sound (heard everywhere)
            sound1.volume = 1f;       // Force max volume
            sound1.loop = true;
            sound1.Play();
        }
        else
        {
            Debug.LogWarning("IslandCutscene: Sound 1 is missing!");
        }
        
        // Spawn multiple texts along the fall path
        SpawnRegretTexts(); 
        
        // 2. Wait 20 seconds
        yield return new WaitForSeconds(20f);
        
        // 3. Man Rises from Water
        if (baseMan != null)
        {
            // Set position BEFORE activating
            Vector3 startPos = originalPos - Vector3.up * riseHeight;
            baseMan.position = startPos;
            
            baseMan.gameObject.SetActive(true);
            
            // Animate up
            float t = 0;
            while (t < riseDuration)
            {
                t += Time.deltaTime;
                float progress = Mathf.Clamp01(t / riseDuration);
                // Smooth easing
                progress = Mathf.SmoothStep(0f, 1f, progress); 
                
                baseMan.position = Vector3.Lerp(startPos, originalPos, progress);
                yield return null;
            }
            baseMan.position = originalPos;
        }

        // 4. Switch Audio
        if (sound1 != null) sound1.Stop();
        
        if (sound2 != null) {
            Debug.Log($"IslandCutscene: Playing Sound 2. Clip: {(sound2.clip != null ? sound2.clip.name : "NULL")}");
            sound2.spatialBlend = 0f; // 2D Sound
            sound2.volume = 1f;       // Force max volume
            sound2.loop = true;       // Assuming ambient loop, or false if just speech
            sound2.Play();
        }
        else
        {
            Debug.LogWarning("IslandCutscene: Sound 2 is missing!");
        }
    }

    void SpawnRegretTexts()
    {
        if (creeper == null) {
            Debug.LogWarning("IslandCutscene: Cannot spawn texts, Creeper template is missing!");
            return;
        }

        // We use the 'creeper' gameObject as a template and clone it
        for (int i = 0; i < textCount; i++)
        {
            // Calculate height (Linear distribution from Top to Bottom)
            float t = (float)i / (float)(textCount - 1); // 0 to 1
            float y = Mathf.Lerp(fallStartHeight, fallEndHeight, t); // e.g. 900 -> 50

            // Random horizontal position around the center (assuming center is 0,0 or portal dest)
            // If we want it around the ISLAND center, we should use transform.position or 0,0
            Vector2 randCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = new Vector3(randCircle.x, y, randCircle.y);
            
            // If the script is attached to the island center, use that as offset:
            spawnPos += new Vector3(transform.position.x, 0, transform.position.z);

            GameObject newText = Instantiate(creeper, spawnPos, Quaternion.identity);
            newText.name = $"RegretText_{y:F0}";
            newText.SetActive(true);
        }
        
        Debug.Log($"[IslandCutscene] Spawned {textCount} floating texts from Y={fallStartHeight} to Y={fallEndHeight}");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name.Contains("XR") || other.name.Contains("Player"))
            TriggerSequence();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying) return;

        // Auto-assign Audio Sources if missing
        if (sound1 == null || sound2 == null) {
            AudioSource[] srcs = GetComponents<AudioSource>();
            if (srcs.Length < 2) {
                 GameObject audioObj = GameObject.Find("IslandAudioSource");
                 if (audioObj != null) srcs = audioObj.GetComponents<AudioSource>();
            }
            if (srcs.Length > 0 && sound1 == null) sound1 = srcs[0];
            if (srcs.Length > 1 && sound2 == null) sound2 = srcs[1];
        }

        // Auto-assign Clips by Name
        if (sound1 != null && sound1.clip == null)
        {
            // Try specific file path
            sound1.clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/sound.wav");
            if (sound1.clip != null) {
                Debug.Log("[IslandCutscene] Auto-assigned 'sound.wav' to Sound 1");
                sound1.loop = true;
                sound1.playOnAwake = false;
            }
        }
        
        if (sound2 != null && sound2.clip == null)
        {
            sound2.clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/sound_2.wav");
            if (sound2.clip != null) {
                Debug.Log("[IslandCutscene] Auto-assigned 'sound_2.wav' to Sound 2");
                sound2.loop = true;
                sound2.playOnAwake = false;
            }
        }
    }
#endif
}
