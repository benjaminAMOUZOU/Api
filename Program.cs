using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new List<Todo>
{
    new Todo(1, "Buy groceries", DateTime.Now.AddDays(1), false),
    new Todo(2, "Finish project", DateTime.Now.AddDays(2), false),
    new Todo(3, "Call mom", DateTime.Now.AddDays(3), false)
};

app.MapGet("/todos/{id}", Results<Ok<Todo>, NotFound> (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    return todo is not null ? TypedResults.Ok(todo) : TypedResults.NotFound();
});

app.MapPost("/todos", (Todo task) =>
{
    todos.Add(task);
    return TypedResults.Created($"/todos/{task.Id}", task);
});

app.MapGet("/todos", () => todos);

app.MapDelete("/todos/{id}", Results<Ok, NotFound> (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo is null)
    {
        return TypedResults.NotFound();
    }

    todos.Remove(todo);
    return TypedResults.Ok();
});

app.Run();

public record Todo(int Id, string Name, DateTime DueDate, bool IsCompleted);
