using System.Text;

namespace Teller;

public static class Input
{
    private static bool R => Console.IsInputRedirected;

    // Waits for a function-key selection. Returns the F-number (1..12),
    // or 0 for EXIT/Escape. Digits also work (1..9, 0 = 10) for terminals
    // that don't forward function keys.
    public static int FunctionKey()
    {
        if (R)
        {
            while (true)
            {
                var l = Console.ReadLine();
                if (l == null) return 0;
                l = l.Trim().ToUpperInvariant();
                if (l == "" || l == "ESC" || l == "EXIT" || l == "Q") return 0;
                if (l.StartsWith("F") && int.TryParse(l.Substring(1), out var fn)) return fn;
                if (int.TryParse(l, out var d)) return d == 0 ? 10 : d;
            }
        }

        while (true)
        {
            var k = Console.ReadKey(true);
            if (k.Key == ConsoleKey.Escape) return 0;
            if (k.Key >= ConsoleKey.F1 && k.Key <= ConsoleKey.F12)
                return (int)k.Key - (int)ConsoleKey.F1 + 1;
            if (char.IsDigit(k.KeyChar)) { int d = k.KeyChar - '0'; return d == 0 ? 10 : d; }
            if (k.KeyChar is 'q' or 'Q') return 0;
        }
    }

    // Reads a text field inline. Returns the entered string, or null if the
    // teller pressed Escape (cancel / go back).
    public static string? Field(string prompt, string? initial, int max, Func<char, bool> filter)
    {
        Console.Write(Ui.Prompt(prompt));

        if (R)
        {
            var l = Console.ReadLine();
            Console.Write(Ui.Reset);
            if (l == null) return null;
            var t = l.Trim();
            if (t.ToUpperInvariant() is "ESC" or "<ESC>" or "F10") return null;
            var filtered = new string(t.Where(filter).ToArray());
            if (filtered.Length > max) filtered = filtered.Substring(0, max);
            return filtered;
        }

        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(initial))
        {
            sb.Append(initial);
            Console.Write(initial);
        }

        while (true)
        {
            var k = Console.ReadKey(true);
            if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); Console.Write(Ui.Reset); return sb.ToString(); }
            if (k.Key == ConsoleKey.Escape || k.Key == ConsoleKey.F10) { Console.WriteLine(); Console.Write(Ui.Reset); return null; }
            if (k.Key == ConsoleKey.Backspace)
            {
                if (sb.Length > 0) { sb.Length--; Console.Write("\b \b"); }
                continue;
            }
            char c = k.KeyChar;
            if (c == '\0' || char.IsControl(c)) continue;
            if (sb.Length >= max) continue;
            if (!filter(c)) continue;
            sb.Append(c);
            Console.Write(c);
        }
    }

    // Enter = confirm (true), Escape = cancel (false).
    public static bool Confirm()
    {
        if (R)
        {
            var l = Console.ReadLine();
            if (l == null) return false;
            var t = l.Trim().ToUpperInvariant();
            return !(t is "ESC" or "<ESC>" or "N" or "NO" or "CANCEL");
        }

        while (true)
        {
            var k = Console.ReadKey(true);
            if (k.Key == ConsoleKey.Enter) return true;
            if (k.Key == ConsoleKey.Escape || k.Key == ConsoleKey.F10) return false;
        }
    }

    public static void Pause()
    {
        if (R) { Console.ReadLine(); return; }
        Console.ReadKey(true);
    }
}
