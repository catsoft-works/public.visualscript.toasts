using System;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Description")]
    [Category("Parameters/Toast Description")]

    [Description("The Description of the Toast being shown")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Keywords("Toast", "Notification", "Message", "Text")]

    [Serializable]
    public class TypeStringToastsParameterDescription : TypeString
    {
        public override string Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Description
                : string.Empty;
        }

        public override string ToString()
        {
            return "Toast Description";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
