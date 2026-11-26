using System.Windows;
using ProjektUndAufgabenManager.ViewModels;

namespace ProjektUndAufgabenManager.Views;

public partial class ProjectDialog : Window
{
    public ProjectDialog(ProjectDialogViewModel viewModel)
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

