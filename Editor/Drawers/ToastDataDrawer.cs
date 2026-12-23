using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VisualScript.Runtime.Toasts;

namespace VisualScript.Editor.Toasts
{
    [CustomPropertyDrawer(typeof(ToastData))]
    public class ToastDataDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new VisualElement();

            root.Add(new PropertyField(property.FindPropertyRelative("m_Title")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Description")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Icon")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Color")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Amount")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Audio")));

            root.Add(Space.CreateSmaller());
            root.Add(new PropertyField(property.FindPropertyRelative("m_TimeScale")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Duration")));
            root.Add(new PropertyField(property.FindPropertyRelative("m_Group")));

            root.Add(Space.CreateSmaller());
            root.Add(new PropertyField(property.FindPropertyRelative("m_Skin")));

            return root;
        }
    }
}
