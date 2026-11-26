using System.Windows;
using ProjektUndAufgabenManager.ViewModels;

namespace ProjektUndAufgabenManager.Views;

public partial class TaskDialog : Window
{
    public TaskDialog(TaskDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.RequestClose += (result) =>
        {
            DialogResult = result;
            Close();
        };
    }
}

