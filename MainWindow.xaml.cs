using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace ListeckyApp;

public partial class MainWindow : Window
{
    private static readonly string[] Colors =
        ["#FFFFD76A", "#FFF3B5D5", "#FFCDE4A7", "#FFBBDCF1", "#FFDCC9F0", "#FFF6C58F"];
    private readonly ObservableCollection<Note> _notes = [];
    private readonly string _savePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ListeckyApp", "notes.json");

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            if (File.Exists(_savePath))
            {
                var loaded = JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(_savePath));
                if (loaded is not null) foreach (var note in loaded) AddToCollection(note);
            }
        }
        catch (Exception ex) { MessageBox.Show($"Poznámky se nepodařilo načíst.\n{ex.Message}", "Lístky"); }
        NotesList.ItemsSource = _notes;
        UpdateCount();
    }

    private void AddToCollection(Note note)
    {
        note.PropertyChanged += (_, _) => SaveNotes();
        _notes.Add(note);
    }

    private void AddNote_Click(object sender, RoutedEventArgs e)
    {
        AddToCollection(new Note { Color = Colors[_notes.Count % Colors.Length] });
        SaveNotes();
        UpdateCount();
    }

    private void DeleteNote_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not Note note) return;
        _notes.Remove(note);
        SaveNotes();
        UpdateCount();
    }

    private void ChangeColor_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not Note note) return;
        var index = Array.IndexOf(Colors, note.Color);
        note.Color = Colors[(index + 1 + Colors.Length) % Colors.Length];
    }

    private void SaveNotes()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_savePath)!);
            File.WriteAllText(_savePath, JsonSerializer.Serialize(_notes));
        }
        catch (Exception ex) { MessageBox.Show($"Poznámky se nepodařilo uložit.\n{ex.Message}", "Lístky"); }
    }

    private void UpdateCount() => NoteCount.Text = $"{_notes.Count} lístků";
}
