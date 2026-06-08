namespace CashTrackerMaui.Models;

public sealed class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Merchant { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Cash";
    public string Notes { get; set; } = string.Empty;
    public DateTime SpentAt { get; set; } = DateTime.Now;
}
