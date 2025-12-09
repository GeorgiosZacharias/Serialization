using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;

public class Program
{
    public class Person
    {
        public string UserName { get; set; }
        public int UserAge { get; set; }
    }
    public static void Main()
    {
        var samplePerson = new Person { UserName = "George", UserAge = 26 };
        using (var fs = new FileStream("Person.dat", FileMode.Create))
        using (var writer = new BinaryWriter(fs))
        {
            writer.Write(samplePerson.UserName);
            writer.Write(samplePerson.UserAge);
        }
    }
}