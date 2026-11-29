using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels;

public partial class AddAccountOrCategoryDialogViewModel : ViewModelBase
{
    public ObservableCollection<string> ItemTypes { get; } = ["Счёт", "Категория"];

    [ObservableProperty]
    public partial string? SelectedItemType { get; set; }
    
    public AddAccountOrCategoryDialogViewModel() { }

    partial void OnSelectedItemTypeChanged(string? oldValue, string? newValue)
    {
        if (newValue == "Категория")
        {
            
        }
    }
}