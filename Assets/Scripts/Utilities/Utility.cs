using System;
using System.Collections;
using UnityEngine;

namespace Utilities
{
    public static class Utility
    {
        public static IEnumerator Wait(float second, Action action = null)
        {
            float condition = 0;
            while (condition < second)
            {
                condition += Time.deltaTime;
                yield return null;
            }
            action?.Invoke();
        }
    }
}
