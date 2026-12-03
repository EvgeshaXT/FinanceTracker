using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FinanceTracker.Views;

public partial class ConfirmDeleteDialog : Window
{
    public ConfirmDeleteDialog() => InitializeComponent();
    public ConfirmDeleteDialog(string message) : this() => DeleteMessage.Text = message;

    void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
    void Confirm_Click(object? sender, RoutedEventArgs e) => Close(true);
}