using System.Collections.Generic;
using UnityEngine;

namespace Audio
{
    [RequireComponent(typeof(AudioPlayer))]
    public class SimpleAudioEventPlayer : MonoBehaviour
    {
        [SerializeField] private bool playOnAwake;
        [SerializeField] private List<AudioEvent> audioEvents;
        [SerializeField] private Transform playAtPosition;
        protected List<AudioEvent> AudioEvents => audioEvents; 
        protected AudioPlayer Player;

        private void Awake()
        {
            Player = GetComponent<AudioPlayer>();
            if (playOnAwake) {
                Play();
            }
        }

        public virtual void Play()
        {
            foreach (var audioEvent in audioEvents) {
                if (playAtPosition) {
                    Player.PlayAtPosition(audioEvent, playAtPosition.position);
                }
                else {
                    Player.Play(audioEvent);
                }
            }
        }
    }
}