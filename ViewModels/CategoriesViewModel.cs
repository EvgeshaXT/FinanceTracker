using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FinanceTracker.Models;

namespace FinanceTracker.ViewModels;

public class CategoriesViewModel
{
    internal ObservableCollection<AccountBalanceViewModel> Accounts { get; }
    internal int Id { get; }
    internal string Name { get; }
    internal string TotalBalanceText { get; }

    public CategoriesViewModel(Category category, List<Account> accounts)
    {
        Id = category.Id;
        Name = category.Name;

        Account[] categoryAccounts = [.. accounts.Where(account => account.CategoryId == category.Id)];
        Accounts = new ObservableCollection<AccountBalanceViewModel>(categoryAccounts.Select(account => new AccountBalanceViewModel(account)));

        decimal total = categoryAccounts.Sum(account => account.Balance);
        TotalBalanceText = $"{total:N2} ₽";
    }
}
