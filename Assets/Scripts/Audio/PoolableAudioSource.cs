using System;
using System.Collections;
using Pool;
using UnityEngine;

namespace Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class PoolableAudioSource : BaseAudioSource, IPoolable
    {
        private float finishTime;
        public event Action Finished;
        public event Action Destroyed;

        private Coroutine finishCoroutine;

        public override void PlayOneShot(PlaySettings playSettings, AudioSourceSettings settings, Action doOnPlayFinished = null)
        {
            base.PlayOneShot(playSettings, settings, doOnPlayFinished);
            finishTime = Time.time + playSettings.clip.length / settings.pitch;
            WaitAndDespawn();
        }

        private void WaitAndDespawn()
        {
            if(finishCoroutine != null)
                StopCoroutine(finishCoroutine);
            finishCoroutine = StartCoroutine(WaitEndPlayAndFinish());
        }

        public void OnSpawn()
        {

        }

        public virtual void OnDespawn()
        {
            if (Finished != null) {
                foreach (var action in Finished.GetInvocationList()) {
                    Finished -= (Action) action;
                }
            }

            if (Destroyed != null) {
                foreach (var action in Destroyed.GetInvocationList()) {
                    Destroyed -= (Action) action;
                }
            }
        }

        public void OnFinish()
        {
            Finished?.Invoke();
        }
        
        private IEnumerator WaitEndPlayAndFinish()
        {
            while (Time.time < finishTime) {
                yield return null;
            }
            OnFinish();
        }
        
        public void OnDestroy()
        {
            Destroyed?.Invoke();
        }
    }
}

