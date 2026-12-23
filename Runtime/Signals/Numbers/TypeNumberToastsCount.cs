using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [Title("Toasts Count")]
    [Category("Toasts/Toasts Count")]

    [Description("The number of Toasts on screen, waiting to be shown, or both")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeHash))]

    [Keywords("Toast", "Notification", "Message", "Amount", "Number", "Queue", "Waiting", "Showing")]

    [Serializable]
    public class TypeNumberToastsCount : TypeNumber
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private TValueOrAny<GetScriptableObject> m_Skin = new TValueOrAny<GetScriptableObject>(
            ValueOrAny.Any,
            new GetScriptableObject(new TypeScriptableObjectToastSkin())
        );

        [SerializeField] private ToastsCount m_Toasts = ToastsCount.OnScreen;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public override double Get(Args args)
        {
            if (!this.m_Skin.IsSpecific) return ToastsManager.Count(this.m_Toasts);

            ToastSkin skin = this.m_Skin.Value.Get<ToastSkin>(args);
            return ToastsManager.Count(this.m_Toasts, skin);
        }

        public override string ToString() => this.m_Skin.IsSpecific
            ? $"{this.m_Skin} Toasts {TextUtils.Humanize(this.m_Toasts)}"
            : $"Toasts {TextUtils.Humanize(this.m_Toasts)}";

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}