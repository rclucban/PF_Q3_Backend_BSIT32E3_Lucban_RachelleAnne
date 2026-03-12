using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

    // No DbSet<Todo> here to satisfy the workbook requirement of using raw SQL
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Register Todo as an entity so SqlQueryRaw works, but don't expose it as DbSet
        modelBuilder.Entity<Todo>().HasKey(t => t.Id);
        modelBuilder.Entity<Todo>().ToTable("Todos");
    }
}
