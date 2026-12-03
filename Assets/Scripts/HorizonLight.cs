using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class HorizonLight : MonoBehaviour
{
    [Header("References")]
    public GetArduinoData arduino;        // leave empty to auto-find
    public Light Horizon;                 // drag directional light here

    [Header("Intensity (Lux)")]
    public float minIntensity = 0f;       // resting level
    public float maxIntensity = 30000f;   // level at pie2Val = fullScaleValue
    public int fullScaleValue = 150;      // sensor reading that counts as full intensity (was hard-coded 150)

    [Header("Decay")]
    public float decayTime = 1f;          // seconds for a full-strength spike to fade back to min

    [Header("Debug (read only)")]
    public float currentIntensity;

    private HDAdditionalLightData hd;

    void Start()
    {
        if (arduino == null)
            arduino = FindFirstObjectByType<GetArduinoData>();

        if (Horizon == null)
        {
            // fall back to the first directional light in the scene
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional) { Horizon = l; break; }
            }
        }

        if (arduino == null || Horizon == null)
        {
            Debug.LogWarning("HorizonLight: missing GetArduinoData or a directional light.");
            enabled = false;
            return;
        }

        hd = Horizon.GetComponent<HDAdditionalLightData>();
        if (hd == null)
        {
            Debug.LogWarning("HorizonLight: the light has no HDAdditionalLightData component.");
            enabled = false;
            return;
        }

        currentIntensity = minIntensity;
    }

    void Update()
    {
        float t = Mathf.Clamp01(arduino.pie2Val / (float)fullScaleValue);
        float target = Mathf.Lerp(minIntensity, maxIntensity, t);

        // Jump up with the spike
        if (target > currentIntensity)
            currentIntensity = target;

        // Always decay toward the resting level (linear, full range drains in decayTime)
        float decayRate = (maxIntensity - minIntensity) / Mathf.Max(0.01f, decayTime);
        currentIntensity = Mathf.Max(minIntensity, currentIntensity - decayRate * Time.deltaTime);

        hd.SetIntensity(currentIntensity, UnityEngine.Rendering.LightUnit.Lux);
    }
}