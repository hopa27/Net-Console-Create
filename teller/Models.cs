using System.Globalization;

namespace Teller;

public class Holder
{
    public required string Name { get; init; }
    public required DateTime Dob { get; init; }
    public required string Cis { get; init; }

    public string DobCode => Dob.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpperInvariant();

    public int AgeYears
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - Dob.Year;
            if (Dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}

public class Account
{
    public required string SortCode { get; init; }
    public required string Number { get; init; }
    public required string Product { get; init; }
    public required string Mandate { get; init; }
    public required string[] Address { get; init; }
    public required List<Holder> Holders { get; init; }

    public decimal OvernightBalance { get; set; }
    public decimal AccountBalance { get; set; }
    public decimal AvailableBalance { get; set; }

    public string Display => $"{SortCode}/{Number}";
}

public class TransferDraft
{
    public decimal? Amount { get; set; }
    public string? ToAccount { get; set; }
    public string? Target { get; set; }   // "1" or "2"
    public string? AccountType { get; set; } // "P" or "B"
    public string? Name { get; set; }
}

public record SoftKey(int F, string Label, bool Active = false, bool IsExit = false);
