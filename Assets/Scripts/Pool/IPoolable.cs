using System;
using UnityEngine;

namespace Pool
{
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();

        event Action Finished;
        event Action Destroyed;
    }
    
    /// <summary>
    /// Base class for poolable objects. All poolable objects SHOULD inherits from it.
    /// </summary>
    public abstract class AbstractPoolable : MonoBehaviour, IPoolable
    {
        public virtual void OnSpawn()
        {
        }

        public event Action Finished;
        public event Action Destroyed;

        public virtual void OnDespawn()
        {
            if (Finished != null)
            {
                foreach (var action in Finished.GetInvocationList())
                {
                    Finished -= (Action)action;
                }
            }

            if (Destroyed != null)
            {
                foreach (var action in Destroyed.GetInvocationList())
                {
                    Destroyed -= (Action)action;
                }
            }
        }

        public void OnFinish()
        {
            Finished?.Invoke();
        }

        public void OnDestroy()
        {
            Destroyed?.Invoke();
        }

    }
}