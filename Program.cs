using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseRewriter(new RewriteOptions().AddRedirect("tasks/(.*)", "todos/$1"));

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path} {DateTime.Now}");
    await next.Invoke();
    Console.WriteLine($"Response: {context.Response.StatusCode} {DateTime.Now}");
});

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
}).AddEndpointFilter(async (context, next) =>
{
    var todo = context.GetArgument<Todo>(0);
    var errors = new Dictionary<string, string[]>();
    if (todo.DueDate < DateTime.Now)
    {
        errors.Add(nameof(todo.DueDate), new[] { "Due date cannot be in the past." });
    }

    if (todo.IsCompleted)
    {
        errors.Add(nameof(todo.IsCompleted), new[] { "New tasks cannot be marked as completed." });
    }

    if(errors.Count  > 0)
    {
        return TypedResults.ValidationProblem(errors);
    }

    return await next(context);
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

//Middleware are piece of code that can run before and/or after each http request
