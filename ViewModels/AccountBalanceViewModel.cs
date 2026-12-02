using FinanceTracker.Models;

namespace FinanceTracker.ViewModels;

public class AccountBalanceViewModel
{
    public string Name { get; }
    public string BalanceText { get; }

    public AccountBalanceViewModel(Account account)
    {
        Name = account.Name;
        BalanceText = $"{account.Balance:N2} ₽";
    }
}