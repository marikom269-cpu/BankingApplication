using BankingApplication.Models;
using System.Text;

namespace BankingApplication.Services
{
    /// <summary>
    /// Manages account operations including balance inquiries, deposits, and withdrawals.
    /// Handles transaction creation and persistence of account changes.
    /// </summary>
    public class AccountService(JsonStorageService storage, List<Account> accounts, Account account)
    {
        /// <summary>
        /// Displays the current balance for all currencies in the account.
        /// </summary>
        public void ShowBalance()
        {
            Console.WriteLine("\n=== Balance Information ===");
            // Build formatted string of all account balances
            StringBuilder sb = new();
            foreach (var balance in account.Balances)
            {
                sb.AppendLine($"{balance.Key}: {balance.Value}");
            }
            Console.WriteLine(sb.ToString());
        }

        /// <summary>
        /// Processes a deposit  and saves the updated account to storage.
        /// Implements deposit transaction logic.
        /// Adds funds to the specified account balance for a given currency.
        /// </summary>
        public void Deposit(decimal amount, string currency)
        {
            try
            {
                // Normalize currency to uppercase for consistency
                currency = currency.ToUpper();
                // Validate that the account has the specified currency
                if (!account.Balances.ContainsKey(currency))
                {
                    Console.WriteLine("user with id {id} doesn't have this currency {curr}", account.Id, currency);
                    return;
                }
                // Add the deposit amount to the account balance
                account.Balances[currency] += amount;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong, please try again.", ex);
            }
            storage.SaveAccounts(accounts);
        }

        /// <summary>
        /// Processes a withdraw  and saves the updated account to storage.             
        /// Implements withdrawal transaction logic.
        /// Removes funds from the specified account balance after validating sufficient funds.
        /// </summary> 
        /// 
        public void Withdraw(decimal amount, string currency)
        {
            try
            {
                // Normalize currency to uppercase for consistency
                currency = currency.ToUpper();
                // Attempt to retrieve the current balance for the specified currency
                if (!account.Balances.TryGetValue(currency, out decimal value))
                {
                    Console.WriteLine("Account with id {id} doesn't have this currency {curr}", account.Id, currency);
                    return;
                }

                // Validate that the account has sufficient funds for the withdrawal
                if (value < amount)
                {
                    Console.WriteLine("Account with id {id} has Insufficient funds with {curr} currency", account.Id, currency);
                    return;
                }

                // Deduct the withdrawal amount from the account balance
                account.Balances[currency] -= amount;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong, please try again.", ex);
            }
            storage.SaveAccounts(accounts);
        }
    }
}
