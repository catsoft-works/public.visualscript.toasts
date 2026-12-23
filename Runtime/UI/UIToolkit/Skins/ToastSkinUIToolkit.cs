using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;
using VisualScript.Icons;
using VisualScript.Runtime.UIToolkit;

namespace VisualScript.Runtime.Toasts
{
    [Title("UI Toolkit")]
    [Category("UI Toolkit")]

    [Description(
        "Uses the UI Toolkit system. The prefab is on screen while there are Toasts to show, " +
        "and its document makes a copy of the template inside " + ToastsTags.ITEMS + " for each one"
    )]
    [Image(typeof(IconUIToolkit), ColorTheme.Type.TextLight)]

    [Serializable]
    public class ToastSkinUIToolkit : ToastSkinBase, IAudit
    {
        private const string TITLE_DOCUMENT = "Document";
        private const string TITLE_ITEM = "Item Template";

        [NoAutoStaticsCleanup] private static readonly ISet<string> TAGS = TagUtils.GetTags(typeof(ToastsTags));

        [NoAutoStaticsCleanup] private static readonly TagAudit AUDIT_DOCUMENT = new TagAudit(
            TITLE_DOCUMENT, ToastsTags.PREFIX, TAGS,
            new TagEntry(ToastsTags.ITEMS, GraphicSet.None, true)
        );

        [NoAutoStaticsCleanup] private static readonly TagAudit AUDIT_ITEM = new TagAudit(
            TITLE_ITEM, ToastsTags.PREFIX, TAGS,
            new TagEntry(ToastsTags.ITEM_TITLE, GraphicSet.Text),
            new TagEntry(ToastsTags.ITEM_DESCRIPTION, GraphicSet.Text),
            new TagEntry(ToastsTags.ITEM_ICON, GraphicSet.Image),
            new TagEntry(ToastsTags.ITEM_COLOR, GraphicSet.Color),
            new TagEntry(ToastsTags.ITEM_AMOUNT, GraphicSet.Text),
            new TagEntry(ToastsTags.ITEM_COUNT, GraphicSet.Text),
            new TagEntry(ToastsTags.ITEM_DURATION),
            new TagEntry(ToastsTags.ITEM_DISMISS)
        );

        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GameObject m_Prefab;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public override IToastsView Bind(ToastSkin skin)
        {
            return PanelBase.Pick<ToastsDocument>(this.m_Prefab, skin);
        }

        public override void Unbind(IToastsView view)
        {
            if (view is not ToastsDocument document || document == null) return;
            if (document.isActiveAndEnabled) document.Release();
        }

        // AUDIT INTERFACE: -----------------------------------------------------------------------

        void IAudit.Audit(AuditReport report)
        {
            string error = PanelBase.GetPrefabError(this.m_Prefab);
            if (error != null) report.Error(error);

            VisualTreeAsset document = PanelBase.GetDocument(this.m_Prefab);
            if (document == null) return;

            VisualElement root = document.CloneTree();

            AUDIT_DOCUMENT.Run(report, root);
            AUDIT_ITEM.RunTemplate(report, root, ToastsTags.ITEMS);
        }
    }
}
