using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using VisualScript.Runtime.UIToolkit;

namespace VisualScript.Runtime.Toasts
{
    [AddComponentMenu("")]

    public sealed class ToastsDocument : PanelBase, IToastsView
    {
        private const string BASE_STYLE_SHEET = "VisualScript-Toasts";

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private readonly Dictionary<Toast, ToastDocument> m_Shown = new Dictionary<Toast, ToastDocument>();
        [NonSerialized] private readonly List<ToastDocument> m_Ready = new List<ToastDocument>();

        [NonSerialized] private VisualElement m_Root;
        [NonSerialized] private VisualElement m_Container;
        [NonSerialized] private VisualTreeAsset m_Template;

        // PROPERTIES: ----------------------------------------------------------------------------

        [field: NonSerialized] public ToastsDirectorUI Director { get; private set; }

        // INITIALIZERS: --------------------------------------------------------------------------

        private void OnDisable()
        {
            this.Director?.Close();
        }

        // BUILD: ---------------------------------------------------------------------------------

        protected override void OnBuild(VisualElement root)
        {
            this.m_Root = root;
            this.m_Root.pickingMode = PickingMode.Ignore;

            TagUtils.AddBaseStyleSheet(root, Resources.Load<StyleSheet>(BASE_STYLE_SHEET));
            TagUtils.CopyNamesToClasses(root, ToastsTags.PREFIX);

            this.m_Shown.Clear();
            this.m_Ready.Clear();

            this.m_Container = TagUtils.FindFirstTag(root, ToastsTags.ITEMS);

            this.m_Template = this.m_Container != null
                ? TagUtils.FindTemplate(this.m_Container)
                : null;

            this.m_Container?.Clear();

            this.Director?.Refresh();
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void OnOpen(ToastsDirectorUI director)
        {
            this.Director = director;
        }

        public void OnClose()
        {
            this.Director = null;

            foreach (KeyValuePair<Toast, ToastDocument> entry in this.m_Shown)
            {
                this.Release(entry.Value);
            }

            this.m_Shown.Clear();
            this.m_Root?.RemoveFromClassList(ToastsTags.HAS_ITEMS);
        }

        public void Show(Toast toast, int index, in ToastEntry entry)
        {
            if (!this.m_Shown.TryGetValue(toast, out ToastDocument item))
            {
                item = this.Pick(toast, index);
                if (item == null) return;

                this.m_Shown.Add(toast, item);
                this.m_Root?.AddToClassList(ToastsTags.HAS_ITEMS);
            }

            item.Refresh(in entry);
        }

        public void Hide(Toast toast)
        {
            if (!this.m_Shown.Remove(toast, out ToastDocument item)) return;

            this.Release(item);
            this.m_Root?.EnableInClassList(ToastsTags.HAS_ITEMS, this.m_Shown.Count > 0);
        }

        // PRIVATE METHODS: -----------------------------------------------------------------------

        private ToastDocument Pick(Toast toast, int index)
        {
            if (this.m_Container == null || this.m_Template == null) return null;

            ToastDocument item;

            if (this.m_Ready.Count > 0)
            {
                int last = this.m_Ready.Count - 1;

                item = this.m_Ready[last];
                this.m_Ready.RemoveAt(last);
            }
            else
            {
                item = new ToastDocument(this, this.m_Template.Instantiate());
            }

            item.Enter(toast);
            this.m_Container.Insert(Mathf.Min(index, this.m_Container.childCount), item.Scope);

            return item;
        }

        private void Release(ToastDocument item)
        {
            item.Scope.RemoveFromHierarchy();
            this.m_Ready.Add(item);
        }
    }
}
