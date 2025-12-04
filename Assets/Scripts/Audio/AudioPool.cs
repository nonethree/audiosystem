using System;
using Pool;
using UnityEngine;

namespace Audio
{
    public class AudioPool : Pool<PoolableAudioSource>
    {
        public AudioPool(int startCount, PoolableAudioSource defaultAudioSource, Transform parent = null)
        {
            if (defaultAudioSource is null) {
                var go = new GameObject {name = "AudioSource"};
                defaultPoolable = go.AddComponent<PoolableAudioSource>();
                go.transform.SetParent(parent);
            }
            else {
                defaultPoolable = defaultAudioSource;
            }

            parentTransform = parent;
            Initialize(startCount);
        }
    }
}