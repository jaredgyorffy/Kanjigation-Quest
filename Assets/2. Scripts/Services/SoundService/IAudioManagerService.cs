using UnityEngine;

public interface IAudioManagerService : ILocatableService
{
    public AudioSource Play(string name, bool looping = false);
    public AudioSource Play(string name, float pitch, float volume, bool looping = false);
    public AudioSource PlayAtPosition(string name, Vector3 position);
    public AudioSource PlayAtPosition(string name, Vector3 position, float volume = 0, float pitch = 0, bool looping = false);
    public AudioSource PlayParented(string name, Transform transform, float volume = 0, float pitch = 0, bool looping = false);
    public void Stop(string name);
    public void SetAudioSettings(float masterVolume, float sfxVolume, float uiVolume);
    public void SetMute(bool mute);
}
