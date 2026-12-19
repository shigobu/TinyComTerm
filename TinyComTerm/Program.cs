using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Text;

internal class Program
{
    [DllImport("Kernel32.dll")]
    private extern static bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("Kernel32.dll")]
    private extern static bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    [DllImport("Kernel32.dll")]
    private extern static IntPtr GetStdHandle(uint nStdHandle);

    [DllImport("Kernel32.dll")]
    private extern static bool SetConsoleOutputCP(uint wCodePageID);

    [DllImport("Kernel32.dll")]
    private extern static bool SetConsoleCP(uint wCodePageID);

    private const uint STD_INPUT_HANDLE = unchecked((uint)-10);
    private const uint STD_OUTPUT_HANDLE = unchecked((uint)-11);
    private const uint ENABLE_VIRTUAL_TERMINAL_INPUT = 0x0200;
    private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

    static void Main(string[] args)
    {
        Console.TreatControlCAsInput = true;

        IntPtr stdIn = GetStdHandle(STD_INPUT_HANDLE);
        GetConsoleMode(stdIn, out uint lpMode);
        SetConsoleMode(stdIn, lpMode | ENABLE_VIRTUAL_TERMINAL_INPUT);

        IntPtr stdOut = GetStdHandle(STD_OUTPUT_HANDLE);
        GetConsoleMode(stdOut, out lpMode);
        SetConsoleMode(stdOut, lpMode | ENABLE_VIRTUAL_TERMINAL_PROCESSING);

        SetConsoleOutputCP(65001);
        SetConsoleCP(65001);

        Console.WriteLine("TinyComTerm");
        Console.WriteLine("Press Ctrl + ] to exit.");

        SerialPort serialPort = new SerialPort("COM1", 57600, Parity.None, 8, StopBits.One);
        serialPort.Open();

        Task.Run(() =>
        {
            while (true)
            {
                ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
                if (consoleKeyInfo.KeyChar == '\u001d') // Ctrl+]
                {
                    serialPort.Close();
                    return;
                }
                serialPort.Write("" + consoleKeyInfo.KeyChar);
            }
        });

        try
        {
            var stdout = Console.OpenStandardOutput();
            var buf = new byte[4096];
            var serialStream = serialPort.BaseStream;
            while (serialPort.IsOpen)
            {
                int n = serialStream.Read(buf, 0, buf.Length);
                if (n > 0) 
                { 
                    stdout.Write(buf, 0, n);
                    stdout.Flush(); 
                }
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine();
            Console.WriteLine("Disconnected.");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine(ex.Message);
        }
    }
}