using UnityEngine;

public class NPCInteractable : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] speechClips;
    public string characterName = "BaseMan";

    void Start()
    {
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void Interact()
    {
        Debug.Log($"{characterName}: Hello!");
        if (speechClips != null && speechClips.Length > 0 && audioSource != null)
        {
            audioSource.clip = speechClips[Random.Range(0, speechClips.Length)];
            audioSource.Play();
        }
    }
    
    // Simple click support for non-VR or editor testing
    void OnMouseDown()
    {
        Interact();
    }
}
