using System.Collections.ObjectModel;
using System.Windows.Input;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.ViewModels;

public class ProjectDialogViewModel : ViewModelBase
{
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    private Category? _selectedCategory;
    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsEditMode { get; }
    public string DialogTitle => IsEditMode ? "Projekt bearbeiten" : "Neues Projekt erstellen";
    public string HeaderTitle => IsEditMode ? "Projekt bearbeiten" : "Neues Projekt anlegen";

    public ObservableCollection<Category> AvailableCategories { get; } = new();

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public Project? CreatedProject { get; private set; }
    private readonly Project? _existingProject;

    public ProjectDialogViewModel(IEnumerable<Category> categories, Category? preselectedCategory = null, Project? existingProject = null)
    {
        foreach (var c in categories)
        {
            AvailableCategories.Add(c);
        }

        _existingProject = existingProject;
        IsEditMode = existingProject != null;

        if (existingProject != null)
        {
            Name = existingProject.Name;
            Description = existingProject.Description ?? string.Empty;
            SelectedCategory = AvailableCategories.FirstOrDefault(c => c.Id == existingProject.CategoryId)
                ?? preselectedCategory
                ?? AvailableCategories.FirstOrDefault();
        }
        else
        {
            SelectedCategory = preselectedCategory ?? AvailableCategories.FirstOrDefault();
        }

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(Cancel);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Bitte geben Sie einen Namen für das Projekt an.";
            return;
        }

        if (SelectedCategory == null)
        {
            ErrorMessage = "Bitte wählen Sie eine Kategorie aus.";
            return;
        }

        CreatedProject = new Project
        {
            Id = _existingProject?.Id ?? 0,
            Name = Name.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            CategoryId = SelectedCategory.Id,
            CreatedAt = _existingProject?.CreatedAt ?? DateTime.Now
        };

        RequestClose?.Invoke(true);
    }

    private void Cancel()
    {
        RequestClose?.Invoke(false);
    }
}

