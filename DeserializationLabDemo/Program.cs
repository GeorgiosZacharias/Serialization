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

        public Person() { }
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
        Console.WriteLine("Binary serialization complete.");

        Person deserializedPerson = new Person();
        using (var fs = new FileStream("Person.dat", FileMode.Open))
        using (var reader = new BinaryReader(fs))
        {
            deserializedPerson.UserName = reader.ReadString();
            deserializedPerson.UserAge = reader.ReadInt32();
        }

        Console.WriteLine($"Binary Deserialization - UserName: {deserializedPerson.UserName}, UserAge: {deserializedPerson.UserAge}");


        XmlSerializer serializer = new XmlSerializer(typeof(Person));

        Person person;
        using (FileStream fs = new FileStream("Person.xml", FileMode.Open))
        {
            person = (Person)serializer.Deserialize(fs);
        }

        Console.WriteLine($"Name: {person.UserName}, Age: {person.UserAge}");

    }
}