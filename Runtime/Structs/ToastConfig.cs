using System;
using UnityEngine;
using UnityEngine.Audio;

namespace VisualScript.Runtime.Toasts
{
    public readonly struct ToastConfig
    {
        [NonSerialized] public readonly ToastSkin skin;

        [NonSerialized] public readonly string title;
        [NonSerialized] public readonly string description;
        [NonSerialized] public readonly Sprite icon;
        [NonSerialized] public readonly Color color;
        [NonSerialized] public readonly int amount;
        [NonSerialized] public readonly AudioResource audio;

        [NonSerialized] public readonly ITimeScale timeScale;
        [NonSerialized] public readonly float duration;

        [NonSerialized] public readonly bool canGroup;
        [NonSerialized] public readonly float groupTime;

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public ToastConfig(
            ToastSkin skin,
            string title,
            string description,
            Sprite icon,
            Color color,
            int amount,
            AudioResource audio,
            ITimeScale timeScale,
            float duration)
        {
            this.skin = skin;

            this.title = title ?? string.Empty;
            this.description = description ?? string.Empty;
            this.icon = icon;
            this.color = color;
            this.amount = amount;
            this.audio = audio;

            this.timeScale = timeScale ?? TimeScale.GameTime;
            this.duration = Mathf.Max(0f, duration);

            this.canGroup = false;
            this.groupTime = 0f;
        }

        private ToastConfig(in ToastConfig config, float groupTime)
        {
            this.skin = config.skin;

            this.title = config.title;
            this.description = config.description;
            this.icon = config.icon;
            this.color = config.color;
            this.amount = config.amount;
            this.audio = config.audio;

            this.timeScale = config.timeScale;
            this.duration = config.duration;

            this.canGroup = true;
            this.groupTime = Mathf.Max(0f, groupTime);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public ToastConfig WithGroup(float groupTime)
        {
            return new ToastConfig(in this, groupTime);
        }
    }
}
