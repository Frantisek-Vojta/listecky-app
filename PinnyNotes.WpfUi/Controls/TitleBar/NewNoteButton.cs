using System.Windows.Media;

namespace PinnyNotes.WpfUi.Controls.TitleBar;

internal class NewNoteButton : BaseTitleBarButton
{
    public NewNoteButton() : base()
    {
        ToolTip = "Nový lísteček"; // Modified 2026-12-08: Czech tooltip.
        IconData = Geometry.Parse("M 10,2 v 16 M 2,10 h 16");
    }
}
