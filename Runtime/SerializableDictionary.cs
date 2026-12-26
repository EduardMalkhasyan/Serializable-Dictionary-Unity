using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Tools.DictionaryHelp
{
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<SerializedDictionaryKVPProps<TKey, TValue>> dictionaryList = new();

        [NonSerialized] private HashSet<TKey> writtenKeys;
#if UNITY_EDITOR
        [NonSerialized] private bool hasDuplicates;
#endif

        public new TValue this[TKey key]
        {
            get
            {
#if UNITY_EDITOR
                if (TryGetValue(key, out TValue result) == false)
                {
                    Debug.LogError($"Key '{key}' not found in dictionary.");
                    return default;
                }

                if (hasDuplicates)
                {
                    ReportDuplicates(key);
                }

                return result;
#else
                return base[key];
#endif
            }
            set => base[key] = value;
        }

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            dictionaryList ??= new List<SerializedDictionaryKVPProps<TKey, TValue>>();
            writtenKeys ??= new HashSet<TKey>(Comparer);
            writtenKeys.Clear();
#if UNITY_EDITOR
            hasDuplicates = false;
#endif
            int count = 0;
            for (int i = 0; i < dictionaryList.Count; i++)
            {
                var row = dictionaryList[i];
                if (row == null)
                {
                    continue;
                }

                row.isKeyDuplicated = false;
                if ((row.Key is null) == false)
                {
                    if (TryGetValue(row.Key, out TValue current) == false)
                    {
                        continue;
                    }

                    if (writtenKeys.Add(row.Key))
                    {
                        row.Value = current;
                    }
                    else
                    {
                        row.isKeyDuplicated = true;
#if UNITY_EDITOR
                        hasDuplicates = true;
#endif
                    }
                }

                row.index = count;
                if (count < i)
                {
                    dictionaryList[count] = row;
                }
                count++;
            }

            dictionaryList.RemoveRange(count, dictionaryList.Count - count);
            foreach (var pair in this)
            {
                if (writtenKeys.Contains(pair.Key) == false)
                {
                    dictionaryList.Add(new SerializedDictionaryKVPProps<TKey, TValue>(pair.Key, pair.Value) { index = count++ });
                }
            }
            writtenKeys.Clear();
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            Clear();
            dictionaryList ??= new List<SerializedDictionaryKVPProps<TKey, TValue>>();
#if UNITY_EDITOR
            hasDuplicates = false;
#endif
            for (int i = 0; i < dictionaryList.Count; i++)
            {
                var row = dictionaryList[i];
                if (row == null)
                {
                    continue;
                }

                row.index = i;
                row.isKeyDuplicated = false;
                if (row.Key is null)
                {
                    continue;
                }

                if (ContainsKey(row.Key))
                {
                    row.isKeyDuplicated = true;
#if UNITY_EDITOR
                    hasDuplicates = true;
#endif
                    continue;
                }

                Add(row.Key, row.Value);
            }
        }

#if UNITY_EDITOR
        private void ReportDuplicates(TKey key)
        {
            int count = 1;
            foreach (var row in dictionaryList)
            {
                if (row != null && row.isKeyDuplicated && Comparer.Equals(key, row.Key))
                {
                    count++;
                }
            }

            if (count > 1)
            {
                Debug.LogError($"Key '{key}' is duplicated {count} times in the dictionary.");
            }
        }
#endif

        [Serializable]
        public class SerializedDictionaryKVPProps<TypeKey, TypeValue>
        {
            public TypeKey Key;
            public TypeValue Value;
            [HideInInspector] public int index;
            [HideInInspector] public bool isKeyDuplicated;

            public SerializedDictionaryKVPProps(TypeKey key, TypeValue value)
            {
                Key = key;
                Value = value;
            }

            public static implicit operator SerializedDictionaryKVPProps<TypeKey, TypeValue>(KeyValuePair<TypeKey, TypeValue> kvp)
            {
                return new SerializedDictionaryKVPProps<TypeKey, TypeValue>(kvp.Key, kvp.Value);
            }

            public static implicit operator KeyValuePair<TypeKey, TypeValue>(SerializedDictionaryKVPProps<TypeKey, TypeValue> kvp)
            {
                return new KeyValuePair<TypeKey, TypeValue>(kvp.Key, kvp.Value);
            }
        }
    }
}
