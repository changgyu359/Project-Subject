using System.Runtime.InteropServices;
using System.Text;

namespace ConsoleEngine;

public sealed class Terminal : IDisposable
{
    private const int STD_INPUT_HANDLE = -10;
    private const int STD_OUTPUT_HANDLE = -11;
    private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;
    private const uint ENABLE_QUICK_EDIT_MODE = 0x0040;
    private const uint ENABLE_EXTENDED_FLAGS = 0x0080;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    [DllImport("winmm.dll")]
    private static extern uint timeBeginPeriod(uint uPeriod);

    [DllImport("winmm.dll")]
    private static extern uint timeEndPeriod(uint uPeriod);

    private readonly IntPtr _inHandle;
    private readonly IntPtr _outHandle;
    private readonly uint _origInMode;
    private readonly uint _origOutMode;
    private readonly Encoding _origOutEncoding;
    private readonly Stream _stdout;
    private bool _disposed;

    public Terminal()
    {
        timeBeginPeriod(1);
        _origOutEncoding = Console.OutputEncoding;
        Console.OutputEncoding = Encoding.UTF8;
        Console.TreatControlCAsInput = false;

        _inHandle = GetStdHandle(STD_INPUT_HANDLE);
        _outHandle = GetStdHandle(STD_OUTPUT_HANDLE);

        GetConsoleMode(_inHandle, out _origInMode);
        GetConsoleMode(_outHandle, out _origOutMode);

        // RENDER-5: Disable Quick Edit Mode
        uint newInMode = (_origInMode & ~ENABLE_QUICK_EDIT_MODE) | ENABLE_EXTENDED_FLAGS;
        SetConsoleMode(_inHandle, newInMode);

        // RENDER-4: Enable VT Processing & Alternate Screen Buffer
        uint newOutMode = _origOutMode | ENABLE_VIRTUAL_TERMINAL_PROCESSING;
        SetConsoleMode(_outHandle, newOutMode);

        _stdout = Console.OpenStandardOutput();
        WriteRaw("\e[?1049h\e[?25l");
    }

    public void WriteBytes(byte[] buffer, int count)
    {
        _stdout.Write(buffer, 0, count);
        _stdout.Flush();
    }

    private void WriteRaw(string seq)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(seq);
        _stdout.Write(bytes, 0, bytes.Length);
        _stdout.Flush();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        try
        {
            WriteRaw("\e[0m\e[?25h\e[?1049l");
            SetConsoleMode(_inHandle, _origInMode);
            SetConsoleMode(_outHandle, _origOutMode);
            Console.OutputEncoding = _origOutEncoding;
        }
        catch
        {
        }
        finally
        {
            timeEndPeriod(1);
        }
    }
}
