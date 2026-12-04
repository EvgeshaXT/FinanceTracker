using Avalonia.Controls;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Views;

public partial class AboutDialog : Window
{
    public AboutDialog()
    {
        InitializeComponent();
        DataContext = new AboutDialogViewModel();
    }
}