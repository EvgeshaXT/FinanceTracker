namespace FinanceTracker.Models;

public class Transaction
{
    public int Id { get; set; }
    public string Date { get; set; } = "";
    public string Account { get; set; } = "";
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}