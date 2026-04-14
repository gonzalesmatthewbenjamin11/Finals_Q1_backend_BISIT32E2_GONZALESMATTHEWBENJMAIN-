namespace TodoApi.Models;

public class TodoRequest
{
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; }
}
