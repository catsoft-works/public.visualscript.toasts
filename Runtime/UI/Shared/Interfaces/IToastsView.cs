namespace VisualScript.Runtime.Toasts
{
    public interface IToastsView
    {
        ToastsDirectorUI Director { get; }

        void OnOpen(ToastsDirectorUI director);
        void OnClose();

        void Show(Toast toast, int index, in ToastEntry entry);
        void Hide(Toast toast);
    }
}
