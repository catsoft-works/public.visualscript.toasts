using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("Has Toasts")]
    [Category("Toasts/Has Toasts")]

    [Description("Returns success if there is any Toast on screen, waiting to be shown, or either")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Parameter("Skin", "Any Toast, or only the ones of this Toast Skin")]
    [Parameter("Toasts", "Whether to look at the Toasts on screen, the ones that wait to be shown, or all of them")]

    [Keywords("Toast", "Notification", "Alert", "Popup", "Message", "Banner", "Showing", "Visible", "Waiting", "Queue")]

    [Serializable]
    public class ConditionToastsHasToasts : Condition
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private TValueOrAny<GetScriptableObject> m_Skin = new TValueOrAny<GetScriptableObject>(
            ValueOrAny.Any,
            new GetScriptableObject(new TypeScriptableObjectToastSkin())
        );

        [SerializeField] private ToastsCount m_Toasts = ToastsCount.OnScreen;

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => this.m_Skin.IsSpecific
            ? $"Has {this.m_Skin} Toasts {TextUtils.Humanize(this.m_Toasts)}"
            : $"Has Toasts {TextUtils.Humanize(this.m_Toasts)}";

        // RUN METHOD: ----------------------------------------------------------------------------

        protected override bool Run(Args args)
        {
            if (!this.m_Skin.IsSpecific) return ToastsManager.Count(this.m_Toasts) > 0;

            ToastSkin skin = this.m_Skin.Value.Get<ToastSkin>(args);
            return ToastsManager.Count(this.m_Toasts, skin) > 0;
        }
    }
}