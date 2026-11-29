using UnityEngine;
using System.Reflection;

public class HoldHeightSegment : MonoBehaviour
{
    public PathFollower follower;   // your player, or leave empty to auto-find

    [Tooltip("While heading to any of these waypoints, the player's height is locked.")]
    public string[] destinationWaypoints = { "way8.1", "way16" };

    FieldInfo indexField;
    int lockedIndex = -1;           // waypoint index we're currently locked for
    float lockedY;

    void Start()
    {
        if (follower == null) follower = FindFirstObjectByType<PathFollower>();
        indexField = typeof(PathFollower).GetField("index", BindingFlags.Instance | BindingFlags.NonPublic);

        if (follower == null || indexField == null)
        {
            Debug.LogWarning("HoldHeightSegment: missing PathFollower or its 'index' field.");
            enabled = false;
        }
    }

    void LateUpdate()
    {
        int idx = (int)indexField.GetValue(follower);
        if (follower.waypoints != null && idx < follower.waypoints.Length)
        {
            Debug.Log("Current target: " + follower.waypoints[idx].name);
        }

        bool heading = follower.waypoints != null && idx >= 0 && idx < follower.waypoints.Length
                       && follower.waypoints[idx] != null
                       && System.Array.IndexOf(destinationWaypoints, follower.waypoints[idx].name) >= 0;

        if (!heading) { lockedIndex = -1; return; }

        Transform t = follower.transform;

        if (lockedIndex != idx)             // new segment: record the height we're leaving with
        {
            lockedY = t.position.y;
            lockedIndex = idx;
        }

        Vector3 p = t.position;
        p.y = lockedY;
        t.position = p;
        Debug.Log("Heading to: " + follower.waypoints[idx].name + ", locked at " + lockedY);
    }
}