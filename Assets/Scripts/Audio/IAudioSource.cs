using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

namespace Audio
{
    public interface IAudioSource
    {
        public Transform Transform { get; }
        void Play(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null);
        void PlayOneShot(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null);
        void Stop(float fadeOut = 0);
        void Pause();
        void UnPause();
    }

    [Serializable] public struct AudioSourceSettings
    {
        public AudioMixerGroup output;
        public bool mute;
        public bool bypassEffects;
        public bool bypassListenerEffects;
        public bool bypassReverbZones;
        public bool loop;
        [Range(0, 256)] public int priority;
        [Range(0, 1)] public float volume;
        [Range(-3, 3)] public float pitch;
        [Range(-1, 1)] public float panStereo;
        [Range(0, 5)] public float doppler;
        [Range(0, 360)] public float spread;

        [Range(0, 1)] [Tooltip("0 - 2D , 1 - 3D")]
        public float spatialBlend;

        [Range(0, 1.1f)] public float reverbZoneMix;
        public float minDistance;
        public float maxDistance;

        public AudioSourceSettings(AudioMixerGroup output,
            bool mute = false,
            bool bypassEffects = false,
            bool bypassListenerEffects = false,
            bool bypassReverbZones = false,
            bool loop = false,
            int priority = 128,
            float volume = 1,
            float pitch = 1,
            float panStereo = 0,
            float spatialBlend = 1,
            float reverbZoneMix = 1,
            float maxDistance = 500,
            float minDistance = 1,
            float doppler = 1,
            float spread = 0)
        {
            this.output = null;
            this.mute = mute;
            this.bypassEffects = bypassEffects;
            this.bypassListenerEffects = bypassListenerEffects;
            this.bypassReverbZones = bypassReverbZones;
            this.loop = loop;
            this.priority = priority;
            this.volume = volume;
            this.pitch = pitch;
            this.panStereo = panStereo;
            this.spatialBlend = spatialBlend;
            this.reverbZoneMix = reverbZoneMix;
            this.maxDistance = maxDistance;
            this.minDistance = minDistance;
            this.doppler = doppler;
            this.spread = spread;
        }

        public AudioSourceSettings(AudioSourceSettings settings)
        {
            output = settings.output;
            mute = settings.mute;
            bypassEffects = settings.bypassEffects;
            bypassListenerEffects = settings.bypassListenerEffects;
            bypassReverbZones = settings.bypassReverbZones;
            loop = settings.loop;
            priority = settings.priority;
            volume = settings.volume;
            pitch = settings.pitch;
            panStereo = settings.panStereo;
            spatialBlend = settings.spatialBlend;
            reverbZoneMix = settings.reverbZoneMix;
            maxDistance = settings.maxDistance;
            minDistance = settings.minDistance;
            doppler = settings.doppler;
            spread = settings.spread;
        }

        public void Save(AudioSource source)
        {
            output = source.outputAudioMixerGroup;
            mute = source.mute;
            bypassEffects = source.bypassEffects;
            bypassListenerEffects = source.bypassListenerEffects;
            bypassReverbZones = source.bypassReverbZones;
            loop = source.loop;
            priority = source.priority;
            volume = source.volume;
            pitch = source.pitch;
            panStereo = source.panStereo;
            spatialBlend = source.spatialBlend;
            reverbZoneMix = source.reverbZoneMix;
            maxDistance = source.maxDistance;
            minDistance = source.minDistance;
            doppler = source.dopplerLevel;
            spread = source.spread;
        }

        public void Load(AudioSource source)
        {
            source.outputAudioMixerGroup = output;
            source.mute = mute;
            source.bypassEffects = bypassEffects;
            source.bypassListenerEffects = bypassListenerEffects;
            source.bypassReverbZones = bypassReverbZones;
            source.loop = loop;
            source.priority = priority;
            source.volume = volume;
            source.pitch = pitch;
            source.panStereo = panStereo;
            source.spatialBlend = spatialBlend;
            source.reverbZoneMix = reverbZoneMix;
            source.maxDistance = maxDistance;
            source.minDistance = minDistance;
            source.dopplerLevel = doppler;
            source.spread = spread;
        }
    }
    
    [Serializable] public struct PlaySettings
    {
        public AudioClip clip;
        public float fadeIn;
        public float startPosition;
        public float volumeScale;
        [FormerlySerializedAs("isLoopPiece")]
        public bool loopPiece;
        public float startPiece;
        public float endPiece;

        public PlaySettings(AudioClip clip,
            float fadeIn = 0,
            float startPosition = 0,
            float volumeScale = 1,
            bool loopPiece = false,
            float startPiece = 0,
            float endPiece = 0)
        {
            this.clip = clip;
            this.fadeIn = fadeIn;
            this.startPosition = startPosition;
            this.volumeScale = volumeScale;

            this.loopPiece = loopPiece;
            this.startPiece = startPiece;
            this.endPiece = endPiece;
        }
    }
}