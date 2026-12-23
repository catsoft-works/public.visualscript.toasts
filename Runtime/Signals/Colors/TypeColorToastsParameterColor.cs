using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Color")]
    [Category("Parameters/Toast Color")]

    [Description("The Color of the Toast being shown")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Keywords("Toast", "Notification", "Message", "Tint")]

    [Serializable]
    public class TypeColorToastsParameterColor : TypeColor
    {
        public override Color Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Color
                : default;
        }

        public override string ToString()
        {
            return "Toast Color";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
