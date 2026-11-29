using Avalonia.Controls;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views;

public partial class AddAccountOrCategoryDialog : Window
{
    public AddAccountOrCategoryDialog()
    {
        InitializeComponent();
        DataContext = new AddAccountOrCategoryDialogViewModel();
    }
}