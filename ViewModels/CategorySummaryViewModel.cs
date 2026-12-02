using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FinanceTracker.Models;

namespace FinanceTracker.ViewModels;

public class CategorySummaryViewModel
{
    public string Name { get; }
    public ObservableCollection<AccountBalanceViewModel> Accounts { get; }
    public string TotalBalanceText { get; }

    public CategorySummaryViewModel(Category category, IEnumerable<Account> accounts)
    {
        Name = category.Name;
        Account[] categoryAccounts = [.. accounts.Where(account => account.CategoryId == category.Id)];

        Accounts = new ObservableCollection<AccountBalanceViewModel>(
            categoryAccounts.Select(account => new AccountBalanceViewModel(account)));

        decimal total = categoryAccounts.Sum(account => account.Balance);
        TotalBalanceText = $"{total:N2} ₽";
    }
}
