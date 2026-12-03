using UnityEngine;

public class SensorHeight : MonoBehaviour
{
    [Header("References")]
    public GetArduinoData arduino;        // leave empty to auto-find
    public PathFollower follower;         // drag your player here, or leave empty to auto-find

    [Header("Height")]
    public float minHeight = 0.5f;        // resting height
    public float maxHeight = 5f;          // height at full scale
    public int fullScaleValue = 200;      // sensor reading that counts as maxHeight (was hard-coded 200)
    public float riseSmoothTime = 0.5f;   // smoothing on the way up
    public float fallSmoothTime = 2f;     // smoothing on the way down
    public float holdAtPeak = 0f;         // optional pause at the top before falling
    public float arriveTolerance = 0.05f; // counts as "reached" within this distance

    [Header("Debug (read only)")]
    public float currentHeight;
    public float peakTarget;

    private float velocity;
    private bool rising;
    private float holdTimer;

    void Start()
    {
        if (arduino == null)
            arduino = FindFirstObjectByType<GetArduinoData>();
        if (follower == null)
            follower = FindFirstObjectByType<PathFollower>();

        if (arduino == null || follower == null)
        {
            Debug.LogWarning("SensorHeight: missing GetArduinoData or PathFollower in the scene.");
            enabled = false;
            return;
        }

        currentHeight = minHeight;
        peakTarget = minHeight;
    }

    void Update()
    {
        float t = Mathf.Clamp01(arduino.pie3Val / (float)fullScaleValue);
        float sensorTarget = Mathf.Lerp(minHeight, maxHeight, t);

        // A higher reading raises the latched peak and starts (or continues) a rise
        if (sensorTarget > peakTarget)
        {
            peakTarget = sensorTarget;
            rising = true;
        }

        if (rising)
        {
            currentHeight = Mathf.SmoothDamp(currentHeight, peakTarget, ref velocity, riseSmoothTime);

            if (Mathf.Abs(peakTarget - currentHeight) <= arriveTolerance)
            {
                currentHeight = peakTarget;
                velocity = 0f;
                rising = false;
                holdTimer = holdAtPeak;
            }
        }
        else if (holdTimer > 0f)
        {
            holdTimer -= Time.deltaTime;
        }
        else
        {
            // Peak reached: now follow the sensor (which has dropped back) down
            peakTarget = Mathf.Max(sensorTarget, minHeight);
            currentHeight = Mathf.SmoothDamp(currentHeight, peakTarget, ref velocity, fallSmoothTime);
        }

        follower.heightAboveTerrain = currentHeight;
    }
}