using UnityEngine;

public class Sound2 : MonoBehaviour
{
    [Header("References")]
    public GetArduinoData arduino;        // leave empty to auto-find
    public AudioSource audioSource;       // your shared AudioSource

    [Header("Trigger")]
    public int threshold = 50;           // value must exceed this to start tracking a spike
    public int rearmThreshold = 20;       // must fall below this before another can play
    public int dropMargin = 15;           // how far below the peak counts as "falling"
    public float maxTrackTime = 0.15f;    // play anyway if the value never falls (held reading)

    [Header("Sound")]
    public AudioClip clip;                // the sound to play
    [Range(0f, 1f)] public float maxVolume = 1f;   // volume at a reading of 1023
    public float curve = 1f;              // 1 = linear, below 1 boosts soft plucks, above 1 quietens them

    [Header("Debug (read only)")]
    public int lastPeak;
    public float lastVolume;

    private enum State { Idle, Tracking, WaitingRearm }
    private State state = State.Idle;
    private int peak;
    private float trackTimer;

    void Start()
    {
        if (arduino == null)
            arduino = FindFirstObjectByType<GetArduinoData>();

        if (arduino == null || clip == null)
        {
            Debug.LogWarning("Sound2: missing GetArduinoData or clip.");
            enabled = false;
            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning("Sound2: no shared audioSource assigned, creating one on this object.");
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

    void Update()
    {
        int v = arduino.pie2Val;

        switch (state)
        {
            case State.Idle:
                if (v > threshold)
                {
                    peak = v;
                    trackTimer = 0f;
                    state = State.Tracking;
                }
                break;

            case State.Tracking:
                trackTimer += Time.deltaTime;
                if (v > peak) peak = v;                          // still rising

                if (v < peak - dropMargin || trackTimer >= maxTrackTime)
                {
                    Play(peak);                                  // spike peaked: play the clip
                    state = (v < rearmThreshold) ? State.Idle : State.WaitingRearm;
                }
                break;

            case State.WaitingRearm:
                if (v < rearmThreshold) state = State.Idle;
                break;
        }
    }

    void Play(int peakValue)
    {
        lastPeak = peakValue;
        float strength = Mathf.Pow(Mathf.Clamp01(peakValue / 200f), Mathf.Max(0.01f, curve)); //change 1023 to 200
        lastVolume = strength * maxVolume;
        audioSource.PlayOneShot(clip, lastVolume);
    }
}