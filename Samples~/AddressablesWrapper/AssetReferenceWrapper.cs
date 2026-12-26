using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ProjectTools
{
    [Serializable]
    public class AssetReferenceWrapper<T> where T : class
    {
        [SerializeField] private AssetReference value;

        public T Value => value as T;

        public AssetReferenceWrapper(AssetReference value)
        {
            this.value = value;
        }
    }
}
