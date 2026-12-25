using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PopupNotePC;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<NoteItem> _notes = [];
    private NoteItem? _editingNote;

    public MainWindow()
    {
        InitializeComponent();
        NotesItemsControl.ItemsSource = _notes;
        LoadNotes();
    }

    private void LoadNotes()
    {
        _notes.Clear();
        foreach (var note in NoteStore.Load())
            _notes.Add(note);

        UpdateEmptyState();
    }

    private void UpdateEmptyState()
    {
        EmptyStateText.Visibility = _notes.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void OpenEditor(NoteItem? note)
    {
        _editingNote = note;
        NoteTextBox.Text = note?.Content ?? string.Empty;
        DeleteButton.Visibility = note is null ? Visibility.Collapsed : Visibility.Visible;
        HeaderTitleText.Text = note is null ? "New Note" : "Edit Note";

        ListViewPanel.Visibility = Visibility.Collapsed;
        NewNoteButton.Visibility = Visibility.Collapsed;
        EditorViewPanel.Visibility = Visibility.Visible;

        NoteTextBox.Focus();
        NoteTextBox.CaretIndex = NoteTextBox.Text.Length;
    }

    private void CloseEditor()
    {
        _editingNote = null;
        EditorViewPanel.Visibility = Visibility.Collapsed;
        ListViewPanel.Visibility = Visibility.Visible;
        NewNoteButton.Visibility = Visibility.Visible;
        HeaderTitleText.Text = "PopupNote";
    }

    private void SaveCurrentNote()
    {
        var text = NoteTextBox.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            CloseEditor();
            return;
        }

        if (_editingNote is null)
        {
            var created = new NoteItem
            {
                Content = text,
                UpdatedAt = DateTime.Now
            };
            _notes.Insert(0, created);
        }
        else
        {
            _editingNote.Content = text;
            _editingNote.UpdatedAt = DateTime.Now;

            var sorted = _notes.OrderByDescending(n => n.UpdatedAt).ToList();
            _notes.Clear();
            foreach (var item in sorted)
                _notes.Add(item);
        }

        NoteStore.Save(_notes);
        UpdateEmptyState();
        CloseEditor();
    }

    private void NewNoteButton_Click(object sender, RoutedEventArgs e)
    {
        OpenEditor(null);
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void NoteCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: NoteItem note })
            OpenEditor(note);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SaveCurrentNote();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        CloseEditor();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_editingNote is not null)
        {
            _notes.Remove(_editingNote);
            NoteStore.Save(_notes);
            UpdateEmptyState();
        }
        CloseEditor();
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (EditorViewPanel.Visibility == Visibility.Visible)
        {
            if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SaveCurrentNote();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                CloseEditor();
                e.Handled = true;
            }
        }
        else if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
        {
            OpenEditor(null);
            e.Handled = true;
        }
    }
}
