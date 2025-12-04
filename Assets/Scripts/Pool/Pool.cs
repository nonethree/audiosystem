using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Pool
{
    public abstract class Pool<TPoolable> where TPoolable : MonoBehaviour, IPoolable
    {
        private readonly List<TPoolable> activeItems = new List<TPoolable>();
        private readonly List<TPoolable> inactiveItems = new List<TPoolable>();
        protected TPoolable defaultPoolable;

        protected Transform parentTransform;

        protected void Initialize(int startCount)
        {
            for (var i = 0; i < startCount; i++) {
                Expand();
            }
        }

        public virtual void Despawn(TPoolable poolable)
        {
            poolable.transform.localScale = Vector3.one;
            poolable.OnDespawn();
            poolable.gameObject.SetActive(false);
            activeItems.Remove(poolable);
            inactiveItems.Add(poolable);
            poolable.transform.SetParent(parentTransform, false);
        }

        public virtual TPoolable Spawn()
        {
            TPoolable item;
            if (inactiveItems.Count > 0) {
                item = inactiveItems.First();
                inactiveItems.Remove(item);
            }
            else {
                item = CreateItem(defaultPoolable);
            }
            activeItems.Add(item);

            item.transform.SetParent(null);
            item.gameObject.SetActive(true);

            item.OnSpawn();
            item.Finished += () => Despawn(item);
            item.Destroyed += () => RemoveItem(item);
            return item;
        }

        public TPoolable CreateFromPrefab(TPoolable prefab)
        {
            var item = CreateItem(prefab);
            item.Finished += () => Object.Destroy(item.gameObject);
            return item;
        }

        public void Expand()
        {
            inactiveItems.Add(CreateItem(defaultPoolable));
        }
        private TPoolable CreateItem(TPoolable prefab)
        {
            var item = Object.Instantiate(prefab, parentTransform, false);
            item.gameObject.SetActive(false);
            return item;
        }

        private void RemoveItem(TPoolable poolable)
        {
            inactiveItems.Remove(poolable);
            activeItems.Remove(poolable);
        }
    }
}