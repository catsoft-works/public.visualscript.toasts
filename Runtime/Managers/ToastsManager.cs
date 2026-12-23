using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Pool;

namespace VisualScript.Runtime.Toasts
{
    [AddComponentMenu("")]
    public partial class ToastsManager : Singleton<ToastsManager>
    {
        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private readonly List<Toast> m_Waiting = new List<Toast>();
        [NonSerialized] private readonly List<ToastsDirectorUI> m_Directors = new List<ToastsDirectorUI>();

        // EVENTS: --------------------------------------------------------------------------------

        [AutoStaticsCleanup] public static event Action<Toast> EventShow;
        [AutoStaticsCleanup] public static event Action<Toast> EventHide;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public static Toast Show(in ToastConfig config, Args args)
        {
            ToastsManager manager = Instance;
            if (manager == null) return null;

            ToastSkin skin = config.skin != null
                ? config.skin
                : ToastsRepository.Get.DefaultSkin;

            if (skin == null) return null;

            if (config.canGroup)
            {
                foreach (Toast waiting in manager.m_Waiting)
                {
                    if (!waiting.CanGroupWith(skin, in config)) continue;

                    waiting.Group(in config);
                    return waiting;
                }
            }

            Toast toast = new Toast(skin, in config, args);
            manager.m_Waiting.Add(toast);

            return toast;
        }

        public static void Dismiss(Toast toast)
        {
            ToastsManager manager = Instance;
            if (manager == null || toast == null) return;

            if (manager.m_Waiting.Remove(toast)) toast.Finish();
            else toast.Hide();
        }

        public static void Dismiss(ToastSkin skin)
        {
            ToastsManager manager = Instance;
            if (manager == null || skin == null) return;

            manager.DismissToasts(skin);
        }

        public static void DismissAll()
        {
            ToastsManager manager = Instance;
            if (manager == null) return;

            manager.DismissToasts(null);
        }

        public static int Count(ToastsCount count)
        {
            ToastsManager manager = Instance;
            return manager != null ? manager.CountToasts(count, null) : 0;
        }

        public static int Count(ToastsCount count, ToastSkin skin)
        {
            ToastsManager manager = Instance;
            return manager != null && skin != null ? manager.CountToasts(count, skin) : 0;
        }

        // INTERNAL METHODS: ----------------------------------------------------------------------

        internal static void NotifyShow(Toast toast) => EventShow?.Invoke(toast);

        internal static void NotifyHide(Toast toast) => EventHide?.Invoke(toast);

        // UPDATE METHODS: ------------------------------------------------------------------------

        private void Update()
        {
            this.UpdateWaiting();
            this.UpdateDirectors();
        }

        private void UpdateWaiting()
        {
            if (this.m_Waiting.Count == 0) return;

            List<Toast> toasts = ListPool<Toast>.Get();

            try
            {
                foreach (Toast toast in this.m_Waiting)
                {
                    toasts.Add(toast);
                }

                foreach (Toast toast in toasts)
                {
                    if (toast.State != ToastState.Waiting) continue;

                    toast.Update();
                    if (toast.IsReady) this.Dispatch(toast);
                }
            }
            finally
            {
                ListPool<Toast>.Release(toasts);
            }
        }

        private void UpdateDirectors()
        {
            for (int i = this.m_Directors.Count - 1; i >= 0; --i)
            {
                ToastsDirectorUI director = this.m_Directors[i];

                director.Update();
                if (!director.IsOpen) this.m_Directors.RemoveAt(i);
            }
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private void Dispatch(Toast toast)
        {
            ToastsDirectorUI director = this.RequireDirector(toast.Skin);

            if (director == null)
            {
                this.Drop(toast);
                return;
            }

            if (!director.HasRoom)
            {
                if (toast.Skin.Overflow == ToastOverflow.Ignore) this.Drop(toast);
                return;
            }

            this.m_Waiting.Remove(toast);
            director.Show(toast);
        }

        private void Drop(Toast toast)
        {
            this.m_Waiting.Remove(toast);
            toast.Finish();
        }

        private ToastsDirectorUI RequireDirector(ToastSkin skin)
        {
            foreach (ToastsDirectorUI director in this.m_Directors)
            {
                if (director.IsOpen && director.Skin == skin) return director;
            }

            ToastsDirectorUI created = skin != null ? skin.Bind() : null;
            if (created != null) this.m_Directors.Add(created);

            return created;
        }

        private void DismissToasts(ToastSkin skin)
        {
            for (int i = this.m_Waiting.Count - 1; i >= 0; --i)
            {
                Toast toast = this.m_Waiting[i];
                if (skin != null && toast.Skin != skin) continue;

                this.m_Waiting.RemoveAt(i);
                toast.Finish();
            }

            foreach (ToastsDirectorUI director in this.m_Directors)
            {
                if (skin == null || director.Skin == skin) director.DismissAll();
            }
        }

        private int CountToasts(ToastsCount count, ToastSkin skin)
        {
            int total = 0;

            if (count != ToastsCount.Waiting)
            {
                foreach (ToastsDirectorUI director in this.m_Directors)
                {
                    if (skin == null || director.Skin == skin) total += director.Toasts.Count;
                }
            }

            if (count != ToastsCount.OnScreen)
            {
                foreach (Toast toast in this.m_Waiting)
                {
                    if (skin == null || toast.Skin == skin) total += 1;
                }
            }

            return total;
        }
    }
}
