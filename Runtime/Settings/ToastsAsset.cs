using VisualScript.Icons;

namespace VisualScript.Runtime.Toasts
{
    public class ToastsAsset : TAsset<ToastsRepository>
    {
        public override IIcon Icon => new IconToast(ColorTheme.Type.TextLight);

        public override string Name => "Toasts";
    }
}
