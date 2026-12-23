using System;
using System.Collections.Generic;
using UnityEngine;

namespace VisualScript.Runtime.Toasts
{
    [AddComponentMenu("Visual Script/UI/Toasts UI")]
    [DisallowMultipleComponent]

    [Serializable]
    public class ToastsUI : InitMonoBehaviour, IToastsView
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private RectTransform m_Container;
        [SerializeField] private GameObject m_ToastPrefab;

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private Dictionary<Toast, ToastUI> m_Shown;
        [NonSerialized] private List<ToastUI> m_Ready;

        // PROPERTIES: ----------------------------------------------------------------------------

        [field: NonSerialized] public ToastsDirectorUI Director { get; private set; }

        [field: NonSerialized] internal GameObject Instance { get; set; }

        internal bool HasContainer => this.m_Container != null;

        internal bool HasToastPrefab =>
            this.m_ToastPrefab != null &&
            this.m_ToastPrefab.TryGetComponent(out ToastUI _);

        // INITIALIZERS: --------------------------------------------------------------------------

        protected override void OnAwake()
        {
            this.m_Shown = new Dictionary<Toast, ToastUI>();
            this.m_Ready = new List<ToastUI>();
        }

        private void OnDisable()
        {
            this.Director?.Close();
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void OnOpen(ToastsDirectorUI director)
        {
            this.RequireAwakening();
            this.Director = director;

            foreach (ToastUI toastUI in this.m_Ready)
            {
                if (toastUI != null) toastUI.gameObject.SetActive(false);
            }
        }

        public void OnClose()
        {
            this.Director = null;

            foreach (KeyValuePair<Toast, ToastUI> entry in this.m_Shown)
            {
                this.m_Ready.Add(entry.Value);
            }

            this.m_Shown.Clear();
        }

        public void Show(Toast toast, int index, in ToastEntry entry)
        {
            if (!this.m_Shown.TryGetValue(toast, out ToastUI toastUI))
            {
                toastUI = this.Pick(index);
                if (toastUI == null) return;

                toastUI.Bind(this, toast);
                this.m_Shown.Add(toast, toastUI);
            }

            if (toastUI != null) toastUI.Refresh(in entry);
        }

        public void Hide(Toast toast)
        {
            if (!this.m_Shown.Remove(toast, out ToastUI toastUI)) return;
            if (toastUI == null) return;

            toastUI.transform.SetAsLastSibling();
            toastUI.gameObject.SetActive(false);

            this.m_Ready.Add(toastUI);
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private ToastUI Pick(int index)
        {
            ToastUI toastUI = null;

            while (toastUI == null && this.m_Ready.Count > 0)
            {
                int last = this.m_Ready.Count - 1;

                toastUI = this.m_Ready[last];
                this.m_Ready.RemoveAt(last);
            }

            if (toastUI == null)
            {
                if (!this.HasContainer || !this.HasToastPrefab) return null;

                GameObject instance = Instantiate(this.m_ToastPrefab, this.m_Container);
                toastUI = instance.GetComponent<ToastUI>();
            }

            toastUI.transform.SetSiblingIndex(Mathf.Min(index, this.m_Shown.Count));
            toastUI.gameObject.SetActive(true);

            return toastUI;
        }
    }
}
