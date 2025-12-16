
using System.Text.Json;
using System.Text;
using System.Security.Cryptography;



public class Program
{
    public class User
    {
        public string userName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string GenerateHash()
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(ToString()));
                return Convert.ToBase64String(hashBytes);
            }
        }
        public static void EncryptData(User user)
        {
            Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(Password));
        }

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

    public static string DeeerializationUserData(string jsonData, bool isTrustedSource)
    {
        if (!isTrustedSource)
        {
            Console.WriteLine("Deserialization blocked: Untrusted Source");
            return null;
        }

        return JsonSerializer.Deserialize(jsonData);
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