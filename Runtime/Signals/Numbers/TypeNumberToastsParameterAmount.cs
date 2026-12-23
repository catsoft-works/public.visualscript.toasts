using System;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Amount")]
    [Category("Parameters/Toast Amount")]

    [Description("The Amount of the Toast being shown, which adds up the Amount of every Toast grouped into it")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgePlus))]

    [Keywords("Toast", "Notification", "Message", "Quantity", "Sum", "Total", "Group")]

    [Serializable]
    public class TypeNumberToastsParameterAmount : TypeNumber
    {
        public override double Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Amount
                : 0;
        }

        public override string ToString()
        {
            return "Toast Amount";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
