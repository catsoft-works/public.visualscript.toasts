using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VisualScript.Runtime.Toasts;

namespace VisualScript.Editor.Toasts
{
    [CustomEditor(typeof(ToastsUI))]
    public class ToastsUIEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            SerializedProperty container = this.serializedObject.FindProperty("m_Container");
            SerializedProperty toastPrefab = this.serializedObject.FindProperty("m_ToastPrefab");

            root.Add(Space.CreateSmaller());
            root.Add(new PropertyField(container));
            root.Add(new PropertyField(toastPrefab));

            return root;
        }
    }
}
