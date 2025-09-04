
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Intrinsics.Arm;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Passman
{

    public class Vault
    {
        public static string DefaultVaultPath =
         Path.Join(Environment.GetFolderPath
         (Environment.SpecialFolder.Personal), ".passman", ".vault");

        private List<VaultComponent> _vaultData = [];
        private readonly string _vaultPath;
        private readonly string _password;

        public Vault(string password, string path = "default")
        {
            _password = password;
            if (path == "default")
            {
                _vaultPath = DefaultVaultPath;
            }
            else
            {
                _vaultPath = path;
            }
        }

        public void InitializeVaultFile()
        {
            if (File.Exists(_vaultPath)) throw new Exception("Vault already exists");

            VaultWriter vaultWriter = new(_vaultPath);

            string jsonString = JsonSerializer.Serialize(_vaultData);

            vaultWriter.SetVault(jsonString, _password);
        }

        public async Task<List<VaultComponent>> LoadVault()
        {
            VaultWriter vaultWriter = new(_vaultPath);
            var vaultStr = await vaultWriter.GetVault(_password);

            var vaultObject = JsonSerializer.Deserialize<List<VaultComponent>>(vaultStr) ?? throw new Exception("Corrupted vault object");

            _vaultData = vaultObject;
            return vaultObject;
        }

        public List<VaultComponent> GetVaultData() => _vaultData;

        public async Task SetVault(List<VaultComponent> newVaultData)
        {
            VaultWriter vaultWriter = new(_vaultPath);
            vaultWriter.SetVault(JsonSerializer.Serialize(_vaultData), _password);
            await LoadVault();
        }
    }
}