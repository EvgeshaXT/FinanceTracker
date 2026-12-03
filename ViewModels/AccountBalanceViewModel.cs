using FinanceTracker.Models;

namespace FinanceTracker.ViewModels;

internal class AccountBalanceViewModel(Account account)
{
    internal string Name { get; } = account.Name;
    internal string BalanceText { get; } = $"{account.Balance:N2} ₽";
}