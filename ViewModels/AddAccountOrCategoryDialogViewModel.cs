using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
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
    public partial Category? SelectedCategoryItem { get; set; }

    [ObservableProperty]
    public partial string AccountName { get; set; } = "";

    [ObservableProperty]
    public partial string Balance { get; set; } = "";

    public ObservableCollection<Category> CategoryItems { get; } = [];

    public AddAccountOrCategoryDialogViewModel()
    {
        LoadCategories();
        SelectedCategoryItem = CategoryItems.FirstOrDefault();
    }

    void LoadCategories()
    {
        CategoryItems.Clear();
        foreach (Category category in _db.GetAllCategories()) CategoryItems.Add(category);
    }

    partial void OnSelectedItemTypeChanged(string? oldValue, string? newValue)
    {
        OnPropertyChanged(nameof(IsAccountSelected));
        OnPropertyChanged(nameof(IsCategorySelected));
    }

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
            LoadCategories();

            CategoryName = "";
        }
        else if (IsAccountSelected)
        {
            if (SelectedCategoryItem is not Category selectedCategory ||
                string.IsNullOrWhiteSpace(AccountName) ||
                !decimal.TryParse(Balance, out var balance)) return;

            Account? account = new()
            {
                CategoryId = selectedCategory.Id,
                Name = AccountName,
                Balance = balance
            };

            List<Account>? accounts = _db.GetAllAccounts();
            if (accounts.Any(a => string.Equals(a.Name, AccountName))) return;

            _db.AddAccount(account);

            AccountName = "";
            Balance = "";
        }
        else throw new Exception();
    }

    [RelayCommand]
    static void Cancel(Window window) => window.Close();
}