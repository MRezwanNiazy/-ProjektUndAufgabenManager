using System.Windows;
using ProjektUndAufgabenManager.ViewModels;

namespace ProjektUndAufgabenManager.Views;

public partial class CategoryDialog : Window
{
    public CategoryDialog(CategoryDialogViewModel viewModel)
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

