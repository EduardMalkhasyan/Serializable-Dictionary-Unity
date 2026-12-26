using Project.Tools.DictionaryHelp;
using UnityEngine;

namespace DictionarySamples
{
    public sealed class FirstDictionary : MonoBehaviour
    {
        [SerializeField] private SerializableDictionary<string, int> fruit = CreateFruit();

        private static SerializableDictionary<string, int> CreateFruit()
        {
            return new SerializableDictionary<string, int>
            {
                { "Apples", 3 },
                { "Pears", 2 }
            };
        }

        private void Reset()
        {
            fruit = CreateFruit();
        }

        private void Start()
        {
            fruit.TryGetValue("Apples", out int apples);
            fruit.TryGetValue("Pears", out int pears);
            int total = 0;
            foreach (int amount in fruit.Values)
            {
                total += amount;
            }

            Debug.Log($"Apples: {apples}, Pears: {pears}, Total: {total}", this);
        }
    }
}
