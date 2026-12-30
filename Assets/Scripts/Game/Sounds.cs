using UnityEngine;
using UnityEngine.InputSystem;

// Lives on the platform object, so the music carries across levels. Muting and pausing stay with the platform lifecycle (AudioListener).
public class Sounds : MonoBehaviour
{
    const int Voices = 8;
    const float MusicVolume = 0.3f;

    // By Sound: the least time between two plays, and how loud
    static readonly float[] Gaps = { 0.15f, 0.15f, 0.15f, 0.07f, 0.09f, 0.5f, 0.5f, 0.5f };
    static readonly float[] Volumes = { 0.16f, 0.3f, 0.26f, 0.3f, 0.3f, 0.9f, 0.8f, 0.7f };

    static Sounds instance;

    [SerializeField] AudioClip[] clips;
    [SerializeField] AudioClip music;

    readonly AudioSource[] voices = new AudioSource[Voices];
    readonly float[] lastPlayed = new float[8];
    AudioSource musicVoice;
    int nextVoice;
    bool started;

    public static void Play(Sound sound)
    {
        if (instance != null && instance.started)
        {
            instance.PlayNow((int)sound);
        }
    }

    void Awake()
    {
        if (instance != null)
        {
            enabled = false; // a scene load brings a second platform object, which destroys itself
            return;
        }

        instance = this;
        for (int i = 0; i < Voices; i++)
        {
            voices[i] = AddVoice();
        }
        musicVoice = AddVoice();
        musicVoice.clip = music;
        musicVoice.loop = true;
        musicVoice.volume = MusicVolume;
    }

    // Nothing plays before the first touch.
    void Update()
    {
        if (!started && Pointer.current != null && Pointer.current.press.isPressed)
        {
            started = true;
            musicVoice.Play();
        }
    }

    void PlayNow(int sound)
    {
        float now = Time.time;
        if (now >= lastPlayed[sound] && now - lastPlayed[sound] < Gaps[sound])
        {
            return;
        }

        lastPlayed[sound] = now;
        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % Voices;
        voice.clip = clips[sound];
        voice.volume = Volumes[sound];
        voice.pitch = Random.Range(0.96f, 1.04f);
        voice.Play();
    }

    AudioSource AddVoice()
    {
        var voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0f;
        return voice;
    }
}
