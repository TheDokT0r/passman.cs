using System.Diagnostics;
using System.Threading.Tasks;
using Spectre.Console;

namespace Passman
{
    public static class Cli
    {
        public static Vault CreateVault()
        {
            AnsiConsole.MarkupLine("[green]It seems like you don't have a vault yet[/]");
            var password = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter Password: ").Secret()
            );

            if (password.Length == 0)
            {
                AnsiConsole.Markup("[red]Invalid Password. Please try again[/]");
                return CreateVault();
            }

            Vault vault = new(password);
            vault.InitializeVaultFile();

            return vault;
        }

        public static async Task<Vault> Login()
        {
            var password = AnsiConsole.Prompt(
                new TextPrompt<string>("What's your password: ").Secret()
            );

            try
            {
                Vault vault = new(password);

                await vault.LoadVault();
                return vault;
            }
            catch
            {
                AnsiConsole.MarkupLine($"[underline red]Invalid Password[/]");
                return await Login();
            }

        }

        public static async Task Menu(Vault vault)
        {
            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("Please select desired [green]action[/]")
                .AddChoices([
                    "Add",
                    "Get",
                    "Edit",
                    "[red]Exit[/]"
                ]));

            switch (action.ToLower())
            {
                case "get":
                    Console.WriteLine(vault.GetVaultData().Count());
                    break;
                case "add":
                    await Add(vault);
                    break;

                case "[red]exit[/]":
                    Environment.Exit(1);
                    break;
            }
        }

        public static async Task Add(Vault vault)
        {
            var websiteName = AnsiConsole.Prompt(
                new TextPrompt<string>("Please enter website name: ")
            );

            if (websiteName == null || websiteName.Length == 0)
            {
                AnsiConsole.MarkupLine("[red]Invalid website name[/]");
                await Add(vault);
                return;
            }

            var password = AnsiConsole.Prompt(
                new TextPrompt<string>("Please enter your password: ").Secret()
            );

            if (password == null || password.Length == 0)
            {
                AnsiConsole.MarkupLine("[red]Invalid password[/]");
                await Add(vault);
                return;
            }

            var confirmation = AnsiConsole.Prompt(
                new TextPrompt<bool>("Are you sure you want to save this vault component?")
                    .AddChoice(true)
                    .AddChoice(false)
                    .DefaultValue(true)
                    .WithConverter(choice => choice ? "y" : "n"));

            AnsiConsole.MarkupLine(confirmation ? "[green]Confirmed[/]" : "[Red]Declined[/]");
            if (!confirmation)
            {
                await Add(vault);
                return;
            }

            var vaultData = vault.GetVaultData();
            vaultData.Add(new(websiteName, password));
            await vault.SetVault(vaultData);
        }
    }
}