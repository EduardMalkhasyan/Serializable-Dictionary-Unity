using Project.Tools.DictionaryHelp;
using UnityEngine;

namespace DictionaryEditorTests
{
    public sealed class DictionaryFixture : ScriptableObject
    {
        [SerializeField] private SerializableDictionary<string, int> fruit = new();
        [SerializeField] private SerializableDictionary<string, int[]> values = new();

        public SerializableDictionary<string, int> Fruit => fruit;
        public SerializableDictionary<string, int[]> Values => values;
    }
}
