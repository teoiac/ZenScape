using UnityEngine;
using TMPro;

public class BreathingCueSimple : MonoBehaviour
{
    [Header("Zone detection")]
    [Tooltip("Tag on the trigger collider (the floor/room).")]
    public string breathingZoneTag = "BreathingZone";

    [Header("UI")]
    public TextMeshProUGUI instructionText;

    [Header("Message")]
    [TextArea(3, 6)]
    public string generalInstructions =
        "Follow the bulb:\n" +
        "• Inhale as it expands (~3s)\n" +
        "• Exhale as it contracts (~3s)\n" +
        "Breathe naturally and comfortably.";

    [Header("Door")]
    public Transform doorTransform;

    [Tooltip("Seconds before the door starts closing.")]
    public float closeDelay = 5f;

    public float doorClosedY = -90f;
    public float doorOpenY = -8f;
    public float doorRotateSpeed = 120f;

    [Header("Breathing Session")]
    public float inhaleDuration = 3f;
    public float exhaleDuration = 3f;
    public int cyclesToComplete = 4;

    bool inZone;
    bool breathingInProgress;
    Quaternion targetDoorRotation;
    Coroutine breathingRoutine;

    void Awake()
    {
        if (instructionText)
            instructionText.gameObject.SetActive(false);

        if (doorTransform)
        {
            Vector3 e = doorTransform.localEulerAngles;
            doorTransform.localRotation = Quaternion.Euler(e.x, doorOpenY, e.z);
            targetDoorRotation = doorTransform.localRotation;
        }
    }

    void Update()
    {
        if (doorTransform)
        {
            doorTransform.localRotation = Quaternion.RotateTowards(
                doorTransform.localRotation,
                targetDoorRotation,
                doorRotateSpeed * Time.deltaTime
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(breathingZoneTag)) return;

        inZone = true;

        if (instructionText)
        {
            instructionText.text = generalInstructions;
            instructionText.gameObject.SetActive(true);
        }

        StartBreathingSession();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(breathingZoneTag)) return;

        inZone = false;

        if (instructionText)
            instructionText.gameObject.SetActive(false);

        StopBreathingSession();
        SetDoorTargetAngle(doorOpenY);
    }

    void StartBreathingSession()
    {
        if (breathingInProgress) return;

        breathingInProgress = true;
        breathingRoutine = StartCoroutine(BreathingRoutine());
    }

    void StopBreathingSession()
    {
        if (!breathingInProgress) return;

        breathingInProgress = false;

        if (breathingRoutine != null)
        {
            StopCoroutine(breathingRoutine);
            breathingRoutine = null;
        }
    }

    System.Collections.IEnumerator BreathingRoutine()
    {
        // VR comfort delay
        yield return new WaitForSeconds(closeDelay);
        SetDoorTargetAngle(doorClosedY);

        int cycle = 0;

        while (cycle < cyclesToComplete)
        {
            yield return new WaitForSeconds(inhaleDuration);
            yield return new WaitForSeconds(exhaleDuration);
            cycle++;
        }

        SetDoorTargetAngle(doorOpenY);

        breathingInProgress = false;
        breathingRoutine = null;
    }

    void SetDoorTargetAngle(float yAngle)
    {
        if (!doorTransform) return;

        Vector3 e = doorTransform.localEulerAngles;
        targetDoorRotation = Quaternion.Euler(e.x, yAngle, e.z);
    }
}
