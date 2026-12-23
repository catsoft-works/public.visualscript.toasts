using System;
using UnityEngine;

namespace VisualScript.Runtime.Toasts
{
    [CreateAssetMenu(
        menuName = "Visual Script/UI/Toast Skin",
        fileName = "New Toast Skin"
    )]

    [Icon("Packages/works.catsoft.visualscript-toasts/Editor/Gizmos/GizmoToastSkin.png")]

    [Serializable]
    public class ToastSkin : ScriptableObject
    {
        private const int MIN_TOASTS = 1;

        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeReference] private ToastSkinBase m_UI = new ToastSkinUnityUI();

        [SerializeField] private EnablerInt m_MaxToasts = new EnablerInt(true, 5);
        [SerializeField] private ToastOverflow m_Overflow = ToastOverflow.Await;
        [SerializeField] private ToastOrder m_Order = ToastOrder.NewestFirst;

        [SerializeField] private GetNumber m_TransitionDuration = new GetNumber(0.25f);
        [SerializeField] private ToastDirection m_TransitionDirection = ToastDirection.Right;

        [SerializeField] private AudioFieldUI m_Audio = new AudioFieldUI();

        [SerializeField] private RunnerInstructions m_OnShow = new RunnerInstructions();

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private IdString m_OnShowId;

        // PROPERTIES: ----------------------------------------------------------------------------

        public int MaxToasts => this.m_MaxToasts.IsEnabled
            ? Math.Max(MIN_TOASTS, this.m_MaxToasts.Value)
            : int.MaxValue;

        public ToastOverflow Overflow => this.m_Overflow;

        public ToastOrder Order => this.m_Order;

        public ToastDirection TransitionDirection => this.m_TransitionDirection;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public ToastsDirectorUI Bind()
        {
            IToastsView view = this.m_UI?.Bind(this);
            return view != null ? new ToastsDirectorUI(this, view) : null;
        }

        // INTERNAL METHODS: ----------------------------------------------------------------------

        internal void Unbind(IToastsView view)
        {
            this.m_UI?.Unbind(view);
        }

        internal float GetTransitionDuration(Args args)
        {
            return this.m_TransitionDuration.GetFloat(args);
        }

        internal void PlayAudio(Toast toast)
        {
            if (toast.Audio == null) return;
            AudioManager.Play(toast.Audio, this.m_Audio.Get(toast.Args));
        }

        internal void RunOnShow(Toast toast)
        {
            if (this.m_OnShowId.IsEmpty)
            {
                this.m_OnShowId = $"toast-skin:on-show:{this.GetEntityId()}";
            }

            this.m_OnShow.Run(toast.Args, this.m_OnShowId).Fire(null, this);
        }
    }
}