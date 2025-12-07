var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var SamplePerson = new Person { UserName = "George", UserAge = 26 };
app.MapGet("/", () => "Welcome");

app.Run();
public class Person
{
    required public string UserName { get; set; }
    required public int UserAge { get; set; }
}

