using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.ViewModels;

public class TaskDialogViewModel : ViewModelBase
{
    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private TaskPriority _selectedPriority = TaskPriority.Medium;
    public TaskPriority SelectedPriority
    {
        get => _selectedPriority;
        set => SetProperty(ref _selectedPriority, value);
    }

    private DateTime? _dueDate = DateTime.Today.AddDays(1);
    public DateTime? DueDate
    {
        get => _dueDate;
        set => SetProperty(ref _dueDate, value);
    }

    private Project? _selectedProject;
    public Project? SelectedProject
    {
        get => _selectedProject;
        set => SetProperty(ref _selectedProject, value);
    }

    private Models.TaskStatus _selectedStatus = Models.TaskStatus.Open;
    public Models.TaskStatus SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsEditMode { get; }
    public string DialogTitle => IsEditMode ? "Aufgabe bearbeiten" : "Neue Aufgabe erstellen";
    public string HeaderTitle => IsEditMode ? "Aufgabe bearbeiten" : "Neue Aufgabe anlegen";
    public System.Windows.Visibility StatusVisibility => IsEditMode ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

    public ObservableCollection<Project> AvailableProjects { get; } = new();
    public Array PriorityValues => Enum.GetValues(typeof(TaskPriority));
    public Array StatusValues => Enum.GetValues(typeof(Models.TaskStatus));

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public TaskItem? CreatedTask { get; private set; }
    private readonly TaskItem? _existingTask;

    public TaskDialogViewModel(IEnumerable<Project> projects, Project? preselectedProject = null, TaskItem? existingTask = null)
    {
        foreach (var p in projects)
        {
            AvailableProjects.Add(p);
        }

        _existingTask = existingTask;
        IsEditMode = existingTask != null;

        if (existingTask != null)
        {
            Title = existingTask.Title;
            SelectedPriority = existingTask.Priority;
            DueDate = existingTask.DueDate;
            SelectedStatus = existingTask.Status;
            SelectedProject = AvailableProjects.FirstOrDefault(p => p.Id == existingTask.ProjectId)
                ?? preselectedProject
                ?? AvailableProjects.FirstOrDefault();
        }
        else
        {
            SelectedProject = preselectedProject ?? AvailableProjects.FirstOrDefault();
        }

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(Cancel);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "Bitte geben Sie einen Titel für die Aufgabe an.";
            return;
        }

        if (SelectedProject == null)
        {
            ErrorMessage = "Bitte wählen Sie ein Projekt aus.";
            return;
        }

        CreatedTask = new TaskItem
        {
            Id = _existingTask?.Id ?? 0,
            Title = Title.Trim(),
            ProjectId = SelectedProject.Id,
            Priority = SelectedPriority,
            DueDate = DueDate,
            Status = IsEditMode ? SelectedStatus : Models.TaskStatus.Open
        };

        RequestClose?.Invoke(true);
    }

    private void Cancel()
    {
        RequestClose?.Invoke(false);
    }
}

