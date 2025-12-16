using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Specialized;

public class Program
{
    public class User
    {
        public string userName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}