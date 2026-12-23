using System;
using UnityEngine;
using UnityEngine.UIElements;
using VisualScript.Runtime.UIToolkit;

namespace VisualScript.Runtime.Toasts
{
    internal sealed class ToastDocument
    {
        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private readonly TagBinding m_Title;
        [NonSerialized] private readonly TagBinding m_Description;
        [NonSerialized] private readonly TagBinding m_Icon;
        [NonSerialized] private readonly TagBinding m_Color;

        [NonSerialized] private readonly TagBinding m_Amount;
        [NonSerialized] private readonly TagBinding m_Count;

        [NonSerialized] private readonly TagBinding m_Duration;

        [NonSerialized] private readonly ToastsDocument m_Document;
        [NonSerialized] private Toast m_Toast;

        [NonSerialized] private int m_AmountShown;
        [NonSerialized] private int m_CountShown;

        [NonSerialized] private int m_EnterFrame;

        // PROPERTIES: ----------------------------------------------------------------------------

        [field: NonSerialized] public VisualElement Scope { get; }

        // CONSTRUCTOR: ---------------------------------------------------------------------------

        public ToastDocument(ToastsDocument document, VisualElement scope)
        {
            TagUtils.CopyNamesToClasses(scope, ToastsTags.PREFIX);

            this.m_Document = document;

            this.Scope = scope;
            this.Scope.AddToClassList(ToastsTags.ITEM);

            this.m_Title = new TagBinding(scope, ToastsTags.ITEM_TITLE);
            this.m_Description = new TagBinding(scope, ToastsTags.ITEM_DESCRIPTION);
            this.m_Icon = new TagBinding(scope, ToastsTags.ITEM_ICON);
            this.m_Color = new TagBinding(scope, ToastsTags.ITEM_COLOR);

            this.m_Amount = new TagBinding(scope, ToastsTags.ITEM_AMOUNT);
            this.m_Count = new TagBinding(scope, ToastsTags.ITEM_COUNT);

            this.m_Duration = new TagBinding(scope, ToastsTags.ITEM_DURATION);

            TagBinding dismiss = new TagBinding(scope, ToastsTags.ITEM_DISMISS);
            dismiss.RegisterClick(this.OnDismiss);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void Enter(Toast toast)
        {
            this.m_Toast = toast;

            this.m_AmountShown = int.MinValue;
            this.m_CountShown = int.MinValue;

            this.m_EnterFrame = Time.frameCount;

            this.Scope.RemoveFromClassList(ToastsTags.ITEM_IS_SHOWN);
            this.Scope.RemoveFromClassList(ToastsTags.ITEM_IS_HIDING);
        }

        public void Refresh(in ToastEntry entry)
        {
            this.m_Title.SetText(entry.title);
            this.m_Description.SetText(entry.description);
            this.m_Icon.SetImage(entry.icon);
            this.m_Color.SetColor(entry.color);

            if (this.m_AmountShown != entry.amount)
            {
                this.m_AmountShown = entry.amount;
                this.m_Amount.SetText(entry.amount.ToString());
            }

            if (this.m_CountShown != entry.count)
            {
                this.m_CountShown = entry.count;
                this.m_Count.SetText(entry.count.ToString());
            }

            this.m_Duration.SetRatio(1f - entry.progress);

            this.Scope.EnableInClassList(ToastsTags.ITEM_HAS_TITLE, entry.HasTitle);
            this.Scope.EnableInClassList(ToastsTags.ITEM_HAS_DESCRIPTION, entry.HasDescription);
            this.Scope.EnableInClassList(ToastsTags.ITEM_HAS_ICON, entry.HasIcon);
            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_GROUPED, entry.IsGrouped);

            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_MOVING_UP, entry.direction == ToastDirection.Up);
            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_MOVING_RIGHT, entry.direction == ToastDirection.Right);
            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_MOVING_LEFT, entry.direction == ToastDirection.Left);
            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_MOVING_DOWN, entry.direction == ToastDirection.Down);

            bool isShown = !entry.isHiding && Time.frameCount > this.m_EnterFrame;

            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_SHOWN, isShown);
            this.Scope.EnableInClassList(ToastsTags.ITEM_IS_HIDING, entry.isHiding);
        }

        // CALLBACK METHODS: ----------------------------------------------------------------------

        private void OnDismiss()
        {
            this.m_Document.Director?.Dismiss(this.m_Toast);
        }
    }
}
