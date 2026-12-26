using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Project.Tools.DictionaryHelp;
using Project.Tools.Help;
using Project.Tools.InterfaceHelp;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Map = Project.Tools.DictionaryHelp.SerializableDictionary<string, int>;
using Row = Project.Tools.DictionaryHelp.SerializableDictionary<string, int>.SerializedDictionaryKVPProps<string, int>;

namespace DictionaryEditorTests
{
    public sealed class SerializableDictionaryTests
    {
        [Test]
        public void DuplicateRowsAndInvalidKeysSurviveRoundTrip()
        {
            Map map = new Map();
            List<Row> rows = Rows(map);
            rows.Add(new Row("A", 3));
            rows.Add(new Row(null, 8));
            rows.Add(new Row("A", 5));
            rows.Add(new Row("B", 2));
            Load(map);
            Assert.AreEqual(2, map.Count);
            Assert.IsTrue(map.TryGetValue("A", out int first));
            Assert.AreEqual(3, first);
            Assert.IsTrue(rows[2].isKeyDuplicated);
            map["A"] = 10;
            map.Remove("B");
            map.Add("C", 11);
            Store(map);
            Store(map);
            Assert.AreEqual(4, rows.Count);
            Assert.AreEqual(10, rows[0].Value);
            Assert.IsNull(rows[1].Key);
            Assert.AreEqual(8, rows[1].Value);
            Assert.AreEqual(5, rows[2].Value);
            Assert.AreEqual("C", rows[3].Key);
            rows[1].Key = "B";
            rows[2].Key = "D";
            Load(map);
            Assert.AreEqual(10, map["A"]);
            Assert.AreEqual(8, map["B"]);
            Assert.AreEqual(11, map["C"]);
            Assert.AreEqual(5, map["D"]);
            Assert.IsFalse(rows[2].isKeyDuplicated);
        }

        [Test]
        public void RemovedDuplicateDoesNotReappearAfterReload()
        {
            Map map = new Map();
            List<Row> rows = Rows(map);
            rows.Add(new Row("A", 3));
            rows.Add(new Row("A", 5));
            rows.Add(new Row("B", 8));
            rows.Add(new Row("C", 9));
            Load(map);
            map.Remove("A");
            Store(map);
            Load(map);
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual("B", rows[0].Key);
            Assert.AreEqual(0, rows[0].index);
            Assert.AreEqual("C", rows[1].Key);
            Assert.AreEqual(1, rows[1].index);
            Assert.IsFalse(map.ContainsKey("A"));
            map.Clear();
            Store(map);
            Assert.AreEqual(0, rows.Count);
        }

        [Test]
        public void EditorIndexerReportsDuplicatesAndMissingKeys()
        {
            Map map = new Map();
            Rows(map).Add(new Row("A", 1));
            Rows(map).Add(new Row("A", 2));
            Load(map);
            LogAssert.Expect(LogType.Error, "Key 'A' is duplicated 2 times in the dictionary.");
            Assert.AreEqual(1, map["A"]);
            LogAssert.Expect(LogType.Error, "Key 'Missing' not found in dictionary.");
            Assert.AreEqual(0, map["Missing"]);
            Assert.IsFalse(map.TryGetValue("Missing", out _));
        }

        [Test]
        public void InspectorEditsUpdateOnlyTheSelectedDictionary()
        {
            DictionaryFixture first = ScriptableObject.CreateInstance<DictionaryFixture>();
            DictionaryFixture second = ScriptableObject.CreateInstance<DictionaryFixture>();
            try
            {
                first.Fruit["Apples"] = 3;
                second.Fruit["Pears"] = 2;
                using SerializedObject a = new SerializedObject(first);
                using SerializedObject b = new SerializedObject(second);
                SerializedProperty apple = a.FindProperty("fruit");
                SerializedProperty pear = b.FindProperty("fruit");
                apple.isExpanded = true;
                pear.isExpanded = true;
                SerializableDictionaryDrawer drawer = new SerializableDictionaryDrawer();
                Assert.Greater(drawer.GetPropertyHeight(apple, GUIContent.none), EditorGUIUtility.singleLineHeight);
                Assert.Greater(drawer.GetPropertyHeight(pear, GUIContent.none), EditorGUIUtility.singleLineHeight);
                SerializedProperty row = pear.FindPropertyRelative("dictionaryList").GetArrayElementAtIndex(0);
                row.FindPropertyRelative("Value").intValue = 7;
                b.ApplyModifiedPropertiesWithoutUndo();
                Assert.AreEqual(3, first.Fruit["Apples"]);
                Assert.AreEqual(7, second.Fruit["Pears"]);
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void LegacyFieldNamesAndArrayValuesRoundTrip()
        {
            DictionaryFixture first = ScriptableObject.CreateInstance<DictionaryFixture>();
            DictionaryFixture second = ScriptableObject.CreateInstance<DictionaryFixture>();
            try
            {
                string json = "{\"fruit\":{\"dictionaryList\":[{\"Key\":\"Apples\",\"Value\":3,\"index\":0,\"isKeyDuplicated\":false}]}}";
                JsonUtility.FromJsonOverwrite(json, first);
                Assert.AreEqual(3, first.Fruit["Apples"]);
                first.Values["Range"] = new[] { 2, 4, 6 };
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(first), second);
                CollectionAssert.AreEqual(new[] { 2, 4, 6 }, second.Values["Range"]);
                Assert.AreEqual(3, second.Fruit["Apples"]);
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void WrappersKeepTheirTypeContract()
        {
            DictionaryFixture target = ScriptableObject.CreateInstance<DictionaryFixture>();
            try
            {
                Assert.AreSame(target, new UnityObjectWrapper<DictionaryFixture>(target).Value);
                Assert.IsNull(new UnityObjectWrapper<Texture>(target).Value);
                LogAssert.Expect(LogType.Error, "value is null");
                Assert.IsNull(new InterfaceHolder<ISerializationCallbackReceiver>(null).Value);
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        private static List<Row> Rows(Map map)
        {
            FieldInfo field = typeof(Map).GetField("dictionaryList", BindingFlags.Instance | BindingFlags.NonPublic);
            return (List<Row>)field.GetValue(map);
        }

        private static void Load(Map map)
        {
            ((ISerializationCallbackReceiver)map).OnAfterDeserialize();
        }

        private static void Store(Map map)
        {
            ((ISerializationCallbackReceiver)map).OnBeforeSerialize();
        }
    }
}
