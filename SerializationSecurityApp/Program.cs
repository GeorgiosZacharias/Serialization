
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
            using SHA256 sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(  // Convert password string to bytes and compute hash
                Encoding.UTF8.GetBytes(Password)
            );
            return Convert.ToBase64String(hashBytes); // Convert hash bytes to Base64 string for storage
        }
        public static void EncryptData(User user) // Encodes the password using Base64
        {
            user.Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(user.Password)); // Convert password text into Base64 format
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

    public static User DeserializeUserData(string jsonData, bool isTrustedSource)
    {
        if (!isTrustedSource)
        {
            Console.WriteLine("Deserialization blocked: Untrusted Source");
            return null;
        }

        return JsonSerializer.Deserialize<User>(jsonData); // <User> tells the JsonSerializer what object type to create from the JSON string.
    }

    public static void Main()
    {
        User user = new User
        {
            userName = "takistsan2",
            Email = "takistsan@hotmail.gr",
            Password = "patata2kis@2341"
        };
        user.Password = user.GenerateHash(); //first we hash the password
        string SerializedData = SerializeUserData(user); //then we serialize 
        User deserializeData = DeserializeUserData(SerializedData, true);
        Console.WriteLine("Serialized Data:\n" + SerializedData);
    }
}