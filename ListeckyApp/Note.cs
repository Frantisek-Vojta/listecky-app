using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ListeckyApp;

public sealed class Note : INotifyPropertyChanged
{
    private string _text = "";
    private string _color = "#FFFFD76A";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text
    {
        get => _text;
        set { if (_text == value) return; _text = value; OnPropertyChanged(); }
    }
    public string Color
    {
        get => _color;
        set { if (_color == value) return; _color = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
