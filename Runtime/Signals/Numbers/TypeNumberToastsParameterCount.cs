using System;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Count")]
    [Category("Parameters/Toast Count")]

    [Description("How many Toasts were grouped into the Toast being shown, which is 1 for a Toast that grouped none")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeHash))]

    [Keywords("Toast", "Notification", "Message", "Times", "Group", "Stack", "Merge")]

    [Serializable]
    public class TypeNumberToastsParameterCount : TypeNumber
    {
        public override double Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Count
                : 0;
        }

        public override string ToString()
        {
            return "Toast Count";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
