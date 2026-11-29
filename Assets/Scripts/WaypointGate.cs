using UnityEngine;
using System.Reflection;

public class WaypointGate : MonoBehaviour
{
    [Header("References")]
    public PathFollower follower;         // your player, or leave empty to auto-find
    public Transform rock;                // the object that rises with SensorRise

    [Header("Gate")]
    public string gateWaypointName = "way8";   // the waypoint to hold at
    public float openY = 9f;                   // rock must reach this height
    public float tolerance = 0.05f;            // counts as "reached" within this distance

    private FieldInfo waitTimerField;
    private FieldInfo indexField;
    private bool holding;

    void Start()
    {
        if (follower == null)
            follower = FindFirstObjectByType<PathFollower>();

        if (follower == null || rock == null)
        {
            Debug.LogWarning("WaypointGate: assign the rock, and make sure a PathFollower is in the scene.");
            enabled = false;
            return;
        }

        waitTimerField = typeof(PathFollower).GetField("waitTimer", BindingFlags.Instance | BindingFlags.NonPublic);
        indexField = typeof(PathFollower).GetField("index", BindingFlags.Instance | BindingFlags.NonPublic);

        if (waitTimerField == null || indexField == null)
        {
            Debug.LogWarning("WaypointGate: couldn't find 'waitTimer' or 'index' in PathFollower (were they renamed?).");
            enabled = false;
        }
    }

    // LateUpdate so this runs after PathFollower's Update has counted the timer down
    void LateUpdate()
    {
        int idx = (int)indexField.GetValue(follower);
        if (follower.waypoints == null || idx < 0 || idx >= follower.waypoints.Length) return;

        bool atGate = follower.waypoints[idx] != null &&
                      follower.waypoints[idx].name == gateWaypointName;
        if (!atGate) { holding = false; return; }

        float timer = (float)waitTimerField.GetValue(follower);
        bool rockReady = rock.position.y >= openY - tolerance;

        if (!rockReady)
        {
            // Normal 2 second wait runs untouched; only step in when it's about to expire
            if (timer > 0f && timer < 0.5f)
            {
                waitTimerField.SetValue(follower, 0.5f);
                holding = true;
            }
        }
        else if (holding)
        {
            // Rock arrived while we were holding: release the player now
            waitTimerField.SetValue(follower, 0.0001f);
            holding = false;
        }
    }
}