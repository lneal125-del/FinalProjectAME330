using UnityEngine;
using System.Reflection;

public class SensorSkipWait : MonoBehaviour
{
    [Header("References")]
    public GetArduinoData arduino;        // leave empty to auto-find
    public PathFollower follower;         // drag your player here, or leave empty to auto-find
    public AudioSource audioSource;       // your shared AudioSource

    [Header("Wait")]
    public float defaultWait = 2f;        // wait at each waypoint

    [Header("Trigger")]
    public float rearmDelay = 0.08f;      // signal must stay at 0 this long before another skip can trigger

    [Header("Sound")]
    public AudioClip skipClip;            // played when the signal goes to 1
    [Range(0f, 1f)] public float clipVolume = 1f;
    public bool playOnlyWhileWaiting = false;  // true = sound only plays if the player is actually waiting

    private FieldInfo waitTimerField;
    private bool armed = true;
    private float zeroTimer;              // how long the signal has been 0

    void Start()
    {
        if (arduino == null)
            arduino = FindFirstObjectByType<GetArduinoData>();
        if (follower == null)
            follower = FindFirstObjectByType<PathFollower>();

        if (arduino == null || follower == null)
        {
            Debug.LogWarning("SensorSkipWait: missing GetArduinoData or PathFollower in the scene.");
            enabled = false;
            return;
        }

        waitTimerField = typeof(PathFollower).GetField(
            "waitTimer", BindingFlags.Instance | BindingFlags.NonPublic);

        if (waitTimerField == null)
        {
            Debug.LogWarning("SensorSkipWait: couldn't find 'waitTimer' in PathFollower (was it renamed?).");
            enabled = false;
            return;
        }

        if (audioSource == null && skipClip != null)
        {
            Debug.LogWarning("SensorSkipWait: no shared audioSource assigned, creating one on this object.");
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        follower.waitAtWaypoint = defaultWait;
    }

    void Update()
    {
        bool pressed = arduino.pie1Val == 1;

        if (pressed)
        {
            zeroTimer = 0f;
            if (armed)
            {
                armed = false;
                Skip();
            }
        }
        else
        {
            zeroTimer += Time.deltaTime;
            if (!armed && zeroTimer >= rearmDelay)
                armed = true;
        }
    }

    void Skip()
    {
        float timer = (float)waitTimerField.GetValue(follower);
        bool waiting = timer > 0f;

        if (waiting)
            waitTimerField.SetValue(follower, 0.0001f);   // PathFollower finishes the wait on its next Update

        if (skipClip != null && audioSource != null && (waiting || !playOnlyWhileWaiting))
            audioSource.PlayOneShot(skipClip, clipVolume);
    }
}