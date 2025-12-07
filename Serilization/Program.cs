using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var SamplePerson = new Person { UserName = "George", UserAge = 26 };
app.MapGet("/", () => "Welcome");
app.MapGet("/manual-json", () =>
{
    var jsonString = JsonSerializer.Serialize(SamplePerson);
    return TypedResults.Text(jsonString, "application/json");
});
app.MapGet("/custom-serilizer", () =>
{
    var options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower //commonly used in python or values lowercase seperated by _
    };
    var customJsonString = JsonSerializer.Serialize(SamplePerson, options);
    return TypedResults.Text(customJsonString, "application/json");
});
app.MapGet("/json", () =>
{
    //default 
    return TypedResults.Json(SamplePerson); //manually serilizes and sets application/json header
});

app.Run();
public class Person
{
    required public string UserName { get; set; }
    required public int UserAge { get; set; }
}

