using System;
using Extensions;
using UnityEngine;

namespace Audio
{
    [RequireComponent(typeof(AudioPlayer))]
    public class ImpactAudio : MonoBehaviour
    {
        [SerializeField] private AudioEvent impactAudio;
        [SerializeField] private LayerMask collisionMask;
        [SerializeField] [Tooltip("Min and Max velocity range (x = min, y = max)")]
        private Vector2 velocity;
        private AudioPlayer player;

        private void Awake()
        {
            player = GetComponent<AudioPlayer>();
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collisionMask.Contains(collision.gameObject.layer) && collision.relativeVelocity.magnitude > velocity.x)
                player.Play(impactAudio, null, Mathf.Lerp(0, 1, (collision.relativeVelocity.magnitude - velocity.x)/(velocity.y - velocity.x)));   
        }
    }
}
