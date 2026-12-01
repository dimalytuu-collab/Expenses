namespace Expenses.Models;

public class Expense
{
    public int Id { get; set; }
    public string Title { get; set; } = "";      
    public string? Comment { get; set; }         
    public decimal Amount { get; set; }
    public DateOnly SpentOn { get; set; }
    public DateOnly? PostedOn { get; set; }     
    public PaymentMethod Method { get; set; }
}