using System;

namespace VisualScript.Runtime.Toasts
{
    [Title("UI")]

    [Serializable]
    public abstract class ToastSkinBase
    {
        public abstract IToastsView Bind(ToastSkin skin);
        public abstract void Unbind(IToastsView view);
    }
}
