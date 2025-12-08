var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Root Route");



app.Run();

public class Person
{
    public required string UserName { get; set; }
    public int? UserAge { get; set; }
}