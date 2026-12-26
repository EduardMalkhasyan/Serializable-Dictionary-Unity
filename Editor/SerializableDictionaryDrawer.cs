using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Project.Tools.DictionaryHelp
{
    [CustomPropertyDrawer(typeof(SerializableDictionary<,>), true)]
    public class SerializableDictionaryDrawer : PropertyDrawer
    {
        private const string OneAtATime = "Edit one dictionary at a time.";
        private const string Unsupported = "The key or value cannot be serialized by Unity.";
        private const string Missing = "Assign a key. This row is skipped.";
        private const string Duplicate = "Duplicate key. The first row wins.";
        private static readonly GUIContent KeyLabel = new GUIContent("Key");
        private static readonly GUIContent ValueLabel = new GUIContent("Value");
        private SerializedObject owner;
        private string path;
        private SerializedProperty rows;
        private ReorderableList list;

        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Gap => EditorGUIUtility.standardVerticalSpacing;

        public void SetupProps(SerializedProperty prop)
        {
            if (ReferenceEquals(owner, prop.serializedObject) && path == prop.propertyPath)
            {
                return;
            }

            owner = prop.serializedObject;
            path = prop.propertyPath;
            rows = prop.FindPropertyRelative("dictionaryList");
            list = null;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (property.isExpanded == false)
            {
                return Line;
            }

            SetupProps(property);
            if (owner.isEditingMultipleObjects || rows == null)
            {
                return Line * 3 + Gap;
            }

            PrepareList();
            return Line + Gap + list.GetHeight();
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SetupProps(property);
            GUIContent heading = EditorGUI.BeginProperty(position, label, property);
            int indent = EditorGUI.indentLevel;
            try
            {
                Rect field = EditorGUI.IndentedRect(position);
                Rect header = new Rect(position.x, position.y, position.width, Line);
                if (rows != null && owner.isEditingMultipleObjects == false)
                {
                    heading = new GUIContent(heading) { text = heading.text + " (" + rows.arraySize + ")" };
                }

                property.isExpanded = EditorGUI.Foldout(header, property.isExpanded, heading, true);
                if (property.isExpanded == false || field.height <= Line)
                {
                    return;
                }

                EditorGUI.indentLevel = 0;
                field.yMin += Line + Gap;
                if (owner.isEditingMultipleObjects || rows == null)
                {
                    EditorGUI.HelpBox(field, owner.isEditingMultipleObjects ? OneAtATime : Unsupported, MessageType.Info);
                    return;
                }

                PrepareList();
                list.DoList(field);
            }
            finally
            {
                EditorGUI.indentLevel = indent;
                EditorGUI.EndProperty();
            }
        }

        private void PrepareList()
        {
            list ??= new ReorderableList(owner, rows, true, true, true, true)
            {
                drawHeaderCallback = DrawHeading,
                elementHeightCallback = Height,
                drawElementCallback = DrawRow
            };
        }

        private static void DrawHeading(Rect area)
        {
            Split(area, out Rect left, out Rect right);
            EditorGUI.LabelField(left, KeyLabel, EditorStyles.miniBoldLabel);
            EditorGUI.LabelField(right, ValueLabel, EditorStyles.miniBoldLabel);
        }

        private static void Split(Rect area, out Rect left, out Rect right)
        {
            float split = area.x + area.width * 0.4f;
            left = new Rect(area.x, area.y, Mathf.Max(0.0f, split - area.x - 4.0f), area.height);
            right = new Rect(split + 4.0f, area.y, Mathf.Max(0.0f, area.xMax - split - 4.0f), area.height);
        }

        private static string Issue(SerializedProperty row, SerializedProperty key)
        {
            if (key.propertyType == SerializedPropertyType.ObjectReference && key.objectReferenceValue == null)
            {
                return Missing;
            }

            return row.FindPropertyRelative("isKeyDuplicated").boolValue ? Duplicate : null;
        }

        private static bool Stacked(SerializedProperty key, SerializedProperty value)
        {
            return key.hasVisibleChildren || value.hasVisibleChildren;
        }

        private float Height(int index)
        {
            if (index < 0 || index >= rows.arraySize)
            {
                return Line;
            }

            SerializedProperty row = rows.GetArrayElementAtIndex(index);
            SerializedProperty key = row.FindPropertyRelative("Key");
            SerializedProperty value = row.FindPropertyRelative("Value");
            if (key == null || value == null)
            {
                return Line * 2 + Gap * 2;
            }

            float alert = Issue(row, key) == null ? 0.0f : Line * 2 + Gap;
            float padding = Gap * 2 + alert;
            if (Stacked(key, value))
            {
                return padding + EditorGUI.GetPropertyHeight(key, KeyLabel, true) + Gap +
                    EditorGUI.GetPropertyHeight(value, ValueLabel, true);
            }

            return padding + Mathf.Max(EditorGUI.GetPropertyHeight(key, GUIContent.none, true),
                EditorGUI.GetPropertyHeight(value, GUIContent.none, true));
        }

        private void DrawRow(Rect rect, int index, bool active, bool focused)
        {
            if (index < 0 || index >= rows.arraySize)
            {
                return;
            }

            SerializedProperty row = rows.GetArrayElementAtIndex(index);
            SerializedProperty key = row.FindPropertyRelative("Key");
            SerializedProperty value = row.FindPropertyRelative("Value");
            rect.yMin += Gap;
            rect.yMax -= Gap;
            if (key == null || value == null)
            {
                EditorGUI.HelpBox(rect, Unsupported, MessageType.Warning);
                return;
            }

            string message = Issue(row, key);
            if (message != null)
            {
                Rect alert = new Rect(rect.x, rect.yMax - Line * 2, rect.width, Line * 2);
                rect.yMax = alert.y - Gap;
                EditorGUI.HelpBox(alert, message, MessageType.Warning);
            }

            if (Stacked(key, value))
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    Rect top = new Rect(rect.x, rect.y, rect.width, EditorGUI.GetPropertyHeight(key, KeyLabel, true));
                    rect.yMin = top.yMax + Gap;
                    EditorGUI.PropertyField(top, key, KeyLabel, true);
                    EditorGUI.PropertyField(rect, value, ValueLabel, true);
                }
                return;
            }

            Split(rect, out Rect left, out Rect right);
            EditorGUI.PropertyField(left, key, GUIContent.none, true);
            EditorGUI.PropertyField(right, value, GUIContent.none, true);
        }
    }
}
