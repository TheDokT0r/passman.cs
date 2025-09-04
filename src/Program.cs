using System.Threading.Tasks;
using Spectre.Console;

namespace Passman
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            // Console.Clear();
            AnsiConsole.Write(
                new FigletText("Passman")
                .LeftJustified()
                .Color(Color.Purple));

            // AnsiConsole.Markup("[underline red]Hello[/] World!");
            if (!File.Exists(Vault.DefaultVaultPath))
            {
                Cli.CreateVault();
            }

            var vault = await Cli.Login();
            await Cli.Menu(vault);
        }
    }
}