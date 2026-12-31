using UnityEngine.Audio;
using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;

    [Range(0f,2f)]
    public float maxVolume = 1;
    [Range(0f, 2f)]
    public float minVolume = 1;
    [Range(0.1f,3f)]
    public float maxPitch = 1f;
    [Range(0.1f, 3f)]
    public float minPitch = 1f;

    public bool loop = false;

    [HideInInspector]
    public AudioSource source;
}
