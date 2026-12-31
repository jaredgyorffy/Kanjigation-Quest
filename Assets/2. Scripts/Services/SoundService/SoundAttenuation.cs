using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSoundAttenuation", menuName = "ScriptableObjects/Sound/SoundAttenuation")]
[System.Serializable]
public class SoundAttenuation : ScriptableObject
{
    [Range(0f, 5f)]
    public float dopplerLevel = 1;
    [Range(0f,360f)]
    public float spread;

    public AudioRolloffMode volumeRolloff = AudioRolloffMode.Linear;

    [Tooltip("The minimum and Maximum distance that the clip can be heard at"), MinMaxSlider(0, 500)]
    public Vector2 distanceMinMax = new Vector2(0, 50);
}


