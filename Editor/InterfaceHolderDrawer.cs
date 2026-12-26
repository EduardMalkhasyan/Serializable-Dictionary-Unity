using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Project.Tools.InterfaceHelp
{
    [CustomPropertyDrawer(typeof(InterfaceHolder<>), true)]
    public class InterfaceHolderDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GUIContent title = EditorGUI.BeginProperty(position, label, property);
            bool mixed = EditorGUI.showMixedValue;
            try
            {
                SerializedProperty value = property.FindPropertyRelative("value");
                EditorGUI.showMixedValue = value.hasMultipleDifferentValues;
                EditorGUI.BeginChangeCheck();
                bool allowScene = EditorUtility.IsPersistent(property.serializedObject.targetObject) == false;
                MonoBehaviour assigned = EditorGUI.ObjectField(position, title, value.objectReferenceValue,
                    typeof(MonoBehaviour), allowScene) as MonoBehaviour;
                if (EditorGUI.EndChangeCheck() == false)
                {
                    return;
                }

                Type contract = Contract(fieldInfo?.FieldType);
                if (assigned == null || contract == null || contract.IsInstanceOfType(assigned))
                {
                    value.objectReferenceValue = assigned;
                }
                else
                {
                    Debug.LogWarning($"Assigned component must implement {contract.Name}.", assigned);
                }
            }
            finally
            {
                EditorGUI.showMixedValue = mixed;
                EditorGUI.EndProperty();
            }
        }

        private static Type Contract(Type type)
        {
            while (type != null)
            {
                if (type.IsArray)
                {
                    type = type.GetElementType();
                }
                else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
                {
                    type = type.GetGenericArguments()[0];
                }
                else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(InterfaceHolder<>))
                {
                    return type.GetGenericArguments()[0];
                }
                else
                {
                    type = type.BaseType;
                }
            }

            return null;
        }
    }
}
