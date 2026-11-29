using UnityEngine;

public class RockRise : MonoBehaviour
{
    public GetArduinoData arduino;
    public Transform rock;

    float timer = -1f;   // -1 = idle

    void Start()
    {
        if (arduino == null) arduino = FindFirstObjectByType<GetArduinoData>();
        if (rock == null) rock = transform;
    }

    void LateUpdate()
    {
        if (arduino.pie7Val > 200 && timer < 0f)
            timer = 0f;

        if (timer >= 0f)
        {
            timer += Time.deltaTime;

            float y;
            if (timer < 1f) y = Mathf.Lerp(0f, 9f, timer);      // rise over 1 second
            else if (timer < 11f) y = 9f;                       // hold for 10 seconds
            else if (timer < 12f) y = Mathf.Lerp(9f, 0f, timer - 11f);  // go back down over 1 second
            else { y = 0f; timer = -1f; }

            Vector3 p = rock.position;
            p.y = y;
            rock.position = p;
        }
    }
}