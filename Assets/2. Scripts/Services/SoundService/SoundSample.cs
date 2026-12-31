using NaughtyAttributes;
using UnityEngine;


[CreateAssetMenu(fileName = "NewSoundSample", menuName = "ScriptableObjects/Sound/SoundSample")]
[System.Serializable]
public class SoundSample : ScriptableObject
{
    public string soundName;
    public Soundcategory soundCategory;
    public AudioClip[] clips;
    [Tooltip("The minimum and Maximum volume to randomly play this clip at"), MinMaxSlider(0, 1)]
    public Vector2 volumeMinMax = new Vector2(1, 1);
    [Tooltip("The minimum and Maximum pitch to randomly play this clip at"), MinMaxSlider(0.1f, 3)]
    public Vector2 pitchMinMax = new Vector2(0.9f,1.1f);

    public SoundAttenuation attenuation;

    [HideInInspector]
    public AudioSource source;
}

public enum Soundcategory
{
    None = 0,
    SFX = 1,
    UI = 2,
}