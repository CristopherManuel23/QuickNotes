using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickNotes.Models;
using QuickNotes.Services;

namespace QuickNotes.ViewModels;

public partial class NotesViewModel : ObservableObject
{
    private readonly INoteService _noteService;

    public NotesViewModel(INoteService noteService)
    {
        _noteService = noteService;
        _ = LoadNotes();
    }

    // ===== Campos + propiedades (sin [ObservableProperty]) =====
    private ObservableCollection<Note> _notes = new();
    public ObservableCollection<Note> Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                _ = Filter(value);
        }
    }

    private bool _isEditorOpen;
    public bool IsEditorOpen
    {
        get => _isEditorOpen;
        set => SetProperty(ref _isEditorOpen, value);
    }

    private Note? _editingNote;
    public Note? EditingNote
    {
        get => _editingNote;
        set => SetProperty(ref _editingNote, value);
    }

    private string _titleInput = string.Empty;
    public string TitleInput
    {
        get => _titleInput;
        set => SetProperty(ref _titleInput, value);
    }

    private string? _contentInput;
    public string? ContentInput
    {
        get => _contentInput;
        set => SetProperty(ref _contentInput, value);
    }

    private bool _isPinnedInput;
    public bool IsPinnedInput
    {
        get => _isPinnedInput;
        set => SetProperty(ref _isPinnedInput, value);
    }

    private bool _isEditingExisting;
    public bool IsEditingExisting
    {
        get => _isEditingExisting;
        set => SetProperty(ref _isEditingExisting, value);
    }

    private string _editorTitle = "Nueva nota";
    public string EditorTitle
    {
        get => _editorTitle;
        set => SetProperty(ref _editorTitle, value);
    }

    // ===== Carga y filtro =====
    [RelayCommand]
    public async Task LoadNotes()
    {
        var all = await _noteService.GetAllAsync();
        Notes.Clear();
        foreach (var n in all) Notes.Add(n);
    }

    private async Task Filter(string query)
    {
        var data = await _noteService.GetAllAsync(query);
        Notes.Clear();
        foreach (var n in data) Notes.Add(n);
    }

    // ===== Editor inline =====
    [RelayCommand]
    public void AddNote() => OpenEditor(null);

    [RelayCommand]
    public void EditNote(Note? note)
    {
        if (note is null) return;
        OpenEditor(note);
    }

    private void OpenEditor(Note? note)
    {
        EditingNote = note;
        TitleInput = note?.Title ?? string.Empty;
        ContentInput = note?.Content;
        IsPinnedInput = note?.IsPinned ?? false;
        IsEditingExisting = note is not null;
        EditorTitle = IsEditingExisting ? "Editar nota" : "Nueva nota";
        IsEditorOpen = true;
    }

    [RelayCommand]
    public void CancelEdit()
    {
        IsEditorOpen = false;
        EditingNote = null;
        TitleInput = string.Empty;
        ContentInput = string.Empty;
        IsPinnedInput = false;
        IsEditingExisting = false;
        EditorTitle = "Nueva nota";
    }

    [RelayCommand]
    public async Task SaveEdit()
    {
        if (string.IsNullOrWhiteSpace(TitleInput))
        {
            await Shell.Current.DisplayAlert("Campos", "El título es requerido.", "OK");
            return;
        }

        if (EditingNote is null)
        {
            await _noteService.AddAsync(new Note
            {
                Title = TitleInput.Trim(),
                Content = ContentInput,
                IsPinned = IsPinnedInput
            });
        }
        else
        {
            EditingNote.Title = TitleInput.Trim();
            EditingNote.Content = ContentInput;
            EditingNote.IsPinned = IsPinnedInput;
            await _noteService.UpdateAsync(EditingNote);
        }

        CancelEdit();
        await LoadNotes();
    }

    [RelayCommand]
    public async Task DeleteNote(Note? note)
    {
        if (note is null) return;
        await _noteService.DeleteAsync(note.Id);
        await LoadNotes();
    }
}
