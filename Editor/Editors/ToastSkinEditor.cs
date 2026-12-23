using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VisualScript.Icons;
using VisualScript.Runtime;
using VisualScript.Runtime.Toasts;

namespace VisualScript.Editor.Toasts
{
    [CustomEditor(typeof(ToastSkin))]
    public class ToastSkinEditor : UnityEditor.Editor
    {
        [NoAutoStaticsCleanup] private static IIcon ICON_ON_SHOW;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            SerializedProperty ui = this.serializedObject.FindProperty("m_UI");

            root.Add(Space.CreateSmall());
            root.Add(ValueField<ToastSkinBase>.Create(ui.displayName, ui, ValueConfig.Default));

            SerializedProperty maxToasts = this.serializedObject.FindProperty("m_MaxToasts");
            SerializedProperty overflow = this.serializedObject.FindProperty("m_Overflow");
            SerializedProperty order = this.serializedObject.FindProperty("m_Order");
            SerializedProperty transitionDuration = this.serializedObject.FindProperty("m_TransitionDuration");
            SerializedProperty transitionDirection = this.serializedObject.FindProperty("m_TransitionDirection");

            Indent indentToasts = new Indent();
            indentToasts.Add(new PropertyField(overflow));

            root.Add(Space.CreateSmall());
            root.Add(new PropertyField(maxToasts));
            root.Add(indentToasts);
            root.Add(new PropertyField(order));

            Indent indentTransition = new Indent();
            indentTransition.Add(new PropertyField(transitionDirection, "Direction"));

            root.Add(Space.CreateSmall());
            root.Add(new PropertyField(transitionDuration));
            root.Add(indentTransition);

            SerializedProperty audio = this.serializedObject.FindProperty("m_Audio");

            root.Add(Space.CreateSmall());
            root.Add(new PropertyField(audio));

            ICON_ON_SHOW ??= new IconToast(ColorTheme.Type.TextLight);

            Box boxOnShow = new Box(
                ICON_ON_SHOW.Texture,
                "On Show",
                true
            );

            SerializedProperty onShow = this.serializedObject.FindProperty("m_OnShow");
            boxOnShow.Add(new PropertyField(onShow));

            root.Add(Space.CreateSmall());
            root.Add(boxOnShow);

            return root;
        }
    }
}