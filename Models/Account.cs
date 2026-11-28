namespace FinanceTracker.Models;

public class Account
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public decimal Balance { get; set; }
}