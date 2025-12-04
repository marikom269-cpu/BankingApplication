using System.Text;

namespace BankingApplication.Models
{
    public class Account(long id, string firstName, string lastName, CardDetails cardDetails, Dictionary<string, decimal> balances)
    {
        public long Id { get; set; } = id;
        public string FirstName { get; set; } = firstName;
        public string LastName { get; set; } = lastName;
        public CardDetails CardDetails { get; set; } = cardDetails;
        public Dictionary<string, decimal> Balances { get; set; } = balances;

        public override string ToString()
        {
            var jsonFormatted = new StringBuilder();
            jsonFormatted.AppendLine("{");
            jsonFormatted.AppendLine($"  \"id\": \"{Id}\",");
            jsonFormatted.AppendLine($"  \"firstName\": \"{FirstName}\",");
            jsonFormatted.AppendLine($"  \"lastName\": \"{LastName}\",");

            jsonFormatted.AppendLine($"  \"cardDetails\": {CardDetails},");

            var balancesStr = string.Join(",\n    ", Balances.Select(b => $"\"{b.Key}\": {b.Value}"));
            jsonFormatted.AppendLine("  \"balances\": {");
            jsonFormatted.AppendLine($"    {balancesStr}");
            jsonFormatted.AppendLine("  },");
            jsonFormatted.Append('}');

            return jsonFormatted.ToString();
        }
    }
}