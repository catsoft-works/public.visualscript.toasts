using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("On Show Toast")]
    [Category("Toasts/On Show Toast")]

    [Description("Executes when a Toast appears on screen")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight, typeof(BadgeEnterLeft))]

    [Parameter("Skin", "Any Toast, or only the ones of this Toast Skin")]

    [Note("Target is the game object that raised the Toast")]

    [Keywords("Toast", "Notification", "Alert", "Popup", "Message", "Banner", "Appear", "Open")]

    [Serializable]
    public class TriggerToastsOnShow : Trigger
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private TValueOrAny<GetScriptableObject> m_Skin = new TValueOrAny<GetScriptableObject>(
            ValueOrAny.Any,
            new GetScriptableObject(new TypeScriptableObjectToastSkin())
        );

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => this.m_Skin.IsSpecific
            ? $"On Show {this.m_Skin} Toast"
            : "On Show any Toast";

        // INITIALIZERS: --------------------------------------------------------------------------

        public override void OnEnable()
        {
            base.OnEnable();
            ToastsManager.EventShow += this.OnShow;
        }

        public override void OnDisable()
        {
            base.OnDisable();
            ToastsManager.EventShow -= this.OnShow;
        }

        // CALLBACK METHODS: ----------------------------------------------------------------------

        private void OnShow(Toast toast)
        {
            using Args args = Args.Get(this.Component.gameObject, toast.Args.Source);
            args.SetParameter(Toast.PARAM_TOAST, toast);

            if (this.m_Skin.IsSpecific && this.m_Skin.Value.Get<ToastSkin>(args) != toast.Skin) return;
            this.Run(args);
        }
    }
}