using System;
using System.Collections.Generic;

namespace VisualScript.Runtime.Toasts
{
    public class ToastsDirectorUI
    {
        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private readonly IToastsView m_View;
        [NonSerialized] private readonly List<Toast> m_Toasts = new List<Toast>();

        // PROPERTIES: ----------------------------------------------------------------------------

        [field: NonSerialized] public ToastSkin Skin { get; }

        [field: NonSerialized] public bool IsOpen { get; private set; }

        public ReadOnlyListView<Toast> Toasts => this.m_Toasts;

        internal bool HasRoom =>
            this.Skin.Overflow == ToastOverflow.Replace ||
            this.CountShowing() < this.Skin.MaxToasts;

        // CONSTRUCTOR: ---------------------------------------------------------------------------

        internal ToastsDirectorUI(ToastSkin skin, IToastsView view)
        {
            this.Skin = skin;
            this.m_View = view;

            this.IsOpen = true;
            this.m_View.OnOpen(this);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void Close()
        {
            if (!this.IsOpen) return;
            this.IsOpen = false;

            if (AppManager.IsExiting) return;

            while (this.m_Toasts.Count > 0)
            {
                int index = this.m_Toasts.Count - 1;
                Toast toast = this.m_Toasts[index];

                this.m_Toasts.RemoveAt(index);

                toast.Finish();
                ToastsManager.NotifyHide(toast);
            }

            this.m_View.OnClose();
            this.Skin.Unbind(this.m_View);
        }

        public void Refresh()
        {
            if (!this.IsOpen) return;

            int count = this.m_Toasts.Count;
            bool isNewestFirst = this.Skin.Order == ToastOrder.NewestFirst;

            for (int i = 0; i < count; ++i)
            {
                Toast toast = this.m_Toasts[isNewestFirst ? count - 1 - i : i];
                this.m_View.Show(toast, i, new ToastEntry(toast));
            }
        }

        public void Dismiss(Toast toast)
        {
            if (this.m_Toasts.Contains(toast)) toast.Hide();
        }

        public void DismissAll()
        {
            foreach (Toast toast in this.m_Toasts)
            {
                toast.Hide();
            }
        }

        // INTERNAL METHODS: ----------------------------------------------------------------------

        internal void Show(Toast toast)
        {
            this.HideOverflow();

            toast.Show(
                this.Skin.GetTransitionDuration(toast.Args),
                this.Skin.TransitionDirection
            );
            this.m_Toasts.Add(toast);

            int index = this.Skin.Order == ToastOrder.NewestFirst
                ? 0
                : this.m_Toasts.Count - 1;

            this.m_View.Show(toast, index, new ToastEntry(toast));

            this.Skin.PlayAudio(toast);
            this.Skin.RunOnShow(toast);

            ToastsManager.NotifyShow(toast);
        }

        internal void Update()
        {
            if (!this.IsOpen) return;

            for (int i = this.m_Toasts.Count - 1; i >= 0; --i)
            {
                if (i >= this.m_Toasts.Count) continue;
                Toast toast = this.m_Toasts[i];

                toast.Update();
                if (toast.IsGone) this.Finish(i);
            }

            if (this.m_Toasts.Count == 0) this.Close();
            else this.Refresh();
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private void Finish(int index)
        {
            Toast toast = this.m_Toasts[index];
            this.m_Toasts.RemoveAt(index);

            this.m_View.Hide(toast);

            toast.Finish();
            ToastsManager.NotifyHide(toast);
        }

        private void HideOverflow()
        {
            if (this.Skin.Overflow != ToastOverflow.Replace) return;

            int excess = this.CountShowing() - this.Skin.MaxToasts + 1;

            for (int i = 0; i < this.m_Toasts.Count && excess > 0; ++i)
            {
                Toast toast = this.m_Toasts[i];
                if (toast.State != ToastState.Showing) continue;

                toast.Hide();
                excess -= 1;
            }
        }

        private int CountShowing()
        {
            int count = 0;

            foreach (Toast toast in this.m_Toasts)
            {
                if (toast.State == ToastState.Showing) count += 1;
            }

            return count;
        }
    }
}
