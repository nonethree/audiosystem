using System;
using System.Collections;
using UnityEngine;

namespace Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class BaseAudioSource : MonoBehaviour, IAudioSource
    {
        [SerializeField] protected AudioSource source;

        private Coroutine fadeCoroutine;
        private Action playFinishedAction;
        private Coroutine waitAndDoCoroutine;
        private Coroutine loopPriceCoroutine;

        private bool loopPiece = false;

        private void Awake()
        {
            if (source == null) {
                source = GetComponent<AudioSource>();
            }
        }

        public void OnValidate()
        {
            if (source == null) {
                source = GetComponent<AudioSource>();
            }
        }

        public Transform Transform => transform;

        public virtual void Play(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null)
        {
            if (source.isPlaying) {
                StopImmediately();
            }

            if (source.clip != playSettings.clip) {
                source.clip = playSettings.clip;
            }

            if (fadeCoroutine != null) {
                StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }

            settings.Load(source);

            if (playSettings.fadeIn > 0) {
                source.volume = 0;
                fadeCoroutine = StartCoroutine(FadeVolume(0, settings.volume, playSettings.fadeIn));
            }

            var startPosition = playSettings.clip.length * playSettings.startPosition;
            source.time = startPosition;
            source.Play();

            playFinishedAction = doOnPlayFinished;

            if (source.loop) {
                return;
            }

            if (playSettings.loopPiece && startPosition < playSettings.endPiece)
            {
                loopPiece = playSettings.loopPiece;
                loopPriceCoroutine = StartCoroutine(StartLoopPiece(playSettings, doOnPlayFinished));
            }
            else
            {
                startPosition = playSettings.clip.length * (1 - playSettings.startPosition);
                var doTime = GetDoTime(startPosition);
                waitAndDoCoroutine = StartCoroutine(DoOnTime(doTime, doOnPlayFinished));
            }
        }

        public virtual void PlayOneShot(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null)
        {
            settings.Load(source);
            var doTime = GetDoTime(playSettings.clip.length);
            if(doOnPlayFinished != null)
                StartCoroutine(DoOnTime(doTime, doOnPlayFinished));
            source.PlayOneShot(playSettings.clip, playSettings.volumeScale);
        }

        public virtual void Stop(float fadeOut = 0)
        {
            if (fadeOut > 0) {
                var currentVolume = source.volume;
                fadeCoroutine = StartCoroutine(FadeVolume(currentVolume, 0, fadeOut, StopImmediately));
            }
            else if (loopPriceCoroutine != null)
            {
                var startPosition = source.clip.length - source.time;
                var doTime = GetDoTime(startPosition);
                StopCoroutine(loopPriceCoroutine);

                waitAndDoCoroutine = StartCoroutine(DoOnTime(doTime, StopImmediately));
            }
            else
            {
                StopImmediately();
            }
        }

        public void UnPause()
        {
            source.UnPause();
        }

        public void Pause()
        {
            source.Pause();
        }

        private void StopImmediately()
        {
            if (source.isPlaying) {
                if (waitAndDoCoroutine != null) {
                    StopCoroutine(waitAndDoCoroutine);
                }
                if (loopPriceCoroutine != null)
                {
                    StopCoroutine(loopPriceCoroutine);
                }
                playFinishedAction?.Invoke();
                source.Stop();
            }
        }

        private IEnumerator FadeVolume(float fromVolume, float toVolume, float duration, Action onComplete = null)
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(fromVolume, toVolume, elapsed / duration);
                yield return null;
            }
            source.volume = toVolume;
            onComplete?.Invoke();
        }

        protected IEnumerator DoOnTime(float doTime, Action action)
        {
            while (Time.time < doTime) {
                yield return null;
            }
            action?.Invoke();
        }

        private IEnumerator StartLoopPiece(PlaySettings playSettings, Action action)
        {
            var startPos = playSettings.clip.length * playSettings.startPosition;
            var startPiece = playSettings.startPiece;
            if (startPos >= playSettings.startPiece && startPos <= playSettings.endPiece)
            {
                startPiece = startPos;
            } else if (startPos < playSettings.startPiece)
            {
                var startPosition = playSettings.startPiece - startPos;
                var doTime = GetDoTime(startPosition);
                while (Time.time < doTime) {
                    yield return null;
                }
            }
            
            yield return LoopPiece(startPiece, playSettings.endPiece);
            action?.Invoke();
        }

        protected IEnumerator LoopPiece(float startTime, float endTime)
        {
            while (loopPiece)
            { 
                yield return null;
                if (source.time >= endTime)
                {
                    source.time = startTime;    
                }
            }
        }
        
        private float GetDoTime(float startPosition)
        {
            return Time.time + startPosition / source.pitch;
        }
    }
}