using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [ScopeByType(typeof(ToastSkin))]
    [ScopeByPropertySubpath("m_OnShow")]

    [Title("Toast Icon")]
    [Category("Parameters/Toast Icon")]

    [Description("The Icon of the Toast being shown")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Keywords("Toast", "Notification", "Message", "Image")]

    [Serializable]
    public class TypeSpriteToastsParameterIcon : TypeSprite
    {
        public override Sprite Get(Args args)
        {
            return args.TryGetParameter(Toast.PARAM_TOAST, out Toast toast)
                ? toast.Icon
                : null;
        }

        public override string ToString()
        {
            return "Toast Icon";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
