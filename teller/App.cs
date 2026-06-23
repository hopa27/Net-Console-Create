using System.Globalization;
using static Teller.Ui;

namespace Teller;

public class App
{
    public void Run()
    {
        string? message = null;
        while (true)
        {
            DrawSelection(message);
            message = null;
            int f = Input.FunctionKey();
            if (f == 1) AccountEntry();
            else if (f == 10 || f == 0) return;
            else if (f >= 2 && f <= 8) message = "That function is not part of this demo.";
        }
    }

    // ---- Screen 100: Transaction Selection (menu) ----
    private void DrawSelection(string? message)
    {
        Clear();
        Header("100", "TRANSACTION SELECTION");
        SubHeader("TST2/F   P99999   ·   Pre-balancing   ·   ONLINE");

        Section("Welcome");
        Line("Front-office teller terminal. Select a function to begin.", Value);

        Section("Demo accounts you can key");
        KeyVal("9999/9999999999", "Bonus 60  ·  B & S Smith", 22, Accent);
        KeyVal("0202/284953457", "Current  ·  J Gilly", 22, Accent);

        if (message != null) Status(message, Hint, "!");
        else Status("Press F1 (or 1) to key an account number. EXIT with F10 / Esc.", 189);

        SoftKeys(new[]
        {
            new SoftKey(1, "KEY A/C NO", Active: true),
            new SoftKey(2, "MISC TXNS"),
            new SoftKey(3, "NEW ACCOUNT"),
            new SoftKey(4, "NEW ACC NON FIN"),
            new SoftKey(5, "BANK TXNS"),
            new SoftKey(6, "OVERRIDE STRIPE"),
            new SoftKey(7, "ENCODE STRIPE"),
            new SoftKey(8, "TXN REVIEW"),
            new SoftKey(10, "EXIT", IsExit: true),
        });
    }

    // ---- Screen 100: Account entry mode ----
    private void AccountEntry()
    {
        string? err = null;
        while (true)
        {
            DrawEntry(err);
            err = null;
            var s = Input.Field("Account Number", null, 20, c => char.IsDigit(c) || c == '/');
            if (s == null) return; // Esc / EXIT -> back to selection
            s = s.Trim();
            if (s.Length == 0) { err = "Please enter an account number."; continue; }
            var acct = Bank.Lookup(s);
            if (acct == null) { err = $"No account found for '{s}'. Check the number and try again."; continue; }
            AccountDetails(acct);
        }
    }

    private void DrawEntry(string? err)
    {
        Clear();
        Header("100", "TRANSACTION SELECTION");
        SubHeader("ABC1/A   P99999   ·   Pre-balancing   ·   ONLINE");

        Section("Key Account Number");
        Line("Enter the customer's account number to retrieve their details.", Value);

        if (err != null) Status(err, Error, "✗");
        else Status("Type the account number and press Enter. Esc to go back.", 189);

        SoftKeys(new[]
        {
            new SoftKey(1, "KEY A/C NO", Active: true),
            new SoftKey(2, "HOME PREFIX"),
            new SoftKey(10, "EXIT", IsExit: true),
        });
    }

    // ---- Screen 100: Account details ----
    private void AccountDetails(Account acct)
    {
        string? message = null;
        while (true)
        {
            DrawDetails(acct, message);
            message = null;
            int f = Input.FunctionKey();
            if (f == 3) TransferMoney(acct);
            else if (f == 10 || f == 0) return; // EXIT -> account input screen
            else if (f is 1 or 2 or 4 or 5 or 7 or 8) message = "That function is not part of this demo.";
        }
    }

    private void DrawDetails(Account acct, string? message)
    {
        Clear();
        Header("100", "TRANSACTION SELECTION");
        SubHeader("TST2/F   P99999   ·   Pre-balancing");

        Section("Account");
        KeyVal("Account Number", $"{acct.Display}    {acct.Product}", 20, Value);
        KeyVal("Overnight Balance", Money(acct.OvernightBalance));
        KeyVal("Account Balance", Money(acct.AccountBalance));
        KeyVal("Available Balance", Money(acct.AvailableBalance), 20, Available);
        KeyVal("A/C Information", acct.Mandate);

        Section("Address");
        foreach (var ln in acct.Address) Line(ln, Value);

        Section("Account Holder Information");
        string head = $"  {"#",-3}{"NAME",-24}{"D.O.B",-12}{"AGE",-5}{"CIS NUMBER"}";
        Console.WriteLine("  " + Fg(Label) + head + Reset);
        int i = 1;
        foreach (var h in acct.Holders)
        {
            string row = $"  {i,-3}{h.Name,-24}{h.DobCode,-12}{h.AgeYears,-5}{h.Cis}";
            Console.WriteLine("  " + Fg(Value) + row + Reset);
            i++;
        }

        if (message != null) Status(message, Hint, "!");
        else Status("Select a function key. Use EXIT (F10) to return to the account input screen.", 189);

        SoftKeys(new[]
        {
            new SoftKey(1, "CHEQUE WDL"),
            new SoftKey(2, "CASH WDL"),
            new SoftKey(3, "TRANSFR MONEY", Active: true),
            new SoftKey(4, "STANDNG ORDER"),
            new SoftKey(5, "CORRECT"),
            new SoftKey(7, "EJECT BOOK"),
            new SoftKey(8, "RECEIPT"),
            new SoftKey(10, "EXIT", IsExit: true),
        });
    }

