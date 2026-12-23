using System;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Duration")]
    [Category("Parameters/Toast Duration")]

    [Description("The seconds the Toast being shown stays on screen")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeHourglass))]

    [Keywords("Toast", "Notification", "Message", "Time", "Seconds")]

    [Serializable]
    public class TypeNumberToastsParameterDuration : TypeNumber
    {
        public override double Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Duration
                : 0;
        }

        public override string ToString()
        {
            return "Toast Duration";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
