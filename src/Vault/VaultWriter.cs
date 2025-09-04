using System.Security.Cryptography;
using System.Text;
using Spectre.Console;

namespace Passman
{
    /// <summary>
    /// A secure vault writer and reader that handles encryption and decryption of a vault file.
    /// This implementation uses a secure key derivation function (PBKDF2) and random salt/IV
    /// to protect against common cryptographic attacks.
    /// </summary>
    public class VaultWriter(string vaultPath)
    {
        // Recommended iterations for PBKDF2. A higher number is more secure but slower.
        private const int Iterations = 100000;
        private const int KeySize = 32; // 256 bits for AES-256
        private const int IvSize = 16;  // 128 bits for AES

        /// <summary>
        /// Encrypts and writes the plain text vault to a file.
        /// </summary>
        /// <param name="plainText">The content to encrypt.</param>
        /// <param name="password">The user's password.</param>
        public void SetVault(string plainText, string password)
        {
            try
            {
                // Ensure the directory exists
                string? vaultDirectory = Path.GetDirectoryName(vaultPath);
                if (!string.IsNullOrEmpty(vaultDirectory) && !Directory.Exists(vaultDirectory))
                {
                    Directory.CreateDirectory(vaultDirectory);
                }

                // Generate a cryptographically secure random salt and IV
                byte[] salt = RandomNumberGenerator.GetBytes(KeySize);
                byte[] iv = RandomNumberGenerator.GetBytes(IvSize);

                // Derive a secure key from the password and salt using PBKDF2
                using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
                byte[] key = pbkdf2.GetBytes(KeySize);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using FileStream fileStream = new(vaultPath, FileMode.Create);

                // Write the salt and IV to the beginning of the file. This is crucial for decryption.
                fileStream.Write(salt, 0, salt.Length);
                fileStream.Write(iv, 0, iv.Length);

                // Create the encryptor and write the encrypted data
                using CryptoStream cryptoStream = new(fileStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
                using StreamWriter encryptWriter = new(cryptoStream);
                encryptWriter.WriteLine(plainText);
            }
            catch (Exception ex)
            {
                // Better to throw or log the specific exception
                Console.WriteLine($"An error occurred during encryption: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads and decrypts the vault content from a file.
        /// </summary>
        /// <param name="password">The user's password.</param>
        /// <returns>The decrypted content of the vault.</returns>
        public async Task<string?> GetVault(string password)
        {
            if (!File.Exists(vaultPath))
            {
                throw new FileNotFoundException("Vault file not found.");
            }

            using FileStream fileStream = new(vaultPath, FileMode.Open);

            // Read the salt and IV from the beginning of the file
            byte[] salt = new byte[KeySize];
            await fileStream.ReadExactlyAsync(salt, 0, salt.Length);

            byte[] iv = new byte[IvSize];
            await fileStream.ReadExactlyAsync(iv, 0, iv.Length);

            // Derive the key from the password and the read salt using the same method as encryption
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(KeySize);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            // Decrypt the remaining data in the file
            using CryptoStream cryptoStream = new(fileStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader decryptReader = new(cryptoStream);
            string decryptedMessage = await decryptReader.ReadToEndAsync();
            return decryptedMessage;
        }
    }
}
