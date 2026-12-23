using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("Dismiss all Toasts")]
    [Category("Toasts/Dismiss all Toasts")]

    [Description("Hides every Toast on screen and discards the ones that wait to be shown, whatever their Toast Skin")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeCross))]

    [Keywords("Toast", "Notification", "Alert", "Popup", "Message", "Banner", "Hide", "Clear", "Close", "Remove", "Every")]

    [Serializable]
    public class InstructionToastsDismissAll : Instruction
    {
        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => "Dismiss all Toasts";

        // RUN METHOD: ----------------------------------------------------------------------------

        protected override Awaitable Run(Args args)
        {
            ToastsManager.DismissAll();
            return Done;
        }
    }
}