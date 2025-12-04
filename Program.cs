using BankingApplication.Models;
using BankingApplication.Services;

namespace BankingApplication
{
    /// <summary>
    /// Main entry point for the Banking Application (ATM System).
    /// Handles application initialization, error handling, and orchestrates the main menu flow.
    /// </summary>
    public class Program
    {

        /// <summary>
        /// Application entry point. Initializes the ATM and handles top-level exceptions.
        /// </summary>
        public static void Main()
        {
            try
            {
                StartApp();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred.", ex);
            }
        }

        /// <summary>
        /// Initializes the ATM application by loading account data and displaying the main menu.
        /// Manages the login/register flow and account service operations.
        /// </summary>
        public static void StartApp()
        {
            // Get the base directory
            string baseDir = AppContext.BaseDirectory;

            // Navigate up from bin to reach the project root
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));

            // Retrieve the path to the accounts data file from the project structure
            string filepath = Path.Combine(projectRoot, "Data", "accounts.json");

            // Validate that the accounts data file exists
            if (!File.Exists(filepath))
            {
                Console.WriteLine($"Data file not found: {filepath}");
                return;
            }

            // Initialize storage service for reading/writing account data
            var jsonStorageService = new JsonStorageService(filepath);

            // Load existing accounts from persistent storage
            List<Account>? accounts;
            try
            {
                accounts = jsonStorageService.GetAccounts() ?? new List<Account>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to load accounts.", ex);
                return;
            }

            // Display welcome message
            Console.Write("{0,65}", "ATM Started");

            // Initialize authentication service
            var authService = new AuthService(accounts, jsonStorageService);

            // Main application loop - displays menu and processes user actions
            while (true)
            {
                Console.WriteLine("\n==== MAIN MENU ====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Choose option: ");

                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    // Handle user registration
                    var newAccount = authService.Register();
                    if (newAccount != null)
                    {
                        Console.WriteLine("\nYou can now login with your new card.\n");
                    }
                }
                else if (choice == "2")
                {
                    // Handle user login
                    Account? account = authService.Login();
                    if (account == null)
                    {
                        Console.WriteLine("\nLogin failed. Returning to main menu.\n");
                        continue;
                    }

                    var accountService = new AccountService(jsonStorageService, accounts, account);

                    try
                    {
                        // Initialize account service and display account menu
                        AuthService.Show(accountService);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred while interacting with the account menu", ex);
                    }
                }
                else if (choice == "3")
                {
                    Console.WriteLine("\nGoodbye!");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid option. Try again.");
                }
            }
        }
    }
}