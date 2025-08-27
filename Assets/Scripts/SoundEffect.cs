using UnityEngine;

[System.Serializable]

public class SoundEffect
{
    public string name;
    public AudioClip clip;

    [Range(0.2f, 1.5f)]
    public float volume;
    [Range(0.2f, 1.5f)]
    public float pitch;

    public bool loop;

    [HideInInspector]
    public AudioSource source;
}