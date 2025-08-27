using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("References")]
    public SoundEffect[] SoundEffects;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        foreach (SoundEffect s in SoundEffects)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = false; // all SFX are one-shot
            s.source.spatialBlend = 0f;
        }
    }

    public void Play(string name)
    {
        SoundEffect s = Array.Find(SoundEffects, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning("Sound not found: " + name);
            return;
        }

        if (s.clip == null)
        {
            Debug.LogError("No clip assigned for sound: " + name);
            return;
        }

        s.source.PlayOneShot(s.clip, s.volume);
    }
}