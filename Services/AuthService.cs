using BankingApplication.Models;
using System.Text;

namespace BankingApplication.Services
{
    /// <summary>
    /// Handles user authentication operations including login and account registration.
    /// Manages card validation, PIN verification, and new account creation.
    /// </summary>
    public class AuthService
    {
        private readonly List<Account>? _accounts;
        private readonly JsonStorageService _storage;

        public AuthService(List<Account> accounts, JsonStorageService storageService)
        {
            _accounts = accounts;
            _storage = storageService;
        }

        /// <summary>
        /// Authenticates a user by verifying card details (card number, CVC, expiration date) and PIN.
        /// Returns the authenticated account if credentials are valid; otherwise returns null.
        /// </summary>
        public Account? Login()
        {
            while (true)
            {
                try
                {
                    Console.Write("\nEnter Card Number: ");
                    string? cardNumber = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(cardNumber))
                    {
                        Console.WriteLine("\nCard number is required.\n");
                        continue;
                    }
                    if (cardNumber.Length != 16 && cardNumber.Length != 19)
                    {
                        Console.WriteLine("\nInvalid Card number");
                        continue;
                    }
                    if (cardNumber.Length == 16)
                    {
                        StringBuilder sb = new();
                        // Add hyphens after every 4 digits to create standard card format
                        for (int i = 0; i < 16; i++)
                        {
                            sb.Append(cardNumber[i]);
                            if ((i + 1) % 4 == 0 && i != 15)
                                sb.Append('-');
                        }
                        cardNumber = sb.ToString().Trim();
                    }
                    Console.WriteLine($"User entered Card Number {cardNumber}");

                    Console.Write("Enter CVC: ");
                    string? cvc = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(cvc))
                    {
                        Console.WriteLine("\nCVC is required.\n");
                        continue;
                    }
                    if (cvc.Length != 3)
                    {
                        Console.WriteLine("\nInvalid CVC. Length Should be 3.\n");
                        continue;
                    }

                    Console.Write("Enter Expiration Date (MM/yy): ");
                    string? dateExpiry = Console.ReadLine();

                    if (dateExpiry is null || !DateTime.TryParseExact(dateExpiry, "MM/yy", null, System.Globalization.DateTimeStyles.None, out DateTime expiry))
                    {
                        Console.WriteLine("\nInvalid date or date format. Use MM/yy.\n");
                        continue;
                    }

                    var account = _accounts?.Find(a =>
                        a.CardDetails.CardNumber == cardNumber &&
                        a.CardDetails.Cvc == cvc &&
                        a.CardDetails.ExpirationDate == expiry.ToString("MM/yy"));

                    if (account == null)
                    {
                        Console.WriteLine("Invalid card data! Try again.");
                        continue;
                    }

                    Console.Write("Enter PIN: ");
                    string? pin = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(pin))
                    {
                        Console.WriteLine("\nPIN is required.\n");
                        continue;
                    }
                    if (pin.Length != 4)
                    {
                        Console.WriteLine($"\nInvalid PIN. Length Should be 4.\n");
                        continue;
                    }

                    if (account.CardDetails.Pin != pin)
                    {
                        Console.WriteLine("\nInvalid PIN! Try again.\n");
                        continue;
                    }

