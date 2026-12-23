using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [Inline(nameof(m_Value), typeof(ToastSkin), false)]

    [Title("Toast Skin")]
    [Category("Toasts/Toast Skin")]

    [Description("A Toast Skin asset reference")]
    [Image(typeof(IconToast), ColorTheme.Type.Blue, typeof(BadgeSkin))]

    [Keywords("Toast", "Notification", "Message", "UI")]

    [Serializable]
    public class TypeScriptableObjectToastSkin : TypeScriptableObject
    {
        [SerializeField] private ToastSkin m_Value;

        public override ScriptableObject GetPreview(GameObject source) => this.m_Value;

        public TypeScriptableObjectToastSkin() : this(null)
        { }

        public TypeScriptableObjectToastSkin(ToastSkin value)
        {
            this.m_Value = value;
        }

        public override ScriptableObject Get(Args args)
        {
            return this.m_Value;
        }

        public override string ToString()
        {
            return TextUtils.Name(this.m_Value);
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.OnEditorChange;
    }
}
