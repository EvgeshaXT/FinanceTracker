using System;
using System.Collections.ObjectModel;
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
    readonly DatabaseService _db = new();

    [ObservableProperty]
    public partial ObservableCollection<Transaction> Transactions { get; set; } = [];

    [ObservableProperty]
    public partial string NewAccountId { get; set; } = "";

    [ObservableProperty]
    public partial string NewDate { get; set; } = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

    [ObservableProperty]
    public partial string NewAmount { get; set; } = "";

    [ObservableProperty]
    public partial string NewDescription { get; set; } = "";

    public MainWindowViewModel() => LoadTransactions();

    void LoadTransactions() => Transactions = new(_db.GetAllTransactions());

    [RelayCommand]
    async Task OpenAddAccountOrCategoryDialog(Window owner)
    {
        AddAccountOrCategoryDialog dialog = new();
        await dialog.ShowDialog(owner);
    }

    [RelayCommand]
    void AddTransaction()
    {
        if (string.IsNullOrWhiteSpace(NewAmount) || string.IsNullOrWhiteSpace(NewAccountId)) return;
        if (!decimal.TryParse(NewAmount, out var amount) || !int.TryParse(NewAccountId, out var account)) return;

        Transaction? transaction = new()
        {
            AccountId = account,
            Date = NewDate,
            Amount = amount,
            Description = NewDescription
        };

        _db.AddTransaction(transaction);
        LoadTransactions();

        NewDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        NewAmount = "";
        NewDescription = "";
    }

    [RelayCommand]
    void DeleteTransaction(Transaction transaction)
    {
        _db.DeleteTransaction(transaction.Id);
        LoadTransactions();
    }
}