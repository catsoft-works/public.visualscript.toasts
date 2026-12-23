using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("On Hide Toast")]
    [Category("Toasts/On Hide Toast")]

    [Description("Executes when a Toast is gone from the screen")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeExitRight))]

    [Parameter("Skin", "Any Toast, or only the ones of this Toast Skin")]

    [Note("Target is the game object that raised the Toast")]

    [Keywords("Toast", "Notification", "Alert", "Popup", "Message", "Banner", "Disappear", "Close", "Dismiss", "Finish")]

    [Serializable]
    public class TriggerToastsOnHide : Trigger
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private TValueOrAny<GetScriptableObject> m_Skin = new TValueOrAny<GetScriptableObject>(
            ValueOrAny.Any,
            new GetScriptableObject(new TypeScriptableObjectToastSkin())
        );

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => this.m_Skin.IsSpecific
            ? $"On Hide {this.m_Skin} Toast"
            : "On Hide any Toast";

        // INITIALIZERS: --------------------------------------------------------------------------

        public override void OnEnable()
        {
            base.OnEnable();
            ToastsManager.EventHide += this.OnHide;
        }

        public override void OnDisable()
        {
            base.OnDisable();
            ToastsManager.EventHide -= this.OnHide;
        }

        // CALLBACK METHODS: ----------------------------------------------------------------------

        private void OnHide(Toast toast)
        {
            using Args args = Args.Get(this.Component.gameObject, toast.Args.Source);
            args.SetParameter(Toast.PARAM_TOAST, toast);

            if (this.m_Skin.IsSpecific && this.m_Skin.Value.Get<ToastSkin>(args) != toast.Skin) return;
            this.Run(args);
        }
    }
}