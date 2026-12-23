using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("Dismiss Toasts")]
    [Category("Toasts/Dismiss Toasts")]

    [Description("Hides the Toasts of a Toast Skin that are on screen and discards the ones that wait to be shown")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeCross))]

    [Parameter("Skin", "The Toast Skin whose Toasts are dismissed")]

    [Keywords("Toast", "Notification", "Alert", "Popup", "Message", "Banner", "Hide", "Clear", "Close", "Remove")]

    [Serializable]
    public class InstructionToastsDismiss : Instruction
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetScriptableObject m_Skin = new GetScriptableObject(
            new TypeScriptableObjectToastsDefaultSkin()
        );

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => $"Dismiss Toasts of {this.m_Skin}";

        // RUN METHOD: ----------------------------------------------------------------------------

        protected override Awaitable Run(Args args)
        {
            ToastsManager.Dismiss(this.m_Skin.Get<ToastSkin>(args));
            return Done;
        }
    }
}