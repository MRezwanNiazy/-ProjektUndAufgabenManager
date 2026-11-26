using System.Windows.Input;
using ProjektUndAufgabenManager.Models;

namespace ProjektUndAufgabenManager.ViewModels;

public class CategoryDialogViewModel : ViewModelBase
{
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action<bool>? RequestClose;

    public Category? CreatedCategory { get; private set; }

    public CategoryDialogViewModel()
    {
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(Cancel);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Bitte geben Sie einen Namen für die Kategorie an.";
            return;
        }

        CreatedCategory = new Category
        {
            Name = Name.Trim()
        };

        RequestClose?.Invoke(true);
    }

    private void Cancel()
    {
        RequestClose?.Invoke(false);
    }
}

