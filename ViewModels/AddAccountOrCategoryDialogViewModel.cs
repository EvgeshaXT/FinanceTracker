using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels;

public partial class AddAccountOrCategoryDialogViewModel : ViewModelBase
{
    readonly DatabaseService _db = new();
    
    public ObservableCollection<string> ItemTypes { get; } = ["Счёт", "Категория"];

    [ObservableProperty]
    public partial string? SelectedItemType { get; set; } = "Счёт";

    public bool IsAccountSelected => SelectedItemType == "Счёт";
    public bool IsCategorySelected => SelectedItemType == "Категория";

    [ObservableProperty]
    public partial string CategoryName { get; set; } = "";

    [ObservableProperty]
    public partial string Category { get; set; } = "";

    [ObservableProperty]
    public partial string AccountName { get; set; } = "";

    [ObservableProperty]
    public partial string Balance { get; set; } = "";

    public AddAccountOrCategoryDialogViewModel() { }

    [RelayCommand]
    void AddAccountOrCategory()
    {
        if (IsCategorySelected)
        {
            if (string.IsNullOrWhiteSpace(CategoryName)) return;

            Category? category = new() { Name = CategoryName };

            List<Category>? categories = _db.GetAllCategories();
            if (categories.Any(c => string.Equals(c.Name, CategoryName))) return;

            _db.AddCategory(category);

            CategoryName = "";
        }
        else if (IsAccountSelected)
        {
            if (!int.TryParse(Category, out var categoryId) ||
                string.IsNullOrWhiteSpace(AccountName) ||
                !decimal.TryParse(Balance, out var balance)) return;

            Account? account = new()
            {
                CategoryId = categoryId,
                Name = AccountName,
                Balance = balance
            };

            List<Account>? accounts = _db.GetAllAccounts();
            if (accounts.Any(a => string.Equals(a.Name, AccountName))) return;

            _db.AddAccount(account);

            Category = "";
            AccountName = "";
            Balance = "";
        }
        else throw new Exception();
    }

    partial void OnSelectedItemTypeChanged(string? oldValue, string? newValue)
    {
        OnPropertyChanged(nameof(IsAccountSelected));
        OnPropertyChanged(nameof(IsCategorySelected));
    }
}