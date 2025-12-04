using System;
using UnityEngine;

namespace Audio
{
    public class VolumeAudioSource: BaseAudioSource
    {
        [SerializeField]
        private float startVolume;
        public float Volume
        {
            get => volume;
            set => volume = volumeSetting * value;
        }

        private float volumeSetting = 0;

        private float volume = 0;

        private void Update()
        {
            source.volume = volume;
        }

        public override void Play(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null)
        {
            volumeSetting = settings.volume;
            settings.volume = startVolume;
            base.Play(playSettings, settings, doOnPlayFinished);
        } 
    }
}