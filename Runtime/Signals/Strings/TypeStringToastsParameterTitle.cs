using System;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Title")]
    [Category("Parameters/Toast Title")]

    [Description("The Title of the Toast being shown")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Keywords("Toast", "Notification", "Message", "Text", "Name")]

    [Serializable]
    public class TypeStringToastsParameterTitle : TypeString
    {
        public override string Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Title
                : string.Empty;
        }

        public override string ToString()
        {
            return "Toast Title";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
