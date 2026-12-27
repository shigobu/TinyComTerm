using System.CommandLine;
using System.IO.Ports;
using System.Runtime.CompilerServices;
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
    private extern static uint GetConsoleOutputCP();

    [DllImport("Kernel32.dll")]
    private extern static bool SetConsoleCP(uint wCodePageID);

    [DllImport("Kernel32.dll")]
    private extern static uint GetConsoleCP();

    private const uint STD_INPUT_HANDLE = unchecked((uint)-10);
    private const uint STD_OUTPUT_HANDLE = unchecked((uint)-11);
    private const uint ENABLE_VIRTUAL_TERMINAL_INPUT = 0x0200;
    private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

    private static volatile bool _exiting = false;

    static int Main(string[] args)
    {
        RootCommand rootCommand = new("TinyComTerm");

        Argument<string> portName = new Argument<string>("PortName")
        {
            Description = "Port Name",
            Arity = ArgumentArity.ZeroOrOne
        };
        rootCommand.Arguments.Add(portName);

        Option<int> baud = new Option<int>("--baud", "-b")
        {
            Description = "Baud rate.",
            DefaultValueFactory = argumentResult => 115200
        };
        rootCommand.Options.Add(baud);

        Option<bool> list = new Option<bool>("--list", "-l")
        {
            Description = "List available serial ports and exit.",
        };
        rootCommand.Options.Add(list);

        rootCommand.Validators.Add(result =>
        {
            if (!result.GetValue(list) && result.GetValue(portName) is null)
            {
                result.AddError("Port name is required unless --list is specified.");
            }
        });

        rootCommand.SetAction(parseResult =>
        {
            if (parseResult.GetValue(list))
            {
                foreach (string name in SerialPort.GetPortNames())
                {
                    Console.WriteLine(name);
                }
                return 0;
            }

            string? port = parseResult.GetValue(portName);
            if (port is null)
            {
                Console.Error.WriteLine("Port name is required. Use --list to show available ports.");
                return 1;
            }

            return TinyComTermMain(port, parseResult.GetValue(baud));
        });

        ParseResult parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();

    }

    private static int TinyComTermMain(string portName, int baud)
    {
        Console.TreatControlCAsInput = true;

        IntPtr stdIn = GetStdHandle(STD_INPUT_HANDLE);
        GetConsoleMode(stdIn, out uint inMode);
        SetConsoleMode(stdIn, inMode | ENABLE_VIRTUAL_TERMINAL_INPUT);

        IntPtr stdOut = GetStdHandle(STD_OUTPUT_HANDLE);
        GetConsoleMode(stdOut, out uint outMode);
        SetConsoleMode(stdOut, outMode | ENABLE_VIRTUAL_TERMINAL_PROCESSING);

        uint outCP = GetConsoleOutputCP();
        uint CP = GetConsoleCP();

        SetConsoleOutputCP((uint)Encoding.UTF8.CodePage);
        SetConsoleCP((uint)Encoding.UTF8.CodePage);

        try
        {
            Console.WriteLine("TinyComTerm");

            SerialPort serialPort = new SerialPort(portName, baud, Parity.None, 8, StopBits.One);
            try
            {
                serialPort.Open();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to open {portName}: {ex.Message}");
                return 1;
            }

            Console.WriteLine($"Connected: {portName}, {baud} bps");
            Console.WriteLine("Press Ctrl + ] to exit.");

            Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        if (key.KeyChar == '\u001d') // Ctrl+]
                        {
                            _exiting = true;
                            serialPort.Close();
                            return;
                        }
                        serialPort.Write(key.KeyChar.ToString());
                    }
                }
                catch (Exception)
                {
                    // ポートが切れたときの書き込み失敗は、受信側で処理する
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
            catch (Exception) when (_exiting)
            {
                // Ctrl+] で閉じたときの例外は正常終了として扱う
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.Error.WriteLine($"Connection lost: {ex.Message}");
                return 1;
            }

            Console.WriteLine();
            Console.WriteLine("Disconnected.");
            return 0;
        }
        finally
        {
            SetConsoleMode(stdIn, inMode);
            SetConsoleMode(stdOut, outMode);

            SetConsoleOutputCP(outCP);
            SetConsoleCP(CP);
        }
    }
}