using System.Text.Json;
using System.Xml.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.KebabCaseUpper;
});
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
    //default  (uses global deafult (now uses kebab upercase))
    return TypedResults.Json(SamplePerson); //manually serilizes and sets application/json header
});

app.MapGet("/auto", () =>
{
    //default 
    return SamplePerson; //dotnet bydefault serilizes to json   (does the above),most used
});

app.MapGet("/xml", () =>
{
    //xml but no prefered
    var xmlSerializer = new XmlSerializer(typeof(Person));//create serilizers
    var stringWriter = new StringWriter(); //write the string from the serilizer
    xmlSerializer.Serialize(stringWriter, SamplePerson);
    var xmlOutput = stringWriter.ToString();

    return TypedResults.Text(xmlOutput, "application/xml");

});


app.Run();
public class Person
{
    required public string UserName { get; set; }
    required public int UserAge { get; set; }
}

