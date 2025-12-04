using System;
using System.Collections.Generic;
using Pool;
using UnityEngine;

namespace Audio
{
    public class AudioPlayer : MonoBehaviour
    {
        [SerializeField] private PoolableAudioSource defaultAudioSourcePrefab;
        [SerializeField] private int poolStartCount = 10;

        private Dictionary<AudioEvent, IAudioSource> audioSources = new Dictionary<AudioEvent, IAudioSource>();

        private AudioPool pool => poolCached ??= CreatePool();
        private AudioPool poolCached;

        private AudioPool CreatePool()
        {
            return new AudioPool(poolStartCount, defaultAudioSourcePrefab, transform);
        }

        /// <summary>
        /// Plays audio event
        /// </summary>
        /// <param name="audioEvent"></param>
        public IAudioSource Play(AudioEvent audioEvent, Action doOnFinish = null, float volumeScale = 1)
        {
            var source = GetSource(audioEvent);
            source.Transform.SetParent(transform,false);
            Play(audioEvent, source, doOnFinish, volumeScale);
            return source;
        }
        
        /// <summary>
        /// Plays audio event at position
        /// </summary>
        /// <param name="audioEvent"></param>
        public IAudioSource PlayAtPosition(AudioEvent audioEvent, Vector3 position, Action doOnFinish = null, float volumeScale = 1)
        {
            var source = GetSource(audioEvent);
            source.Transform.position = position;
            Play(audioEvent, source, doOnFinish, volumeScale);
            return source;
        }
        
        /// <summary>
        /// Use only for long played events
        /// </summary>
        /// <param name="audioEvent"></param>
        public void Stop(AudioEvent audioEvent)
        {
            if (!(audioEvent is null) && audioSources.TryGetValue(audioEvent, out var audioSource)) {
                audioEvent.Stop(audioSource);
            }
        }

        /// <summary>
        /// Pauses long played audio event
        /// </summary>
        /// <param name="audioEvent"></param>
        public void Pause(AudioEvent audioEvent)
        {
            if (audioSources.TryGetValue(audioEvent, out var source)) {
                source.Pause();
            }
        }

        /// <summary>
        /// Unpauses long played audio event
        /// </summary>
        /// <param name="audioEvent"></param>
        public void UnPause(AudioEvent audioEvent)
        {
            if (audioSources.TryGetValue(audioEvent, out var source)) {
                source.UnPause();
            }
        }
        
        private IAudioSource SpawnAudioSource(AudioEvent audioEvent)
        {
            var source = audioEvent.UseAudioSourcePrefab
                ? pool.CreateFromPrefab(audioEvent.AudioSourcePrefab)
                : pool.Spawn();
            
            source.gameObject.SetActive(true);
            var sourceTransform = source.Transform;
            sourceTransform.localPosition = Vector3.zero;
            return source;
        }
        
        private void Play(AudioEvent audioEvent, IAudioSource source, Action doOnFinish = null, float volumeScale = 1)
        {
            if (audioEvent is null || !audioEvent.CanPlay()) {
                doOnFinish?.Invoke();
                return;
            }

            audioEvent.Play(source, doOnFinish, volumeScale);
        }

        private IAudioSource GetSource(AudioEvent audioEvent)
        {
            if (!audioEvent.CreateNewAudioSource && audioSources.TryGetValue(audioEvent, out var audioSource)) {
                if(!(audioSource is null)) {
                    return audioSource;
                }
            }
            audioSource = SpawnAudioSource(audioEvent);
            
            if (!audioEvent.CreateNewAudioSource) {
                audioSources.Add(audioEvent, audioSource);
            }

            if (audioSource is IPoolable poolable) {
                if (!audioEvent.CreateNewAudioSource) {
                    poolable.Finished += () => audioSources.Remove(audioEvent);
                }
            }

            return audioSource;
        }
    }
}