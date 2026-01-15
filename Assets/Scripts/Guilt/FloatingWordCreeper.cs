using UnityEngine;
using TMPro;

public class FloatingWordCreeper : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2.0f;
    public float radius = 5.0f;
    public float heightVariance = 1.0f;

    [Header("Text")]
    public TMP_Text label;
    public string[] guiltPhrases = new string[] {
        "Why didn't I?",
        "It's my fault",
        "Should have known",
        "I'm sorry",
        "Too late",
        "Regret",
        "Why?",
        "If only..."
    };

    private Vector3 startPos;
    private float timeOffset;

    void Start()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        
        startPos = transform.position;
        timeOffset = Random.Range(0f, 100f);

        if (label != null && guiltPhrases.Length > 0)
        {
            label.text = guiltPhrases[Random.Range(0, guiltPhrases.Length)];
        }
    }

    void Update()
    {
        // Simple orbiting/wandering logic
        float time = Time.time + timeOffset;
        
        float x = Mathf.Sin(time * speed * 0.5f) * radius;
        float z = Mathf.Cos(time * speed * 0.3f) * radius;
        float y = Mathf.Sin(time * speed) * heightVariance;

        transform.position = startPos + new Vector3(x, y, z);

        // Face the player/camera
        if (Camera.main != null)
        {
            // Rotate the entire object or just the text? 
            // Usually butterflies fly forward, so we might want to billboard just the text.
            // For now, let's rotate the whole object to look at player for creepiness, 
            // or assume the mesh handles it.
            // Let's billboard the text specifically if separated, but if simple, look at camera.
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0); // Fix text being backwards usually
        }
    }
}
