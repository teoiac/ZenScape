using UnityEngine;
using System.Collections;

public class IslandCutscene : MonoBehaviour
{
    public AudioSource sound1;
    public AudioSource sound2;
    public Transform baseMan;
    public GameObject creeper;
    
    private Vector3 originalScale;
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
            if (srcs.Length == 0) {
                 GameObject audioObj = GameObject.Find("IslandAudioSource");
                 if (audioObj != null) srcs = audioObj.GetComponents<AudioSource>();
            }
            
            if (srcs.Length >= 1) sound1 = srcs[0];
            if (srcs.Length >= 2) sound2 = srcs[1];
        }

        // Hide BaseMan
        if (baseMan != null)
        {
            originalScale = baseMan.localScale;
            baseMan.localScale = Vector3.zero;
            baseMan.gameObject.SetActive(false);
        }
        
        // Hide Creeper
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
        // Play first sound
        if (sound1 != null) sound1.Play();
        
        // Wait 10s, show creeper
        yield return new WaitForSeconds(10f);
        if (creeper != null) creeper.SetActive(true);
        
        // Wait 5s more (total 15s), show baseman
        yield return new WaitForSeconds(5f);
        if (baseMan != null)
        {
            baseMan.gameObject.SetActive(true);
            if (sound2 != null) sound2.Play();
            
            // Scale up
            float t = 0;
            while (t < 2f)
            {
                baseMan.localScale = Vector3.Lerp(Vector3.zero, originalScale, t / 2f);
                t += Time.deltaTime;
                yield return null;
            }
            baseMan.localScale = originalScale;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name.Contains("XR"))
            TriggerSequence();
    }
}
