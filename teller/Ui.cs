using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Teller;

public static class Ui
{
    public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public const string Reset = "\u001b[0m";
    public const string FgDefault = "\u001b[39m";
    public const string Bold = "\u001b[1m";
    public const string BoldOff = "\u001b[22m";

    // Palette (256-colour)
    public const int HeaderBg = 17;   // navy
    public const int KeyBg = 24;       // blue
    public const int ExitBg = 52;      // dark red
    public const int Accent = 153;     // light blue
    public const int Label = 245;      // grey
    public const int Value = 231;      // white
    public const int Available = 123;  // cyan
    public const int Dim = 240;        // dim grey
    public const int Error = 203;      // red
    public const int Ok = 78;          // green
    public const int Hint = 221;       // amber

    public static string Fg(int n) => $"\u001b[38;5;{n}m";
    public static string Bg(int n) => $"\u001b[48;5;{n}m";

    private static readonly Regex AnsiRx = new("\u001b\\[[0-9;]*m", RegexOptions.Compiled);
    public static string Visible(string s) => AnsiRx.Replace(s, "");

    public static int Width()
    {
        int w = 0;
        try { w = Console.WindowWidth; } catch { /* redirected */ }
        if (w <= 0) w = 100;
        return Math.Clamp(w, 60, 120);
    }

    public static void Clear()
    {
        try { Console.Clear(); }
        catch { Console.Write("\u001b[2J\u001b[H"); }
    }

    public static string DateCode(DateTime d) =>
        d.ToString("ddMMMyyyy", Inv).ToUpperInvariant();

    public static string Money(decimal v) =>
        (v < 0 ? "-£" : "£") + Math.Abs(v).ToString("N2", Inv);

    private static string Bar(string left, string right, int bg)
    {
        int width = Width();
        int lv = Visible(left).Length;
        int rv = Visible(right).Length;
        int gap = Math.Max(1, width - lv - rv);
        return Bg(bg) + left + new string(' ', gap) + right + Reset;
    }

    public static void Header(string screenId, string title)
    {
        string left = Bold + Fg(Value) + $" SCREEN {screenId} " + BoldOff + Fg(Accent) + "│ " + Fg(Value) + title;
        string right = Fg(189) + $"DATE:{DateCode(DateTime.Now)}" + Fg(Value) + "   ONLINE   04 ";
        Console.WriteLine(Bar(left, right, HeaderBg));
    }

    public static void SubHeader(string text)
    {
        Console.WriteLine(" " + Fg(Label) + text + Reset);
    }

    public static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine("  " + Fg(Accent) + "▌ " + Fg(252) + Bold + title + Reset);
    }

    public static void KeyVal(string label, string value, int labelWidth = 20, int valueColor = Value)
    {
        Console.WriteLine("    " + Fg(Label) + label.PadRight(labelWidth) + FgDefault
            + Fg(valueColor) + value + Reset);
    }

    public static void Line(string text, int color = Value)
    {
        Console.WriteLine("    " + Fg(color) + text + Reset);
    }

    public static void Status(string text, int color = 189, string icon = "›")
    {
        Console.WriteLine();
        Console.WriteLine(" " + Fg(color) + icon + " " + text + Reset);
    }

    public static void SoftKeys(IEnumerable<SoftKey> keys)
    {
        int width = Width();
        Console.WriteLine();
        int lineVis = 0;
        bool first = true;
        foreach (var k in keys)
        {
            string plain = $" F{k.F} {k.Label} ";
            int len = plain.Length;

            string chip;
            if (k.IsExit)
                chip = Bg(ExitBg) + Bold + Fg(Value) + $" F{k.F} " + BoldOff + Fg(Value) + k.Label + " " + Reset;
            else if (k.Active)
                chip = Bg(KeyBg) + Bold + Fg(159) + $" F{k.F} " + BoldOff + Fg(Value) + k.Label + " " + Reset;
            else
                chip = Fg(Dim) + $" F{k.F} {k.Label} " + FgDefault;

            int sep = first ? 0 : 1;
            if (lineVis + sep + len > width)
            {
                Console.WriteLine();
                lineVis = 0;
                sep = 0;
                first = true;
            }
            if (sep == 1) { Console.Write(" "); lineVis += 1; }
            Console.Write(chip);
            lineVis += len;
            first = false;
        }
        Console.WriteLine(Reset);
    }

    public static string Prompt(string label) =>
        "\n  " + Fg(Accent) + "❯ " + Fg(252) + label + "  " + Fg(Value);
}
