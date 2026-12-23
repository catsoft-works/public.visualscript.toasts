using System;
using UnityEngine;

namespace VisualScript.Runtime.Toasts
{
    public readonly struct ToastEntry
    {
        [NonSerialized] public readonly string title;
        [NonSerialized] public readonly string description;
        [NonSerialized] public readonly Sprite icon;
        [NonSerialized] public readonly Color color;

        [NonSerialized] public readonly int amount;
        [NonSerialized] public readonly int count;

        [NonSerialized] public readonly float progress;
        [NonSerialized] public readonly float remainingTime;

        [NonSerialized] public readonly float visibility;
        [NonSerialized] public readonly ToastDirection direction;
        [NonSerialized] public readonly bool isHiding;

        // PROPERTIES: ----------------------------------------------------------------------------

        public bool HasTitle => !string.IsNullOrEmpty(this.title);
        public bool HasDescription => !string.IsNullOrEmpty(this.description);
        public bool HasIcon => this.icon != null;

        public bool IsGrouped => this.count > 1;

        // CONSTRUCTOR: ---------------------------------------------------------------------------

        public ToastEntry(Toast toast)
        {
            this.title = toast.Title;
            this.description = toast.Description;
            this.icon = toast.Icon;
            this.color = toast.Color;

            this.amount = toast.Amount;
            this.count = toast.Count;

            this.progress = toast.Progress;
            this.remainingTime = toast.RemainingTime;

            this.visibility = toast.Visibility;
            this.direction = toast.TransitionDirection;
            this.isHiding = toast.State == ToastState.Hiding;
        }
    }
}
