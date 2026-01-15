using UnityEngine;

public class DebugAudioScanner : MonoBehaviour
{
    void Start()
    {
        Debug.Log("--- Audio Debug Scan Starting ---");
        
        // Check Listener
        AudioListener listener = FindAnyObjectByType<AudioListener>();
        if (listener == null) Debug.LogError("❌ CRITICAL: No AudioListener found in scene! You won't hear anything.");
        else Debug.Log($"✅ AudioListener found on {listener.gameObject.name}");

        // Check Sources
        AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        Debug.Log($"Found {sources.Length} AudioSources:");

        foreach (var s in sources)
        {
            string status = s.isPlaying ? "Playing" : "Stopped";
            string clipName = s.clip != null ? s.clip.name : "None";
            string log = $"🔊 '{s.gameObject.name}' | Clip: {clipName} | Vol: {s.volume} | State: {status} | Loop: {s.loop} | Mute: {s.mute} | Enabled: {s.enabled}";
            
            if (s.volume < 0.01f) log += " ⚠️ LOW VOLUME";
            if (!s.enabled) log += " ⚠️ COMPONENT DISABLED";
            if (!s.gameObject.activeInHierarchy) log += " ⚠️ OBJECT DISABLED";

            Debug.Log(log);
            
            // AUTOMATICALLY UNMUTE/PLAY LOBBY MUSIC IF FOUND
            // Heuristic: If it has "Lobby" or "Music" in name and not playing
            if (!s.isPlaying && (s.gameObject.name.Contains("Lobby") || s.gameObject.name.Contains("Music") || s.gameObject.name.Contains("Audio")))
            {
                if (s.clip != null)
                {
                    Debug.Log($"⚡ Attempting to FORCE PLAY: {s.gameObject.name}");
                    s.volume = 1f;
                    s.mute = false;
                    s.Play();
                }
            }
        }
        Debug.Log("--- Audio Debug Scan Complete ---");
    }
}
