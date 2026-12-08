using System.Windows.Media;

namespace PinnyNotes.WpfUi.Controls.TitleBar;

internal class CloseButton : BaseTitleBarButton
{
    public CloseButton() : base()
    {
        ToolTip = "Zavřít"; // Modified 2026-12-08: Czech tooltip.
        IconData = Geometry.Parse("M 3,3 L 17,17 M 3,17 L 17,3");
    }
}
