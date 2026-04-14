using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private static readonly List<Todo> Todos = new();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Todos);
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var todo = Todos.FirstOrDefault(item => item.Id == id);

        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TodoRequest request)
    {
        if (!IsValid(request.Title))
        {
            return BadRequest(new { message = "Title is required." });
        }

        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Completed = request.Completed
        };

        Todos.Add(todo);

        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] TodoRequest request)
    {
        if (!IsValid(request.Title))
        {
            return BadRequest(new { message = "Title is required." });
        }

        var todo = Todos.FirstOrDefault(item => item.Id == id);
        if (todo is null)
        {
            return NotFound();
        }

        todo.Title = request.Title.Trim();
        todo.Completed = request.Completed;

        return Ok(todo);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var todo = Todos.FirstOrDefault(item => item.Id == id);
        if (todo is null)
        {
            return NotFound();
        }

        Todos.Remove(todo);

        return NoContent();
    }

    private static bool IsValid(string? title)
    {
        return !string.IsNullOrWhiteSpace(title);
    }
}
