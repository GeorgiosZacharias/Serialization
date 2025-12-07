using System;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;
public class Project
{
    public class Person
    {
        public string UserName { get; set; }
        public int UserAge { get; set; }
    }
    static void Main()
    {
        Person samplePerson = new Person { UserName = "George", UserAge = 26 };
        using (FileStream fs = new FileStream("person.dat", FileMode.Create)) //FileStream creates the file
        {
            BinaryWriter writer = new BinaryWriter(fs);
            writer.Write(samplePerson.UserName);
            writer.Write(samplePerson.UserAge);
        }
        Console.WriteLine("Binary serialization complete.");

        XmlSerializer xmlSerializer = new XmlSerializer(typeof(Person));
        using (StreamWriter writer = new StreamWriter("person.xml")) //StreamWriter creates the file
        {
            xmlSerializer.Serialize(writer, samplePerson);
        }
        Console.WriteLine("XML serialization complete.");

        string jsonString = JsonSerializer.Serialize(samplePerson);
        File.WriteAllText("person.json", jsonString);
        Console.WriteLine("Json serialization complete.");
    }
}
