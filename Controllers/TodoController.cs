using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoDbContext _context;

    public TodoController(TodoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Todo>>> GetTodos()
    {
        // Using SqlQueryRaw to fetch todos
        var todos = await _context.Database
            .SqlQueryRaw<Todo>("SELECT Id, Task, IsCompleted FROM Todos")
            .ToListAsync();
        
        return Ok(todos);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodo([FromBody] Todo todo)
    {
        if (string.IsNullOrEmpty(todo.Task))
        {
            return BadRequest("Task cannot be empty");
        }

        // Using ExecuteSqlRawAsync for POST
        // Positional parameters {0}, {1} are used for safety
        await _context.Database.ExecuteSqlRawAsync(
            "INSERT INTO Todos (Task, IsCompleted) VALUES ({0}, {1})", 
            todo.Task, 
            todo.IsCompleted
        );

        return StatusCode(201);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ToggleTodo(int id, [FromBody] int isCompleted)
    {
        // Using ExecuteSqlRawAsync for PUT
        var result = await _context.Database.ExecuteSqlRawAsync(
            "UPDATE Todos SET IsCompleted = {0} WHERE Id = {1}", 
            isCompleted, 
            id
        );

        if (result == 0)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        // Extension: Implement DELETE
        var result = await _context.Database.ExecuteSqlRawAsync(
            "DELETE FROM Todos WHERE Id = {0}", 
            id
        );

        if (result == 0)
        {
            return NotFound();
        }

        return NoContent();
    }
}
