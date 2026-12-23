using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using VisualScript.Icons;
using VisualScript.Runtime;
using VisualScript.Runtime.Toasts;

namespace VisualScript.Editor.Toasts
{
    [CustomEditor(typeof(ToastUI))]
    public class ToastUIEditor : UnityEditor.Editor
    {
        [NoAutoStaticsCleanup] private static IIcon ICON_CONTENT;
        [NoAutoStaticsCleanup] private static IIcon ICON_TIME;
        [NoAutoStaticsCleanup] private static IIcon ICON_TRANSITION;
        [NoAutoStaticsCleanup] private static IIcon ICON_ACTIVES;

        public override VisualElement CreateInspectorGUI()
        {
            ICON_CONTENT ??= new IconToast(ColorTheme.Type.TextLight);
            ICON_TIME ??= new IconTimer(ColorTheme.Type.TextLight);
            ICON_TRANSITION ??= new IconAnimation(ColorTheme.Type.TextLight);
            ICON_ACTIVES ??= new IconCubeOutline(ColorTheme.Type.TextLight);

            VisualElement root = new VisualElement();

            SerializedProperty title = this.serializedObject.FindProperty("m_Title");
            SerializedProperty description = this.serializedObject.FindProperty("m_Description");
            SerializedProperty icon = this.serializedObject.FindProperty("m_Icon");
            SerializedProperty color = this.serializedObject.FindProperty("m_Color");
            SerializedProperty amount = this.serializedObject.FindProperty("m_Amount");
            SerializedProperty count = this.serializedObject.FindProperty("m_Count");
            SerializedProperty buttonDismiss = this.serializedObject.FindProperty("m_ButtonDismiss");

            Section sectionContent = new Section(title, ICON_CONTENT.Texture, "Toast", true);
            sectionContent.Add(new PropertyField(title));
            sectionContent.Add(new PropertyField(description));
            sectionContent.Add(new PropertyField(icon));
            sectionContent.Add(new PropertyField(color));
            sectionContent.Add(Space.CreateSmall());
            sectionContent.Add(new PropertyField(amount));
            sectionContent.Add(new PropertyField(count));
            sectionContent.Add(Space.CreateSmall());
            sectionContent.Add(new PropertyField(buttonDismiss));

            root.Add(Space.CreateSmallest());
            root.Add(sectionContent);

            SerializedProperty duration = this.serializedObject.FindProperty("m_Duration");

            Section sectionTime = new Section(duration, ICON_TIME.Texture, "Time", true);
            sectionTime.Add(new PropertyField(duration));

            root.Add(Space.CreateSmallest());
            root.Add(sectionTime);

            SerializedProperty visibility = this.serializedObject.FindProperty("m_Visibility");
            SerializedProperty position = this.serializedObject.FindProperty("m_Position");
            SerializedProperty distance = this.serializedObject.FindProperty("m_Distance");
            SerializedProperty easing = this.serializedObject.FindProperty("m_Easing");

            Section sectionTransition = new Section(visibility, ICON_TRANSITION.Texture, "Transition", true);
            sectionTransition.Add(new PropertyField(visibility));
            sectionTransition.Add(Space.CreateSmall());
            sectionTransition.Add(new PropertyField(position));
            sectionTransition.Add(new PropertyField(distance));
            sectionTransition.Add(new PropertyField(easing));

            root.Add(Space.CreateSmallest());
            root.Add(sectionTransition);

            SerializedProperty activeIfTitle = this.serializedObject.FindProperty("m_ActiveIfTitle");
            SerializedProperty activeIfDescription = this.serializedObject.FindProperty("m_ActiveIfDescription");
            SerializedProperty activeIfIcon = this.serializedObject.FindProperty("m_ActiveIfIcon");
            SerializedProperty activeIfGrouped = this.serializedObject.FindProperty("m_ActiveIfGrouped");
            SerializedProperty activeIfHiding = this.serializedObject.FindProperty("m_ActiveIfHiding");

            Section sectionActives = new Section(activeIfTitle, ICON_ACTIVES.Texture, "States", true);
            sectionActives.Add(new PropertyField(activeIfTitle));
            sectionActives.Add(new PropertyField(activeIfDescription));
            sectionActives.Add(new PropertyField(activeIfIcon));
            sectionActives.Add(new PropertyField(activeIfGrouped));
            sectionActives.Add(new PropertyField(activeIfHiding));

            root.Add(Space.CreateSmallest());
            root.Add(sectionActives);

            return root;
        }
    }
}