                    Console.WriteLine($"\nWelcome {account.FirstName}!\n");
                    return account;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong, please try again. Error: " + ex.Message);
                    continue;
                }
            }
        }

        /// <summary>
        /// Registers a new user account by collecting personal information and generating card details.
        /// Automatically generates card number, CVC, and expiration date. PIN is provided by the user.
        /// </summary>
        public Account? Register()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== USER REGISTRATION ===");

                    Console.Write("First name: ");
                    string? firstName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(firstName))
                    {
                        Console.WriteLine("\nFirst name is required.\n");
                        continue;
                    }

                    Console.Write("Last name: ");
                    string? lastName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(lastName))
                    {
                        Console.WriteLine("\nLast name is required.\n");
                        continue;
                    }

                    Console.Write("Create PIN (4 digits): ");
                    string? pin = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(pin))
                    {
                        Console.WriteLine("\nPIN is required.\n");
                        continue;
                    }
                    if (pin.Length != 4 || !pin.All(char.IsDigit))
                    {
                        Console.WriteLine("\nInvalid PIN. Length must be 4 digits.\n");
                        continue;
                    }

                    string cardNumber = GenerateCardNumber();
                    string cvc = GenerateCvc();
                    string expiration = GenerateExpirationDate();

                    long newId = (_accounts == null || _accounts.Count == 0)
                        ? 1
                        : _accounts.Max(a => a.Id) + 1;

                    var newAccount = new Account(
                        newId,
                        firstName,
                        lastName,
                        new CardDetails(cardNumber, cvc, expiration, pin),
                        new Dictionary<string, decimal>
                        {
                            {"GEL", 0},
                            {"USD", 0},
                            {"EUR", 0}
                        }
                    );
                    if (_accounts != null)
                    {
                        _accounts.Add(newAccount);
                        _storage.SaveAccounts(_accounts);
                    }

                    Console.WriteLine("\n=== REGISTRATION SUCCESSFUL ===");
                    Console.WriteLine($"User ID: {newAccount.Id}");
                    Console.WriteLine($"Card Number: {newAccount.CardDetails.CardNumber}");
                    Console.WriteLine($"PIN: {newAccount.CardDetails.Pin}");
                    Console.WriteLine($"CVC: {newAccount.CardDetails.Cvc}");
                    Console.WriteLine($"Expiration Date: {newAccount.CardDetails.ExpirationDate}");
                    Console.WriteLine("Please save this information.\n");

                    return newAccount;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong. Please try again. Error: " + ex.Message);
                    continue;
                }
            }
        }


        /// <summary>
        /// Generates a valid 16-digit card number using random digits and formats with hyphens.
        /// </summary>
        private static string GenerateCardNumber()
        {
            Random random = new Random();
            StringBuilder sb = new();
            for (int i = 0; i < 16; i++)
            {
                sb.Append(random.Next(0, 10));
                if ((i + 1) % 4 == 0 && i != 15)
                    sb.Append('-');
            }
            return sb.ToString();
        }

        /// <summary>
        /// Generates a random 3-digit CVC (Card Verification Code).
        /// </summary>
        private static string GenerateCvc()
        {
            Random random = new Random();
            return random.Next(100, 1000).ToString();
        }
        /// <summary>
        /// Generates a card expiration date set to 4 years in the future.
        /// Returns the date in MM/yy format.
        /// </summary>
        private static string GenerateExpirationDate()
        {
            var future = DateTime.Now.AddYears(4);
            return future.ToString("MM/yy");
        }

        /// <summary>
        /// Displays the ATM menu interface and handles user interactions for account operations.
        /// Provides options to view balance, deposit, withdraw, and exit.
        /// </summary>
        public static void Show(AccountService accountService)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== ATM Menu ===");
                    Console.WriteLine(
                        """
                        1. View Balance
                        2. Withdraw Money
                        3. Deposit Money
                        4. Exit                       
                        """
                        );
                    Console.Write("Choose option: ");
                    string? choice = Console.ReadLine();

                    switch (choice)
                    {
                        // Display account balance
                        case "1":
                            accountService.ShowBalance();
                            break;
                        // Perform withdraw
                        case "2":
                            Console.Write("Enter currency (GEL/USD/EUR): ");
                            string? wcur = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(wcur))
                            {
                                Console.WriteLine("\nCurrency is required.\n");
                                continue;
                            }
                            if (wcur.Length != 3)
                            {
                                Console.WriteLine("\nInvalid Currency. Length Should be 3.\n");
                                continue;
                            }
                            Console.Write("Enter amount: ");
                            string? wamountInput = Console.ReadLine();
                            decimal wamount;
                            if (!decimal.TryParse(wamountInput, out wamount))
                            {
                                Console.WriteLine("\nInvalid amount entered.\n");
                                continue;
                            }
                            accountService.Withdraw(wamount, wcur);
                            break;
                        // Perform deposit 
                        case "3":
                            Console.Write("Enter currency (GEL/USD/EUR): ");
                            string? dcur = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(dcur))
                            {
                                Console.WriteLine("\nCurrency is required.\n");
                                continue;
                            }
                            if (dcur.Length != 3)
                            {
                                Console.WriteLine("\nInvalid Currency. Length Should be 3.\n");
                                continue;
                            }
                            Console.Write("Enter amount: ");
                            string? damountInput = Console.ReadLine();
                            decimal damount;
                            if (!decimal.TryParse(damountInput, out damount))
                            {
                                Console.WriteLine("\nInvalid amount entered.\n");
                                continue;
                            }
                            accountService.Deposit(damount, dcur);
                            break;
                        // Exit the ATM menu
                        case "4":
                            Console.WriteLine("\nThank you! Goodbye.");
                            return;
                        default:
                            Console.WriteLine("\nInvalid choice, try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nSomething went wrong, please try again. Error: " + ex.Message);
                    continue;
                }
            }
        }
    }
}
