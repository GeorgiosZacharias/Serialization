var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Root Route");

app.MapPost("/auto", (Person personFromClient) =>
{
    Console.WriteLine(personFromClient);
    return TypedResults.Ok(personFromClient);
});

app.MapPost("/json", async (HttpContext context) =>
{
    var person = await context.Request.ReadFromJsonAsync<Person>(); //does the same as the above but gets the json directly from the request
    return TypedResults.Json(person);
});

app.Run();

public class Person
{
    public required string UserName { get; set; }
    public int? UserAge { get; set; }
}