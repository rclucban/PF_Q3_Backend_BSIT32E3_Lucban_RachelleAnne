namespace TodoApi.Models;

public class Todo
{
    public int Id { get; set; }
    public string Task { get; set; } = string.Empty;
    public int IsCompleted { get; set; } // SQLite uses 0/1 for booleans
}
