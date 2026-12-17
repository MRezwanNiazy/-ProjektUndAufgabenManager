using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ProjektUndAufgabenManager.Data;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    // ==========================================
    // ObservableCollections für UI-Data-Binding
    // ==========================================
    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Project> Projects { get; } = new();
    public ObservableCollection<Project> FilteredProjects { get; } = new();
    public ObservableCollection<TaskItem> Tasks { get; } = new();
    public ObservableCollection<TaskItem> FilteredTasks { get; } = new();

    // ==========================================
    // Selektierte Elemente
    // ==========================================
    private Category? _selectedCategory;
    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                ApplyProjectFilter();
            }
        }
    }

    private Project? _selectedProject;
    public Project? SelectedProject
    {
        get => _selectedProject;
        set
        {
            if (SetProperty(ref _selectedProject, value))
            {
                if (value != null && _showAllProjectsTasks)
                {
                    _showAllProjectsTasks = false;
                    OnPropertyChanged(nameof(ShowAllProjectsTasks));
                }
                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
        }
    }

    private TaskItem? _selectedTask;
    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    // ==========================================
    // Suchbegriff & Filter
    // ==========================================
    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            if (SetProperty(ref _searchQuery, value))
            {
                ApplyTaskFilter();
            }
        }
    }

    public IReadOnlyList<string> PriorityFilterOptions { get; } =
    [
        "Alle Prioritäten",
        "Hoch",
        "Mittel",
        "Niedrig"
    ];

    private string _selectedPriorityFilter = "Alle Prioritäten";
    public string SelectedPriorityFilter
    {
        get => _selectedPriorityFilter;
        set
        {
            if (SetProperty(ref _selectedPriorityFilter, value))
            {
                ApplyTaskFilter();
            }
        }
    }

    public IReadOnlyList<string> StatusFilterOptions { get; } =
    [
        "Alle Status",
        "Offen",
        "In Bearbeitung",
        "Erledigt"
    ];

    private string _selectedStatusFilter = "Alle Status";
    public string SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            if (SetProperty(ref _selectedStatusFilter, value))
            {
                ApplyTaskFilter();
            }
        }
    }

    public IReadOnlyList<string> DueDateFilterOptions { get; } =
    [
        "Alle Fristen",
        "Überfällig",
        "Heute",
        "Diese Woche",
        "Ohne Datum"
    ];

    private string _selectedDueDateFilter = "Alle Fristen";
    public string SelectedDueDateFilter
    {
        get => _selectedDueDateFilter;
        set
        {
            if (SetProperty(ref _selectedDueDateFilter, value))
            {
                ApplyTaskFilter();
            }
        }
    }

    public IReadOnlyList<string> SortOptions { get; } =
    [
        "Fälligkeit (aufsteigend)",
        "Fälligkeit (absteigend)",
        "Priorität (hoch → niedrig)",
        "Titel (A–Z)",
        "Status"
    ];

    private string _selectedSortOption = "Fälligkeit (aufsteigend)";
    public string SelectedSortOption
    {
        get => _selectedSortOption;
        set
        {
            if (SetProperty(ref _selectedSortOption, value))
            {
                ApplyTaskFilter();
            }
        }
    }

    private bool _showAllProjectsTasks;
    public bool ShowAllProjectsTasks
    {
        get => _showAllProjectsTasks;
        set
        {
            if (SetProperty(ref _showAllProjectsTasks, value))
            {
                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
        }
    }

    // ==========================================
    // Dashboard Kennzahlen
    // ==========================================
    private int _totalTasksCount;
    public int TotalTasksCount
    {
        get => _totalTasksCount;
        set => SetProperty(ref _totalTasksCount, value);
    }

    private int _completedTasksCount;
    public int CompletedTasksCount
    {
        get => _completedTasksCount;
        set => SetProperty(ref _completedTasksCount, value);
    }

    private int _openTasksCount;
    public int OpenTasksCount
    {
        get => _openTasksCount;
        set => SetProperty(ref _openTasksCount, value);
    }

    private int _overdueTasksCount;
    public int OverdueTasksCount
    {
        get => _overdueTasksCount;
        set => SetProperty(ref _overdueTasksCount, value);
    }

    private double _overallProgress;
    public double OverallProgress
    {
        get => _overallProgress;
        set => SetProperty(ref _overallProgress, value);
    }

    // ==========================================
    // Commands
    // ==========================================
    public ICommand LoadDataCommand { get; }
    public ICommand AddCategoryCommand { get; }
    public ICommand EditCategoryCommand { get; }
    public ICommand DeleteCategoryCommand { get; }
    public ICommand ClearCategorySelectionCommand { get; }
    public ICommand AddProjectCommand { get; }
    public ICommand EditProjectCommand { get; }
    public ICommand DeleteProjectCommand { get; }
    public ICommand AddTaskCommand { get; }
    public ICommand EditTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand ToggleTaskStatusCommand { get; }
    public ICommand ResetFiltersCommand { get; }
    public ICommand ShowDueOverviewCommand { get; }

    public MainViewModel()
    {
        LoadDataCommand = new RelayCommand(LoadData);
        AddCategoryCommand = new RelayCommand(AddCategory);
        EditCategoryCommand = new RelayCommand(EditCategory, () => SelectedCategory != null);
        DeleteCategoryCommand = new RelayCommand(DeleteCategory, () => SelectedCategory != null);
        ClearCategorySelectionCommand = new RelayCommand(() => SelectedCategory = null, () => SelectedCategory != null);
        AddProjectCommand = new RelayCommand(AddProject);
        EditProjectCommand = new RelayCommand(EditProject, () => SelectedProject != null);
        DeleteProjectCommand = new RelayCommand(DeleteProject, () => SelectedProject != null);
        AddTaskCommand = new RelayCommand(AddTask, () => SelectedProject != null);
        EditTaskCommand = new RelayCommand(EditTask, () => SelectedTask != null);
        DeleteTaskCommand = new RelayCommand(DeleteTask, () => SelectedTask != null);
        ToggleTaskStatusCommand = new RelayCommand(ToggleTaskStatus, param => (param as TaskItem ?? SelectedTask) != null);
        ResetFiltersCommand = new RelayCommand(ResetFilters);
        ShowDueOverviewCommand = new RelayCommand(ShowDueOverview);

        // Daten beim Start laden
        LoadData();
    }

    public void LoadData()
    {
        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            var categories = db.Categories.OrderBy(c => c.Name).ToList();
            var projects = db.Projects.Include(p => p.Tasks).Include(p => p.Category).OrderByDescending(p => p.CreatedAt).ToList();
            var tasks = db.Tasks.Include(t => t.Project).ToList();

            Categories.Clear();
            foreach (var c in categories) Categories.Add(c);

            Projects.Clear();
            foreach (var p in projects) Projects.Add(p);

            Tasks.Clear();
            foreach (var t in tasks) Tasks.Add(t);

            ApplyProjectFilter();
            ApplyTaskFilter();
            UpdateDashboardMetrics();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Laden der Datenbank: {ex.Message}", "Datenbankfehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyProjectFilter()
    {
        FilteredProjects.Clear();
        var query = Projects.AsEnumerable();

        if (SelectedCategory != null)
        {
            query = query.Where(p => p.CategoryId == SelectedCategory.Id);
        }

        foreach (var p in query)
        {
            FilteredProjects.Add(p);
        }

        // Falls das ausgewählte Projekt nicht mehr in der gefilterten Liste ist:
        if (SelectedProject != null && !FilteredProjects.Contains(SelectedProject))
        {
            SelectedProject = FilteredProjects.FirstOrDefault();
        }
        else if (SelectedProject == null)
        {
            SelectedProject = FilteredProjects.FirstOrDefault();
        }
    }

    private void ApplyTaskFilter()
    {
        FilteredTasks.Clear();

        if (!ShowAllProjectsTasks && SelectedProject == null)
        {
            return;
        }

        var query = ShowAllProjectsTasks
            ? Tasks.AsEnumerable()
            : Tasks.Where(t => t.ProjectId == SelectedProject!.Id);

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            query = query.Where(t =>
                t.Title.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                (ShowAllProjectsTasks && t.Project != null && t.Project.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)));
        }

        query = SelectedPriorityFilter switch
        {
            "Hoch" => query.Where(t => t.Priority == TaskPriority.High),
            "Mittel" => query.Where(t => t.Priority == TaskPriority.Medium),
            "Niedrig" => query.Where(t => t.Priority == TaskPriority.Low),
            _ => query
        };

        query = SelectedStatusFilter switch
        {
            "Offen" => query.Where(t => t.Status == Models.TaskStatus.Open),
            "In Bearbeitung" => query.Where(t => t.Status == Models.TaskStatus.InProgress),
            "Erledigt" => query.Where(t => t.Status == Models.TaskStatus.Done),
            _ => query
        };

        var today = DateTime.Today;
        query = SelectedDueDateFilter switch
        {
            "Überfällig" => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date < today && t.Status != Models.TaskStatus.Done),
            "Heute" => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date == today),
            "Diese Woche" => query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date >= today && t.DueDate.Value.Date <= today.AddDays(7)),
            "Ohne Datum" => query.Where(t => !t.DueDate.HasValue),
            _ => query
        };

        IOrderedEnumerable<TaskItem> sorted = SelectedSortOption switch
        {
            "Fälligkeit (absteigend)" => query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
            "Priorität (hoch → niedrig)" => query.OrderByDescending(t => (int)t.Priority).ThenBy(t => t.DueDate ?? DateTime.MaxValue),
            "Titel (A–Z)" => query.OrderBy(t => t.Title, StringComparer.OrdinalIgnoreCase),
            "Status" => query.OrderBy(t => (int)t.Status).ThenBy(t => t.DueDate ?? DateTime.MaxValue),
            _ => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ThenByDescending(t => (int)t.Priority)
        };

        foreach (var task in sorted)
        {
            FilteredTasks.Add(task);
        }
    }

    private void ResetFilters()
    {
        _searchQuery = string.Empty;
        _selectedPriorityFilter = "Alle Prioritäten";
        _selectedStatusFilter = "Alle Status";
        _selectedDueDateFilter = "Alle Fristen";
        _selectedSortOption = "Fälligkeit (aufsteigend)";
        _showAllProjectsTasks = false;

        OnPropertyChanged(nameof(SearchQuery));
        OnPropertyChanged(nameof(SelectedPriorityFilter));
        OnPropertyChanged(nameof(SelectedStatusFilter));
        OnPropertyChanged(nameof(SelectedDueDateFilter));
        OnPropertyChanged(nameof(SelectedSortOption));
        OnPropertyChanged(nameof(ShowAllProjectsTasks));

        ApplyTaskFilter();
        UpdateDashboardMetrics();
    }

    private void ShowDueOverview(object? parameter)
    {
        var targetFilter = (parameter as string) switch
        {
            "Heute" => "Heute",
            "Diese Woche" => "Diese Woche",
            "Überfällig" => "Überfällig",
            _ => "Alle Fristen"
        };

        _showAllProjectsTasks = true;
        _selectedDueDateFilter = targetFilter;
        _selectedSortOption = "Fälligkeit (aufsteigend)";

        OnPropertyChanged(nameof(ShowAllProjectsTasks));
        OnPropertyChanged(nameof(SelectedDueDateFilter));
        OnPropertyChanged(nameof(SelectedSortOption));

        ApplyTaskFilter();
        UpdateDashboardMetrics();
    }

    public void UpdateDashboardMetrics()
    {
        var projectTasks = ShowAllProjectsTasks
            ? Tasks.ToList()
            : (SelectedProject != null
                ? Tasks.Where(t => t.ProjectId == SelectedProject.Id).ToList()
                : new List<TaskItem>());

        TotalTasksCount = projectTasks.Count;
        CompletedTasksCount = projectTasks.Count(t => t.Status == Models.TaskStatus.Done);
        OpenTasksCount = projectTasks.Count(t => t.Status != Models.TaskStatus.Done);
        OverdueTasksCount = projectTasks.Count(t => t.DueDate.HasValue && t.DueDate.Value.Date < DateTime.Today && t.Status != Models.TaskStatus.Done);

        // Fortschritt des ausgewählten Projekts: (erledigte Aufgaben / alle Aufgaben des Projekts) * 100
        OverallProgress = TotalTasksCount == 0
            ? 0.0
            : Math.Round(((double)CompletedTasksCount / TotalTasksCount) * 100, 1);
    }

    private void AddCategory()
    {
        var dialogVm = new CategoryDialogViewModel();
        var dialog = new Views.CategoryDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedCategory != null)
        {
            var cat = dialogVm.CreatedCategory;
            if (Categories.Any(c => c.Name.Equals(cat.Name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Die Kategorie '{cat.Name}' existiert bereits.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                using var db = new AppDbContext();
                db.Categories.Add(cat);
                db.SaveChanges();

                Categories.Add(cat);
                SelectedCategory = cat;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern der Kategorie: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void EditCategory()
    {
        if (SelectedCategory == null) return;

        var targetCategory = SelectedCategory;
        var dialogVm = new CategoryDialogViewModel(targetCategory);
        var dialog = new Views.CategoryDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedCategory != null)
        {
            var updated = dialogVm.CreatedCategory;
            if (Categories.Any(c => c.Id != targetCategory.Id && c.Name.Equals(updated.Name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Die Kategorie '{updated.Name}' existiert bereits.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                using var db = new AppDbContext();
                var cat = db.Categories.Find(targetCategory.Id);
                if (cat == null) return;

                cat.Name = updated.Name;
                db.SaveChanges();

                targetCategory.Name = updated.Name;
                targetCategory.NotifyUpdated();

                foreach (var project in Projects.Where(p => p.CategoryId == targetCategory.Id))
                {
                    if (project.Category != null)
                    {
                        project.Category.Name = updated.Name;
                    }
                    project.NotifyUpdated();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren der Kategorie: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void DeleteCategory()
    {
        if (SelectedCategory == null) return;

        var targetCategory = SelectedCategory;

        try
        {
            using var db = new AppDbContext();
            // Prüfen ob Projekte zugeordnet sind (Löschregel: Restrict)
            bool hasProjects = db.Projects.Any(p => p.CategoryId == targetCategory.Id);
            if (hasProjects)
            {
                MessageBox.Show("Die Kategorie kann nicht gelöscht werden, da ihr noch Projekte zugeordnet sind.", "Validierung", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Möchten Sie die Kategorie '{targetCategory.Name}' wirklich löschen?", "Kategorie löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            var cat = db.Categories.Find(targetCategory.Id);
            if (cat != null)
            {
                db.Categories.Remove(cat);
                db.SaveChanges();
                Categories.Remove(targetCategory);
                SelectedCategory = null;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Löschen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddProject()
    {
        if (!Categories.Any())
        {
            MessageBox.Show("Bitte legen Sie zuerst mindestens eine Kategorie an.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialogVm = new ProjectDialogViewModel(Categories, SelectedCategory);
        var dialog = new Views.ProjectDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedProject != null)
        {
            try
            {
                using var db = new AppDbContext();
                var proj = dialogVm.CreatedProject;
                db.Projects.Add(proj);
                db.SaveChanges();

                proj.Category = Categories.FirstOrDefault(c => c.Id == proj.CategoryId);
                Projects.Insert(0, proj);
                ApplyProjectFilter();
                SelectedProject = proj;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern des Projekts: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void EditProject()
    {
        if (SelectedProject == null) return;

        var targetProject = SelectedProject;
        var dialogVm = new ProjectDialogViewModel(Categories, SelectedCategory, targetProject);
        var dialog = new Views.ProjectDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedProject != null)
        {
            try
            {
                using var db = new AppDbContext();
                var proj = db.Projects.Find(targetProject.Id);
                if (proj == null) return;

                var updated = dialogVm.CreatedProject;
                proj.Name = updated.Name;
                proj.Description = updated.Description;
                proj.CategoryId = updated.CategoryId;
                db.SaveChanges();

                targetProject.Name = updated.Name;
                targetProject.Description = updated.Description;
                targetProject.CategoryId = updated.CategoryId;
                targetProject.Category = Categories.FirstOrDefault(c => c.Id == updated.CategoryId);
                targetProject.NotifyUpdated();

                ApplyProjectFilter();
                if (FilteredProjects.Contains(targetProject))
                {
                    SelectedProject = targetProject;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren des Projekts: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void DeleteProject()
    {
        if (SelectedProject == null) return;

        var result = MessageBox.Show($"Möchten Sie das Projekt '{SelectedProject.Name}' und alle zugehörigen Aufgaben wirklich löschen?", "Projekt löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes) return;

        try
        {
            using var db = new AppDbContext();
            var proj = db.Projects.Include(p => p.Tasks).FirstOrDefault(p => p.Id == SelectedProject.Id);
            if (proj != null)
            {
                db.Projects.Remove(proj); // Kaskadierendes Löschen via EF Core
                db.SaveChanges();

                Projects.Remove(SelectedProject);
                ApplyProjectFilter();
                LoadData();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Löschen des Projekts: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddTask()
    {
        if (SelectedProject == null && !Projects.Any())
        {
            MessageBox.Show("Bitte erstellen oder wählen Sie zuerst ein Projekt aus.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialogVm = new TaskDialogViewModel(Projects, SelectedProject);
        var dialog = new Views.TaskDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedTask != null)
        {
            try
            {
                using var db = new AppDbContext();
                var task = dialogVm.CreatedTask;
                db.Tasks.Add(task);
                db.SaveChanges();

                // Lade Projekt-Referenz für die Ansicht
                task.Project = Projects.FirstOrDefault(p => p.Id == task.ProjectId);
                Tasks.Add(task);

                // Projekt-Task-Liste aktualisieren
                if (task.Project != null)
                {
                    task.Project.Tasks.Add(task);
                    task.Project.NotifyProgressChanged();
                }

                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern der Aufgabe: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void EditTask()
    {
        if (SelectedTask == null) return;

        var targetTask = SelectedTask;
        var dialogVm = new TaskDialogViewModel(Projects, SelectedProject, targetTask);
        var dialog = new Views.TaskDialog(dialogVm)
        {
            Owner = Application.Current?.MainWindow
        };

        if (dialog.ShowDialog() == true && dialogVm.CreatedTask != null)
        {
            try
            {
                using var db = new AppDbContext();
                var task = db.Tasks.Find(targetTask.Id);
                if (task == null) return;

                var updated = dialogVm.CreatedTask;
                var oldProjectId = targetTask.ProjectId;
                var oldProject = targetTask.Project ?? Projects.FirstOrDefault(p => p.Id == oldProjectId);

                task.Title = updated.Title;
                task.ProjectId = updated.ProjectId;
                task.Priority = updated.Priority;
                task.DueDate = updated.DueDate;
                task.Status = updated.Status;
                db.SaveChanges();

                targetTask.Title = updated.Title;
                targetTask.ProjectId = updated.ProjectId;
                targetTask.Priority = updated.Priority;
                targetTask.DueDate = updated.DueDate;
                targetTask.Status = updated.Status;

                var newProject = Projects.FirstOrDefault(p => p.Id == updated.ProjectId);
                targetTask.Project = newProject;
                targetTask.NotifyUpdated();

                if (oldProjectId != updated.ProjectId)
                {
                    oldProject?.Tasks.Remove(targetTask);
                    if (newProject != null && !newProject.Tasks.Contains(targetTask))
                    {
                        newProject.Tasks.Add(targetTask);
                    }
                    oldProject?.NotifyProgressChanged();
                }

                newProject?.NotifyProgressChanged();
                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren der Aufgabe: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void DeleteTask()
    {
        if (SelectedTask == null) return;

        try
        {
            using var db = new AppDbContext();
            var task = db.Tasks.Find(SelectedTask.Id);
            if (task != null)
            {
                var project = SelectedTask.Project ?? Projects.FirstOrDefault(p => p.Id == SelectedTask.ProjectId);
                db.Tasks.Remove(task);
                db.SaveChanges();
                Tasks.Remove(SelectedTask);
                if (project != null)
                {
                    project.Tasks.Remove(SelectedTask);
                    project.NotifyProgressChanged();
                }
                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Löschen der Aufgabe: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ToggleTaskStatus(object? parameter)
    {
        var targetTask = parameter as TaskItem ?? SelectedTask;
        if (targetTask == null) return;

        try
        {
            using var db = new AppDbContext();
            var task = db.Tasks.Find(targetTask.Id);
            if (task != null)
            {
                task.Status = task.Status == Models.TaskStatus.Done
                    ? Models.TaskStatus.Open
                    : Models.TaskStatus.Done;

                db.SaveChanges();
                targetTask.Status = task.Status;
                var project = targetTask.Project ?? Projects.FirstOrDefault(p => p.Id == targetTask.ProjectId);
                project?.NotifyProgressChanged();
                ApplyTaskFilter();
                UpdateDashboardMetrics();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Fehler beim Aktualisieren: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
