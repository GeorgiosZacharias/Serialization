using System.Reflection.Metadata;
using System.Text.Json;

public class Program
{
    public class User
    {
        public string userName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public static string SerializeUserData(User user)
    {
        if (string.IsNullOrWhiteSpace(user.userName) || string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
        {
            Console.WriteLine("Invalid Data.Serialization failed");
            return string.Empty;
        }

        return JsonSerializer.Serialize(user);
    }

    public static void Main()
    {
        User user = new User
        {
            userName = "takistsan2",
            Email = "takistsan@hotmail.gr",
            Password = "patatakis@2341"
        };
        string SerializedData = SerializeUserData(user);
        Console.WriteLine("Serialized Data:\n" + SerializedData);
    }
}