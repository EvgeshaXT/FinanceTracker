using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Models;
using FinanceTracker.Services;

namespace FinanceTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    readonly DatabaseService _db = new();

    [ObservableProperty]
    public partial ObservableCollection<Transaction> Transactions { get; set; } = [];

    [ObservableProperty]
    public partial string NewDate { get; set; } = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

    [ObservableProperty]
    public partial string NewAccount { get; set; } = "";

    [ObservableProperty]
    public partial string NewAmount { get; set; } = "";

    [ObservableProperty]
    public partial string NewDescription { get; set; } = "";

    public MainWindowViewModel() => LoadTransactions();

    void LoadTransactions() => Transactions = new(_db.GetAllTransactions());

    [RelayCommand]
    void AddCard()
    {
        
    }

    [RelayCommand]
    void AddTransaction()
    {
        if (string.IsNullOrWhiteSpace(NewAmount) || string.IsNullOrWhiteSpace(NewAccount)) return;
        if (!decimal.TryParse(NewAmount, out var amount) || !int.TryParse(NewAccount, out var account)) return;

        Transaction? transaction = new()
        {
            AccountId = account,
            Date = NewDate,
            Amount = amount,
            Description = NewDescription
        };

        _db.AddTransaction(transaction);
        LoadTransactions();

        NewAmount = "";
        NewDescription = "";
        NewDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    }

    [RelayCommand]
    void DeleteTransaction(Transaction transaction)
    {
        _db.DeleteTransaction(transaction.Id);
        LoadTransactions();
    }
}