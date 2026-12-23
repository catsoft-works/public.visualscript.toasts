using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Audio;

namespace VisualScript.Runtime.Toasts
{
    public class Toast
    {
        public const string PARAMETER_TOAST = "toasts:toast";

        [NoAutoStaticsCleanup] public static readonly PropertyName PARAM_TOAST = PARAMETER_TOAST;

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private float m_WaitTime;
        [NonSerialized] private float m_ShowTime;

        // PROPERTIES: ----------------------------------------------------------------------------

        [field: NonSerialized] public ToastSkin Skin { get; }
        [field: NonSerialized] public Args Args { get; }

        [field: NonSerialized] public string Title { get; }
        [field: NonSerialized] public string Description { get; private set; }
        [field: NonSerialized] public Sprite Icon { get; private set; }
        [field: NonSerialized] public Color Color { get; private set; }

        [field: NonSerialized] public AudioResource Audio { get; private set; }

        [field: NonSerialized] public int Amount { get; private set; }
        [field: NonSerialized] public int Count { get; private set; }

        [field: NonSerialized] public ITimeScale TimeScale { get; }
        [field: NonSerialized] public float Duration { get; private set; }

        [field: NonSerialized] public bool CanGroup { get; }
        [field: NonSerialized] public float GroupTime { get; }

        [field: NonSerialized] public ToastState State { get; private set; }

        [field: NonSerialized] public float TransitionDuration { get; private set; }
        [field: NonSerialized] public ToastDirection TransitionDirection { get; private set; }

        [field: NonSerialized] public float Visibility { get; private set; }

        public float Progress => this.State switch
        {
            ToastState.Waiting => 0f,
            ToastState.Showing => this.Duration > 0f
                ? Mathf.Clamp01(this.m_ShowTime / this.Duration)
                : 1f,
            _ => 1f
        };

        public float RemainingTime => this.State switch
        {
            ToastState.Waiting => this.Duration,
            ToastState.Showing => Mathf.Max(0f, this.Duration - this.m_ShowTime),
            _ => 0f
        };

        public bool IsOnScreen => this.State is ToastState.Showing or ToastState.Hiding;

        public bool IsFinished => this.State == ToastState.Finished;

        internal bool IsReady => !this.CanGroup || this.m_WaitTime >= this.GroupTime;

        internal bool IsGone => this.State == ToastState.Hiding && this.Visibility <= 0f;

        // CONSTRUCTOR: ---------------------------------------------------------------------------

        internal Toast(ToastSkin skin, in ToastConfig config, Args args)
        {
            this.Skin = skin;

            this.Args = Args.Get(args);
            this.Args.SetParameter(PARAM_TOAST, this);

            this.Title = config.title;
            this.Description = config.description;
            this.Icon = config.icon;
            this.Color = config.color;
            this.Audio = config.audio;

            this.Amount = config.amount;
            this.Count = 1;

            this.TimeScale = config.timeScale;
            this.Duration = config.duration;

            this.CanGroup = config.canGroup;
            this.GroupTime = config.groupTime;

            this.State = ToastState.Waiting;
        }

        // INTERNAL METHODS: ----------------------------------------------------------------------

        internal bool CanGroupWith(ToastSkin skin, in ToastConfig config)
        {
            return this.State == ToastState.Waiting &&
                   this.CanGroup &&
                   this.Skin == skin &&
                   this.Title == config.title;
        }

        internal void Group(in ToastConfig config)
        {
            this.Description = config.description;
            this.Icon = config.icon;
            this.Color = config.color;
            this.Audio = config.audio;
            this.Duration = config.duration;

            this.Amount += config.amount;
            this.Count += 1;
        }

        internal void Show(float transitionDuration, ToastDirection transitionDirection)
        {
            this.State = ToastState.Showing;

            this.TransitionDuration = Mathf.Max(0f, transitionDuration);
            this.TransitionDirection = transitionDirection;

            this.Visibility = this.TransitionDuration > 0f ? 0f : 1f;
        }

        internal void Hide()
        {
            if (this.State == ToastState.Showing) this.State = ToastState.Hiding;
        }

        internal void Finish()
        {
            this.State = ToastState.Finished;
            this.Visibility = 0f;
        }

        internal void Update()
        {
            float deltaTime = TimeManager.GetDeltaTime(this.TimeScale);

            switch (this.State)
            {
                case ToastState.Waiting:
                    this.m_WaitTime += deltaTime;
                    break;

                case ToastState.Showing:
                    this.m_ShowTime += deltaTime;
                    this.Visibility = this.MoveVisibility(1f, deltaTime);
                    if (this.m_ShowTime >= this.Duration) this.State = ToastState.Hiding;
                    break;

                case ToastState.Hiding:
                    this.Visibility = this.MoveVisibility(0f, deltaTime);
                    break;

                case ToastState.Finished:
                    break;

                default: throw new ArgumentOutOfRangeException();
            }
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private float MoveVisibility(float target, float deltaTime)
        {
            return this.TransitionDuration > 0f
                ? Mathf.MoveTowards(this.Visibility, target, deltaTime / this.TransitionDuration)
                : target;
        }

        // STRING: --------------------------------------------------------------------------------

        public override string ToString() => this.Title;
    }
}