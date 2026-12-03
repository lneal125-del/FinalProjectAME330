using UnityEngine;

public class GlobalWindSpring : MonoBehaviour
{
    [Range(0f, 3f)] public float input;
    public float stiffness = 3f;
    public float damping = 1f;
    public float holdTime = 1f;   // seconds the peak is held after input drops
    public float fadeTime = 1f;   // seconds to fade out after the hold

    static readonly int WindStrengthID = Shader.PropertyToID("_WindStrength");
    float value, velocity, held, timer;

    void Update()
    {
        if (input >= held)
        {
            held = input;
            timer = 0f;
        }
        else
        {
            timer += Time.deltaTime;
            if (timer > holdTime)
                held = Mathf.MoveTowards(held, input, Time.deltaTime * held / Mathf.Max(fadeTime, 0.01f));
        }

        float accel = stiffness * (held - value) - damping * velocity;
        velocity += accel * Time.deltaTime;
        value += velocity * Time.deltaTime;
        Shader.SetGlobalFloat(WindStrengthID, value);
    }
}