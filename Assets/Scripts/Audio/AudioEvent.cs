using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Utilities;
using Random = UnityEngine.Random;

namespace Audio
{
    [CreateAssetMenu(menuName = "Audio/Create AudioEvent", fileName = "AudioEvent", order = 0)]
    public class AudioEvent : ScriptableObject
    {
        #region SerializedFields

        [SerializeField] [Min(0)] private float cooldown;

        [SerializeField]
        [Tooltip(
            "This event will be played oneShot, and can't be stopped immediately. Otherwise it can be played and stopped, used for long playing sounds, like music, ambient etc. and can be started and stopped. ")]
        private bool oneShot;

        private PlaySettings playSettings = new PlaySettings(null);
        
        [Header("Audio Source")] [SerializeField]
        private AudioSourceSettings sourceSettings =
            new AudioSourceSettings(null);

        [SerializeField] [Tooltip("Clips played with pitch in range")]
        private bool modulatePitch;

        [SerializeField]
        private float minPitch = 1;

        [SerializeField]
        private float maxPitch = 1;

        [SerializeField] [Tooltip("Volume scaled by random value in range")]
        private bool modulateVolume;

        [SerializeField]
        private float minVolumeScale = 1;

        [SerializeField]
        private float maxVolumeScale = 1;

        [FormerlySerializedAs("loopPiece")]
        [SerializeField]
        private bool isLoopPiece;

        [SerializeField]
        private float startPiece = 1;

        [SerializeField]
        private float endPiece = 2;

        [SerializeField] [Tooltip("Randomize clip start playing position")]
        private bool randomizeStart;

        [SerializeField]
        private float fadeIn;

        [SerializeField]
        private float fadeOut;

        [SerializeField] private bool useAudioSourcePrefab;

        [SerializeField]
        private PoolableAudioSource audioSourcePrefab;
        
        [SerializeField] private List<WeightedAudioClip> playlist;

        #endregion
        
        private float lastPlayTime;

        public bool UseAudioSourcePrefab => useAudioSourcePrefab;
        public PoolableAudioSource AudioSourcePrefab => audioSourcePrefab;
        public bool CreateNewAudioSource => oneShot && modulatePitch;

        private void OnEnable()
        {
            lastPlayTime = 0;
        }

        public void Play(IAudioSource source, Action doOnPlayFinished = null, float volumeScale = 1)
        {
            var settings = sourceSettings;
            var clip = GetClip();
            SetPlaySettings(clip, volumeScale);
            if (modulatePitch) {
                settings = new AudioSourceSettings(sourceSettings)
                {
                    pitch = Random.Range(minPitch, maxPitch)
                };
            }
            if (oneShot) {
                source.PlayOneShot(playSettings, settings, doOnPlayFinished);
            }
            else {
                settings.volume *= volumeScale;
                source.Play(playSettings, settings, doOnPlayFinished);
            }

            lastPlayTime = Time.time;
        }

        public void Stop(IAudioSource source)
        {
            if (oneShot) {
                return;
            }

            source.Stop(fadeOut);
        }

        public bool CanPlay()
        {
            return cooldown <= 0 || lastPlayTime == 0 || Time.time - lastPlayTime >= cooldown;
        }

        private AudioClip GetClip()
        {
            Debug.Assert(playlist.Count > 0);
            return playlist.Count == 1 ? playlist[0].Clip : playlist.RandomElementByWeight(i => i.Weight).Clip;
        }

        private void SetPlaySettings(AudioClip clip, float volumeScale = 1)
        {
            playSettings = new PlaySettings(clip, fadeIn, randomizeStart ? Random.value : 0f,
                modulateVolume ? Random.Range(minVolumeScale, maxVolumeScale) : volumeScale,
                isLoopPiece,
                startPiece,
                endPiece);
        }

        [Serializable] public class WeightedAudioClip
        {
            [SerializeField] private AudioClip clip;
            [SerializeField] private int weight = 1;

            public AudioClip Clip => clip;
            public int Weight => weight;
        }
    }
}