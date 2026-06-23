using System.Text;
using Teller;

try { Console.OutputEncoding = Encoding.UTF8; } catch { /* ignore */ }
try { Console.CursorVisible = true; } catch { /* redirected */ }

try
{
    new App().Run();
}
finally
{
    Console.Write(Ui.Reset);
    Ui.Clear();
    Console.WriteLine();
    Console.WriteLine("  " + Ui.Fg(Ui.Accent) + "Session ended. Thank you." + Ui.Reset);
    Console.WriteLine();
}
