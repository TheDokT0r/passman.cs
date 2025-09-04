using System.Dynamic;

namespace Passman
{
    // public class VaultComponent(string name, string password)
    // {
    //     public string Name { get; private set; } = name;
    //     public string Password { get; private set; } = password;
    // }

    public record VaultComponent(string SiteName, string Password);
    // {
    //     public required string SiteName { get; init; }
    //     public required string Password { get; init;  }
    // };
}