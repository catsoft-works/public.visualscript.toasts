using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Get]

    [Title("Default Toast Skin")]
    [Category("Toasts/Default Toast Skin")]

    [Description("The Toast Skin set as the default one in the Toasts section of the Settings window")]
    [Image(typeof(IconToast), ColorTheme.Type.Blue, typeof(BadgeSkin))]

    [Keywords("Toast", "Notification", "Message", "UI", "Settings")]

    [Serializable]
    public class TypeScriptableObjectToastsDefaultSkin : TypeScriptableObject
    {
        public override ScriptableObject GetPreview(GameObject source) => ToastsRepository.Get.DefaultSkin;

        public override ScriptableObject Get(Args args)
        {
            return ToastsRepository.Get.DefaultSkin;
        }

        public override string ToString()
        {
            return "Default Toast Skin";
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}
