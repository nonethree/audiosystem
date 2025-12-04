using System;
using UnityEngine;
using Utilities;
using Random = UnityEngine.Random;

namespace Audio
{
    [RequireComponent(typeof(AudioPlayer))]
    public class PeriodicAudioEventPlayer : SimpleAudioEventPlayer
    {
        [SerializeField] [Tooltip("Repeat Period in seconds (x = min, y = max, range: 0-600)")]
        private Vector2 period;
        
        public override void Play()
        {
            StartCoroutine(Utility.Wait(
                Math.Abs(period.x - period.y) > Mathf.Epsilon ? Random.Range(period.x, period.y) : period.x, PlayEvent));
        }

        private void PlayEvent()
        {
            Player.Play(AudioEvents.RandomElement());
            Play();
        }
    }
}