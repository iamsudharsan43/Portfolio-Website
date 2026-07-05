using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthorization();

// Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"{context.Request.Method} {context.Request.Path}");
    await next();
});

List<Student> students = new()
{
    new Student{Id=1,Name="John",Age=20},
    new Student{Id=2,Name="David",Age=21}
};

// GET
app.MapGet("/students", () => students);

// POST
app.MapPost("/students", (Student student) =>
{
    if (string.IsNullOrWhiteSpace(student.Name))
        return Results.BadRequest("Name is required.");

    students.Add(student);
    return Results.Ok(student);
});

// PUT
app.MapPut("/students/{id}", (int id, Student updated) =>
{
    var student = students.FirstOrDefault(x => x.Id == id);

    if (student == null)
        return Results.NotFound();

    student.Name = updated.Name;
    student.Age = updated.Age;

    return Results.Ok(student);
});

// DELETE
app.MapDelete("/students/{id}", (int id) =>
{
    var student = students.FirstOrDefault(x => x.Id == id);

    if (student == null)
        return Results.NotFound();

    students.Remove(student);

    return Results.Ok();
});

app.Run();