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

        SerialPort serialPort = new SerialPort("COM1", 57600, Parity.None, 8, StopBits.One);
        serialPort.Encoding = Encoding.UTF8;
        serialPort.Open();

        Task.Run(() =>
        {
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
                    serialPort.Write("" + consoleKeyInfo.KeyChar);
                }
            }
        });

        char[] chars = new char[5];
        int a = 0;
        while (true)
        {
            try
            {
                int receiveChar = serialPort.ReadChar();
                if (receiveChar != -1)
                {
                    char c = (char)receiveChar;
                    Console.Write(c);
                }
            }
            catch (Exception)
            {
                // 例外握りつぶし
            }
        }
    }
}