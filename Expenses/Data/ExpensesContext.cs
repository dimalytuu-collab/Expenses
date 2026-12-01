using Microsoft.EntityFrameworkCore;
using Expenses.Models;

namespace Expenses.Data;

public class ExpensesContext : DbContext
{
    public ExpensesContext(DbContextOptions<ExpensesContext> options)
        : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // SQLite не має типу для decimal, тому зберігаємо як double
        b.Entity<Expense>().Property(x => x.Amount).HasConversion<double>();
    }
}