    // ---- Screen 850: Transfer Money (TW) ----
    private void TransferMoney(Account acct)
    {
        var draft = new TransferDraft
        {
            Name = acct.Holders.Count > 0 ? acct.Holders[0].Name : "",
        };

        if (!PromptAmount(acct, draft)) return;
        if (!PromptToAccount(acct, draft)) return;
        if (!PromptTarget(acct, draft)) return;
        if (!PromptType(acct, draft)) return;
        if (!PromptName(acct, draft)) return;

        DrawTransfer(acct, draft, null, "Review the transfer details below.");
        Status("Press Enter to confirm the transfer. Esc to cancel.", Hint, "?");
        if (!Input.Confirm()) return;

        Bank.Transfer(acct, draft.Amount!.Value);

        DrawTransfer(acct, draft, null, null);
        Status($"Transfer complete. {Money(draft.Amount!.Value)} sent to {draft.ToAccount}. "
            + $"New available balance {Money(acct.AvailableBalance)}.", Ok, "✓");
        Console.WriteLine();
        Console.WriteLine("  " + Fg(Label) + "Press Enter to return to the account details." + Reset);
        Input.Pause();
    }

    private void DrawTransfer(Account acct, TransferDraft d, string? err, string? hint)
    {
        Clear();
        Header("850", "TRANSFER MONEY (TW)");
        SubHeader($"TST2/G   ·   Eff Date: {DateCode(DateTime.Now)}");

        Section("Transfer");
        KeyVal("Transfer From", acct.Display);
        KeyVal("Available Bal", Money(acct.AvailableBalance), 20, Available);
        KeyVal("Amount", d.Amount.HasValue ? Money(d.Amount.Value) : "—", 20, d.Amount.HasValue ? Value : Dim);
        KeyVal("To Account", d.ToAccount ?? "—", 20, d.ToAccount != null ? Value : Dim);

        Section("Target");
        KeyVal("Is Target Account",
            d.Target == null ? "1 = Your Sole/Joint   2 = Someone else's"
                             : (d.Target == "1" ? "1 · Your Sole/Joint Account" : "2 · Someone else's Account"),
            20, d.Target == null ? Dim : Value);
        KeyVal("Account Type",
            d.AccountType == null ? "P = Personal   B = Business"
                                  : (d.AccountType == "P" ? "P · Personal" : "B · Business"),
            20, d.AccountType == null ? Dim : Value);

        Section("Name to be printed on the Transfer Form");
        KeyVal("Name", d.Name is { Length: > 0 } ? d.Name : "—", 20, d.Name is { Length: > 0 } ? Value : Dim);

        if (err != null) Status(err, Error, "✗");
        else if (hint != null) Status(hint, 189);

        SoftKeys(new[] { new SoftKey(10, "EXIT", IsExit: true) });
    }

    private bool PromptAmount(Account acct, TransferDraft d)
    {
        string? err = null;
        while (true)
        {
            DrawTransfer(acct, d, err, "Enter the amount to transfer.");
            err = null;
            var s = Input.Field("Amount  £", null, 12, c => char.IsDigit(c) || c == '.');
            if (s == null) return false;
            if (!decimal.TryParse(s, NumberStyles.Number, Inv, out var amt) || amt <= 0)
            { err = "Enter a valid amount greater than zero."; continue; }
            amt = decimal.Round(amt, 2);
            if (amt > acct.AvailableBalance)
            { err = $"Amount exceeds available balance ({Money(acct.AvailableBalance)})."; continue; }
            d.Amount = amt;
            return true;
        }
    }

    private bool PromptToAccount(Account acct, TransferDraft d)
    {
        string? err = null;
        while (true)
        {
            DrawTransfer(acct, d, err, "Enter the destination account number.");
            err = null;
            var s = Input.Field("To Account", null, 20, char.IsDigit);
            if (s == null) return false;
            s = s.Trim();
            if (s.Length < 6) { err = "Enter a valid destination account number (at least 6 digits)."; continue; }
            d.ToAccount = s;
            return true;
        }
    }

    private bool PromptTarget(Account acct, TransferDraft d)
    {
        string? err = null;
        while (true)
        {
            DrawTransfer(acct, d, err, "Is the target account: 1 (Your Sole/Joint) or 2 (Someone else's)?");
            err = null;
            var s = Input.Field("Is Target Account (1/2)", null, 1, c => c is '1' or '2');
            if (s == null) return false;
            if (s != "1" && s != "2") { err = "Enter 1 or 2."; continue; }
            d.Target = s;
            return true;
        }
    }

    private bool PromptType(Account acct, TransferDraft d)
    {
        string? err = null;
        while (true)
        {
            DrawTransfer(acct, d, err, "Account type: P (Personal) or B (Business)?");
            err = null;
            var s = Input.Field("Account Type (P/B)", null, 1, c => "PBpb".Contains(c));
            if (s == null) return false;
            s = s.ToUpperInvariant();
            if (s != "P" && s != "B") { err = "Enter P or B."; continue; }
            d.AccountType = s;
            return true;
        }
    }

    private bool PromptName(Account acct, TransferDraft d)
    {
        string? err = null;
        while (true)
        {
            DrawTransfer(acct, d, err, "Confirm or edit the name to print on the transfer form.");
            err = null;
            var s = Input.Field("Name on Transfer Form", d.Name, 40, _ => true);
            if (s == null) return false;
            s = s.Trim();
            if (s.Length == 0) { err = "Enter a name for the transfer form."; continue; }
            d.Name = s;
            return true;
        }
    }
}
