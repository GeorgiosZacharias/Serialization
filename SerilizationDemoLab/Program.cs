using System;
using System.IO;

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
        using (FileStream fs = new FileStream("person.dat", FileMode.Create))
        {
            BinaryWriter writer = new BinaryWriter(fs);
            writer.Write(samplePerson.UserName);
            writer.Write(samplePerson.UserAge);
        }
        Console.WriteLine("Binary serialization complete.");
    }
}
