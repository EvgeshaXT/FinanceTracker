namespace FinanceTracker.Models;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = "";
    public string Date { get; set; } = "";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}