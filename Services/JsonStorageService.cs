using BankingApplication.Models;
using Newtonsoft.Json;

namespace BankingApplication.Services
{
    /// <summary>
    /// Manages persistent storage of account data in JSON format.
    /// Handles reading and writing account information to the file system.
    /// </summary>
    public class JsonStorageService
    {
        private readonly string filePath;

        public JsonStorageService(string filePath)
        {
            this.filePath = filePath;
        }

        /// <summary>
        /// Reads and deserializes account data from the JSON storage file.
        /// Returns null if the file doesn't exist, is empty, or cannot be read.
        /// </summary>
        public List<Account>? GetAccounts()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}, returning empty account list.");
                    return null;
                }

                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    Console.WriteLine($"No content in file: {filePath}");
                    return null;
                }

                var accounts = JsonConvert.DeserializeObject<List<Account>>(json);
                Console.WriteLine($"Reading accounts from file: {filePath}");

                if (accounts == null)
                {
                    Console.WriteLine($"No accounts found in file: {filePath}");
                    return null;
                }

                return accounts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read accounts from JSON file. Exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Serializes and saves account data to the JSON storage file.
        /// Creates a formatted, indented JSON representation for readability.
        /// </summary>
        public void SaveAccounts(List<Account> accounts)
        {
            try
            {
                string json = JsonConvert.SerializeObject(accounts, Formatting.Indented);
                File.WriteAllText(filePath, json);
                Console.WriteLine("Accounts successfully saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save accounts to JSON file. Exception: {ex}");
            }
        }
    }
}