using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// AUDIO ARCHITECTURE — STUB ONLY (per the brief: NO audio in the first build).
    ///
    /// There are deliberately NO audio files in this project: no music, no
    /// engine/tire/collision/button sounds, no voice-over. Every visual
    /// effect works without sound.
    ///
    /// This class keeps the audio architecture ready: when the user adds
    /// their own clips later, they only need to assign AudioClips to the
    /// fields below and fill in the TODO bodies. All call sites already
    /// exist (RaceManager, UIManager, CarController) and call these methods.
    /// Until then every method is a safe no-op.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Volumes (used once clips are added)")]
        [Range(0f, 1f)] public float musicVolume = 0.7f;
        [Range(0f, 1f)] public float sfxVolume = 0.9f;
        [Range(0f, 1f)] public float engineVolume = 0.8f;

        // TODO (later, when the user adds audio): assign clips in the Inspector.
        // public AudioClip backgroundMusicClip;
        // public AudioClip engineLoopClip;
        // public AudioClip clickClip;
        // public AudioClip coinClip;
        // public AudioClip crashClip;
        // public AudioClip nitroClip;
        // public AudioClip winClip;
        // public AudioClip loseClip;

        private List<AudioSource> sfxPool = new List<AudioSource>();
        private AudioSource musicSource;
        private AudioSource engineSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Pool of silent AudioSources, ready for clips later.
            // TODO: create AudioSources here once clips exist.
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            engineSource = gameObject.AddComponent<AudioSource>();
            engineSource.loop = true;
            engineSource.playOnAwake = false;
            for (int i = 0; i < 4; i++)
            {
                AudioSource sfx = gameObject.AddComponent<AudioSource>();
                sfx.playOnAwake = false;
                sfxPool.Add(sfx);
            }
        }

        // All methods below are intentional no-ops until clips are added.

        public void PlayClick() { /* TODO: play clickClip when added. */ }
        public void PlayCoin() { /* TODO: play coinClip when added. */ }
        public void PlayCrash() { /* TODO: play crashClip when added. */ }
        public void PlayNitro() { /* TODO: play nitroClip when added. */ }
        public void PlayWin() { /* TODO: play winClip when added. */ }
        public void PlayLose() { /* TODO: play loseClip when added. */ }
        public void PlayNearMiss() { /* TODO: play a whoosh clip when added. */ }

        public void StartMusic() { /* TODO: play backgroundMusicClip (loop) when added. */ }
        public void StopMusic() { /* TODO: stop musicSource when clips exist. */ }

        /// <summary>Engine loop pitch follows speed. No-op without a clip.</summary>
        public void SetEngineSpeed(float speedKmh, bool nitroActive)
        {
            // TODO: when engineLoopClip is assigned, set engineSource.pitch
            // from speedKmh and play/stop the loop here.
        }

        public void StopEngine() { /* TODO: stop engineSource when clips exist. */ }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null) musicSource.volume = musicVolume;
        }

        public void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            for (int i = 0; i < sfxPool.Count; i++)
            {
                sfxPool[i].volume = sfxVolume;
            }
        }
    }
}
