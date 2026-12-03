using FinanceTracker.Models;

namespace FinanceTracker.ViewModels;

internal class AccountBalanceViewModel(Account account)
{
    public int Id { get; } = account.Id;
    internal string Name { get; } = account.Name;
    internal string BalanceText { get; } = $"{account.Balance:N2} ₽";
}