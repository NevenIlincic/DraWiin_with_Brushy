using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : PersistentSingleton<AudioManager>
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource effectsAudioSource;
    [SerializeField] private AudioSource bubblePopAudioSource;
    [SerializeField] private AudioSource levelCompletedAudioSource;
    [SerializeField] private AudioSource buildLinesAudioSource;
    [SerializeField] private AudioSource paperCrumpleAudioSource;
    [SerializeField] private AudioSource tutorialStepAudioSource;
    [SerializeField] private AudioSource pipeCompletedAudioSource;

    [Header("Sounds")]
    [SerializeField] private AudioClip buttonHoverSound;
    [SerializeField] private AudioClip drawingSound;
    [SerializeField] private AudioClip bubblePopSound;
    [SerializeField] private AudioClip levelCompletedSound;
    [SerializeField] private AudioClip buildLinesSound;
    [SerializeField] private AudioClip paperCrumpleSound;
    [SerializeField] private AudioClip tutorialStepSound;
    [SerializeField] private AudioClip pipeCompletedSound;

    //[SerializeField] private AudioClip flashlightSound;
    //[SerializeField] private AudioClip correctPlaceSpotSound;
    //[SerializeField] private AudioClip wrongCodeButton;
    //[SerializeField] private AudioClip hudInteractSound;
    //Effects

    public bool isEffectsAudioSourcePlaying()
    {
        return effectsAudioSource.isPlaying;
    }
    public void PlaySound(AudioClip audioClip)
    {
        effectsAudioSource.PlayOneShot(audioClip);
    }

    public void PlaySound(AudioClip audioClip, float volume)
    {
        effectsAudioSource.PlayOneShot(audioClip, volume);
    }

 
    public void PlayButtonHoverSound()
    {
        if (effectsAudioSource.isPlaying) { return; }
        effectsAudioSource.pitch = Random.Range(0.9f, 1.1f);
        PlaySound(buttonHoverSound);
    }

    public void PlayBubblePopSound()
    {
        if (bubblePopAudioSource.isPlaying) { return; }

        bubblePopAudioSource.pitch = Random.Range(0.9f, 1.1f);
        bubblePopAudioSource.PlayOneShot(bubblePopSound);
    }

    public void PlayTutorialStepSound()
    {
        tutorialStepAudioSource.PlayOneShot(tutorialStepSound);
    }

    public void PlayDrawingSound()
    {
        if (!effectsAudioSource.isPlaying)
        {
            effectsAudioSource.pitch = Random.Range(0.9f, 1.1f);
            PlaySound(drawingSound);
        }
    }
    public void StopDrawingSound()
    {
        if (effectsAudioSource.isPlaying)
        {
            effectsAudioSource.Stop();
        }
    }

    public void PlayLevelCompletedSound()
    {
        levelCompletedAudioSource.PlayOneShot(levelCompletedSound);
    }
    public void PlayBuildLinesSound()
    {
        buildLinesAudioSource.PlayOneShot(buildLinesSound);
    }
    public void PlayClearCanvasSound()
    {
        paperCrumpleAudioSource.PlayOneShot(paperCrumpleSound);
    }

    public void PlayPipeCompletedSound()
    {
        pipeCompletedAudioSource.PlayOneShot(pipeCompletedSound);
    }
    //public void PlayHudInteractSound()
    //{
    //    PlaySound(hudInteractSound);
    //}

    public void PlayRandomSound(AudioClip[] audioClips)
    {
        int randomAudioClipIndex = Random.Range(0, audioClips.Length);
        AudioClip audioClip = audioClips[randomAudioClipIndex];
        effectsAudioSource.PlayOneShot(audioClip);
    }

    public void PlayRandomSound(AudioClip[] audioClips, float volume)
    {
        int randomAudioClipIndex = Random.Range(0, audioClips.Length);
        AudioClip audioClip = audioClips[randomAudioClipIndex];
        effectsAudioSource.PlayOneShot(audioClip, volume);
    }

    public void PlayMusic(AudioClip audioClip, float volume)
    {
        if (musicAudioSource.clip == audioClip)
            return;

        musicAudioSource.Stop();
        musicAudioSource.clip = audioClip;
        musicAudioSource.volume = volume;
        musicAudioSource.Play();
    }

    public void PlayBackgroundMusic()
    {
        if (!musicAudioSource.isPlaying)
        {
            musicAudioSource.Play();
        }
    }

    //public void PauseMusic()
    //{
    //    musicAudioSource.Pause();
    //}

    //public void StopMusic()
    //{
    //    musicAudioSource.Stop();
    //}

    //public void ToggleMusic()
    //{
    //    musicAudioSource.mute = !musicAudioSource.mute;
    //}

    public void ToggleEffects()
    {
        effectsAudioSource.mute = !effectsAudioSource.mute;
    }

    public void ChangeMasterVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    //public void ChangeMusicVolume(float volume)
    //{
    //    musicAudioSource.volume = volume;
    //}

    public void ChangeEffectsVolume(float volume)
    {
        effectsAudioSource.volume = volume;
    }

}