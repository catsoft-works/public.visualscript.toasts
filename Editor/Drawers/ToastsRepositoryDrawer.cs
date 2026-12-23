using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VisualScript.Runtime.Toasts;

namespace VisualScript.Editor.Toasts
{
    [CustomPropertyDrawer(typeof(ToastsRepository))]
    public class ToastsRepositoryDrawer : PropertyDrawer
    {
        // PAINT METHODS: -------------------------------------------------------------------------

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new VisualElement();

            SerializedProperty defaultSkin = property.FindPropertyRelative("m_DefaultSkin");
            PropertyField fieldDefaultSkin = new PropertyField(defaultSkin);

            root.Add(new Title("Toasts"));
            root.Add(Space.CreateSmaller());
            root.Add(fieldDefaultSkin);

            return root;
        }
    }
}