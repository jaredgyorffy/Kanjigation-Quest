using UnityEngine.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : IAudioManagerService
{
    public SoundSampleLibrary sounds;
    private GameObject audioParent;
    private float masterVolume;
    private float sfxVolume;
    private float uiVolume;
    bool mute;

    public bool ShouldUnregisterOnSceneChange => false;
    public AudioManager(SoundSampleLibrary soundLibrary)
    {
        sounds = soundLibrary;
    }

    public void OnAfterGameplaySceneLoad()
    {
        InitializeGlobalSoundsIfNull();
        InitializeVolumeSettings();
    }

    private void InitializeVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1);
        uiVolume = PlayerPrefs.GetFloat("UIVolume", 1);
    }

    public void SetAudioSettings(float masterVolume, float sfxVolume, float uiVolume)
    {
        this.masterVolume = masterVolume;
        this.sfxVolume = sfxVolume;
        this.uiVolume = uiVolume;
    }

    public void SetMute(bool mute)
    {
        this.mute = mute;
    }

    private void InitializeGlobalSoundsIfNull()
    {
        if (audioParent == null)
        {
            audioParent = new GameObject("GlobalSounds");
            InitializeGlobalSounds();
        }
    }

    private void InitializeGlobalSounds()
    {
        InitializeGlobalSoundsIfNull();
        foreach (SoundSample s in sounds.soundSampleLibrary)
        {
            s.source = audioParent.AddComponent<AudioSource>();

            s.source.volume = 1;
            s.source.pitch = 1;

            InitializeAudioSource(s, ref s.source);
        }
    }

    private void InitializeAudioSource(SoundSample s, ref AudioSource a)
    {
        a.clip = s.clips[0];
        a.dopplerLevel = s.attenuation.dopplerLevel;
        a.spread = s.attenuation.spread;
        a.rolloffMode = s.attenuation.volumeRolloff;
        a.minDistance = s.attenuation.distanceMinMax.x;
        a.maxDistance = s.attenuation.distanceMinMax.y;
    }

    private SoundSample GetSound(string name)
    {
        foreach (SoundSample s in sounds.soundSampleLibrary)
        {
            if (s.soundName == name)
            {
                return s;
            }
        }
        return null;
    }

    public float GetSoundCategoryVolume(Soundcategory category)
    {
        switch (category)
        {
        case Soundcategory.None:
            return 1;
        case Soundcategory.SFX:
            return sfxVolume;
        case Soundcategory.UI:
            return uiVolume;
        default:
            return 1;
        }
    }

    public AudioSource Play(string name, bool looping = false)
    {

        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }
        int index = UnityEngine.Random.Range(0, play.clips.Length);
        play.source.clip = play.clips[index];
        play.source.pitch = UnityEngine.Random.Range(play.pitchMinMax.x, play.pitchMinMax.y);
        play.source.volume = UnityEngine.Random.Range(play.volumeMinMax.x, play.volumeMinMax.y) * masterVolume * GetSoundCategoryVolume(play.soundCategory);
        play.source.loop = looping;
        if (!mute)
        {
            play.source.Play();
        }
        return play.source;
    }

    public AudioSource Play(string name, float pitch, float volume, bool looping = false)
    {
        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }
        int index = UnityEngine.Random.Range(0, play.clips.Length);
        play.source.clip = play.clips[index];
        play.source.pitch = pitch;
        play.source.volume = volume * masterVolume * GetSoundCategoryVolume(play.soundCategory);
        play.source.loop = looping;
        if (!mute)
        {
            play.source.Play();
        }
        return play.source;
    }

    public AudioSource PlayAtPosition(string name, Vector3 position)
    {
        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }
        int index = UnityEngine.Random.Range(0, play.clips.Length);
        play.source.clip = play.clips[index];
        AudioSource audio = PlaySoundSampleAtPosition(play, position);
        return audio;
    }

    public AudioSource PlayParented(string name, Transform transform)
    {
        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }
        int index = UnityEngine.Random.Range(0, play.clips.Length);
        play.source.clip = play.clips[index];
        AudioSource audio = PlaySoundSampleParented(play, transform);
        return audio;
    }

    public AudioSource PlayAtPosition(string name, Vector3 position, float volume = 0, float pitch = 0, bool looping = false)
    {
        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }

        AudioSource audio = PlaySoundSampleAtPosition(play, position, volume, pitch, looping);
        return audio;
    }

    public AudioSource PlayParented(string name, Transform transform, float volume = 0, float pitch = 0, bool looping = false)
    {
        InitializeGlobalSoundsIfNull();
        SoundSample play = GetSound(name);

        if (play == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return null;
        }

        AudioSource audio = PlaySoundSampleParented(play, transform, volume, pitch, looping);
        return audio;
    }

    //Only works for sounds played globabally. Cannot stop sounds that were played via One shot audio. To stop a One shot audio, keep a reference to the AudioSource on the script that triggered the sound.
    public void Stop(string name)
    {
        SoundSample s = Array.Find(sounds.soundSampleLibrary, sound => sound.soundName == name);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }
        s.source.Stop();
    }

    private AudioSource PlaySoundSampleAtPosition(SoundSample ss, Vector3 position, float volume = 0, float pitch = 0, bool looping = false)
    {
        InitializeGlobalSoundsIfNull();
        GameObject gameObject = new GameObject($"Audio: {ss.name}");
        gameObject.transform.position = position;
        gameObject.transform.parent = audioParent.transform;
        AudioSource audioSource = (AudioSource)gameObject.AddComponent(typeof(AudioSource));
        InitializeAudioSource(ss, ref audioSource);
        int index = UnityEngine.Random.Range(0, ss.clips.Length);
        audioSource.spatialBlend = 1f;
        audioSource.clip = ss.clips[index];
        if (volume <= 0)
        {
            audioSource.volume = UnityEngine.Random.Range(ss.volumeMinMax.x, ss.volumeMinMax.y) * masterVolume * GetSoundCategoryVolume(ss.soundCategory);
        }
        else
        {
            audioSource.volume = volume;
            //Debug.Log(ss.name + " " + volume);
        }

        if (pitch <= 0 || pitch >= 3.01f)
        {
            audioSource.pitch = UnityEngine.Random.Range(ss.pitchMinMax.x, ss.pitchMinMax.y);
        }
        else
        {
            audioSource.pitch = pitch;
        }
        audioSource.loop = looping;
        if (looping)
        {
            audioSource.Play();
        }
        else if (volume <= 1 && !mute)
        {
            audioSource.Play();
            UnityEngine.Object.Destroy(gameObject, audioSource.clip.length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));
        }
        else if (volume > 1 && !mute)
        {
            audioSource.PlayOneShot(audioSource.clip, volume);
            UnityEngine.Object.Destroy(gameObject, audioSource.clip.length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));
        }
        return audioSource;
    }

    private AudioSource PlaySoundSampleParented(SoundSample ss, Transform transform, float volume = 0, float pitch = 0, bool looping = false)
    {
        AudioSource audioSource = PlaySoundSampleAtPosition(ss, transform.position, volume, pitch, looping);
        audioSource.transform.parent = transform;
        return audioSource;
    }
}


