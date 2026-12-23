using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    [Title("Show Toast")]
    [Category("Toasts/Show Toast")]

    [Description("Shows a brief message on screen using a Toast Skin")]
    [Image(typeof(IconToast), ColorTheme.Type.TextLight)]

    [Parameter("Title", "The main text of the Toast, which also identifies it when grouping")]
    [Parameter("Description", "An optional secondary text")]
    [Parameter("Icon", "An optional image")]
    [Parameter("Color", "A color the Toast Skin uses to tint the Toast")]
    [Parameter("Amount", "A quantity the Toast Skin can display, such as the coins earned")]
    [Parameter("Audio", "An optional sound played when the Toast appears, with the audio settings of the Toast Skin")]
    [Parameter("Time Scale", "The clock used to measure the Duration and the Group time")]
    [Parameter("Duration", "The seconds the Toast stays on screen")]
    [Parameter("Group", "If enabled, the seconds the Toast waits before it is shown. Any other Toast with the same Title and Toast Skin raised meanwhile joins it, and their Amounts are added")]
    [Parameter("Skin", "The Toast Skin that displays the Toast, which by default is the one set in the Toasts section of the Settings window")]
    [Parameter("Await", "Determines if the instruction waits till the Toast is gone")]

    [Note("A Toast that waits for room on screen also takes the ones that have Group enabled")]

    [Keywords("Toast", "Notification", "Notify", "Alert", "Popup", "Message", "Banner", "Feed", "Push")]

    [Serializable]
    public class InstructionToastsShow : Instruction
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private ToastData m_Toast = new ToastData();
        [SerializeField] private GetBool m_Await = new GetBool(false);

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string GetTitle(GameObject source) => $"Show Toast {this.m_Toast}";

        // RUN METHOD: ----------------------------------------------------------------------------

        protected override async Awaitable Run(Args args)
        {
            Toast toast = ToastsManager.Show(this.m_Toast.Get(args), args);
            if (toast == null || !this.m_Await.Get(args)) return;

            await this.Until(() => toast.IsFinished);
        }
    }
}