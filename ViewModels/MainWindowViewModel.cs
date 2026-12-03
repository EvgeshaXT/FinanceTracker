using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Models;
using FinanceTracker.Views;
using FinanceTracker.Services;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace FinanceTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    readonly DatabaseService _db;
    public ObservableCollection<CategoriesViewModel> Categories { get; } = [];
    public ObservableCollection<Account> AccountItems { get; } = [];

    [ObservableProperty]
    public partial ObservableCollection<Transaction> Transactions { get; set; } = [];
    
    [ObservableProperty]
    public partial string GeneralBalanceText { get; set; } = "0,00 ₽";

    [ObservableProperty]
    public partial string NewDate { get; set; } = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

    [ObservableProperty]
    public partial Account? SelectedAccountItem { get; set; }

    [ObservableProperty]
    public partial string NewAmount { get; set; } = "";

    [ObservableProperty]
    public partial string NewDescription { get; set; } = "";

    public MainWindowViewModel(DatabaseService databaseService)
    {
        _db = databaseService;
        LoadTransactions();
        LoadAccounts();
    }

    void LoadTransactions() => Transactions = new(_db.GetAllTransactions());

    void LoadAccounts()
    {
        List<Account> accounts = _db.GetAllAccounts();
        int? selectedAccountId = SelectedAccountItem?.Id;

        AccountItems.Clear();
        foreach (Account account in accounts) AccountItems.Add(account);

        SelectedAccountItem = AccountItems.FirstOrDefault(account => account.Id == selectedAccountId)
            ?? AccountItems.FirstOrDefault();

        Categories.Clear();
        foreach (Category category in _db.GetAllCategories()) Categories.Add(new CategoriesViewModel(category, accounts));

        decimal total = accounts.Sum(account => account.Balance);
        GeneralBalanceText = $"{total:N2} ₽";
    }

    [RelayCommand]
    async Task OpenAddAccountOrCategoryDialog(Window owner)
    {
        AddAccountOrCategoryDialog dialog = new();
        await dialog.ShowDialog(owner);
        
        LoadAccounts();
    }

    [RelayCommand]
    void AddTransaction()
    {
        if (SelectedAccountItem is not Account selectedAccount ||
            string.IsNullOrWhiteSpace(NewAmount) ||
            !decimal.TryParse(NewAmount, out var amount)) return;

        Transaction? transaction = new()
        {
            AccountId = selectedAccount.Id,
            Date = NewDate,
            Amount = amount,
            Description = NewDescription
        };

        _db.AddTransaction(transaction);
        LoadTransactions();
        LoadAccounts();

        NewDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        NewAmount = "";
        NewDescription = "";
    }

    [RelayCommand]
    void DeleteTransaction(Transaction transaction)
    {
        _db.DeleteTransaction(transaction.Id);
        LoadTransactions();
        LoadAccounts();
    }
}