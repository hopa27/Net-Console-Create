using System.Globalization;

namespace Teller;

public static class Bank
{
    public static readonly List<Account> Accounts = new()
    {
        new Account
        {
            SortCode = "9999",
            Number = "9999999999",
            Product = "2132-Bonus 60",
            Mandate = "Either to sign",
            Address = new[] { "10 HIGH STREET, SWINDON", "SN1 6TG" },
            OvernightBalance = 6427.29m,
            AccountBalance = 6427.29m,
            AvailableBalance = 6427.29m,
            Holders = new List<Holder>
            {
                new Holder { Name = "MR BOB SMITH", Dob = new DateTime(1972, 6, 12), Cis = "999999999" },
                new Holder { Name = "MRS SARAH SMITH", Dob = new DateTime(1974, 7, 16), Cis = "888888888" },
            },
        },
        new Account
        {
            SortCode = "0202",
            Number = "284953457",
            Product = "1010-Current Account",
            Mandate = "Sole signatory",
            Address = new[] { "14 PARK LANE, BRISTOL", "BS1 4QA" },
            OvernightBalance = 3476.89m,
            AccountBalance = 3476.89m,
            AvailableBalance = 3476.89m,
            Holders = new List<Holder>
            {
                new Holder { Name = "MR J GILLY", Dob = new DateTime(1980, 3, 3), Cis = "777777777" },
            },
        },
    };

    public static Account? Lookup(string input)
    {
        string norm = new string(input.Where(char.IsDigit).ToArray());
        if (norm.Length == 0) return null;

        foreach (var a in Accounts)
        {
            string full = a.SortCode + a.Number;
            if (norm == full || norm == a.Number) return a;
        }

        if (norm.Length >= 6)
        {
            foreach (var a in Accounts)
            {
                if ((a.SortCode + a.Number).EndsWith(norm)) return a;
            }
        }

        return null;
    }

    public static void Transfer(Account from, decimal amount)
    {
        from.AccountBalance -= amount;
        from.AvailableBalance -= amount;
    }
}
