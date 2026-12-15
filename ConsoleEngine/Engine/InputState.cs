using System.Runtime.InteropServices;

namespace ConsoleEngine;

public enum GameAction
{
    Left,
    Right,
    Up,
    Down,
    Confirm,
    Cancel,
    Action,
    SubAction,
    Pause,
    Slot1,
    Slot2,
    Slot3,
    Slot4,
    Shovel,
    DevToggle
}

public static class VKey
{
    public const int Shift = 0x10;
    public const int Control = 0x11;
    public const int Escape = 0x1B;
    public const int Space = 0x20;
    public const int Enter = 0x0D;
    public const int Left = 0x25;
    public const int Up = 0x26;
    public const int Right = 0x27;
    public const int Down = 0x28;
    public const int D1 = 0x31;
    public const int D2 = 0x32;
    public const int D3 = 0x33;
    public const int D4 = 0x34;
    public const int Num1 = 0x61;
    public const int Num2 = 0x62;
    public const int Num3 = 0x63;
    public const int Num4 = 0x64;
    public const int A = 0x41;
    public const int C = 0x43;
    public const int D = 0x44;
    public const int J = 0x4A;
    public const int P = 0x50;
    public const int S = 0x53;
    public const int W = 0x57;
    public const int X = 0x58;
    public const int Z = 0x5A;
}

public sealed class InputState
{
    private const int STD_INPUT_HANDLE = -10;
    private const ushort KEY_EVENT = 0x0001;

    [StructLayout(LayoutKind.Explicit)]
    private struct INPUT_RECORD
    {
        [FieldOffset(0)] public ushort EventType;
        [FieldOffset(4)] public KEY_EVENT_RECORD KeyEvent;
    }

    [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
    private struct KEY_EVENT_RECORD
    {
        [FieldOffset(0)] public int bKeyDown;
        [FieldOffset(4)] public ushort wRepeatCount;
        [FieldOffset(6)] public ushort wVirtualKeyCode;
        [FieldOffset(8)] public ushort wVirtualScanCode;
        [FieldOffset(10)] public char UnicodeChar;
        [FieldOffset(12)] public uint dwControlKeyState;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetNumberOfConsoleInputEvents(IntPtr hConsoleInput, out uint lpcNumberOfEvents);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool ReadConsoleInput(
        IntPtr hConsoleInput,
        [Out] INPUT_RECORD[] lpBuffer,
        uint nLength,
        out uint lpNumberOfEventsRead);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private readonly IntPtr _inHandle;
    private readonly INPUT_RECORD[] _eventBuffer = new INPUT_RECORD[128];
    private readonly Dictionary<GameAction, List<int>> _bindings = new();
    private readonly HashSet<int> _downKeys = new();

    private readonly Dictionary<GameAction, bool> _isDown = new();
    private readonly Dictionary<GameAction, bool> _wasPressed = new();
    private readonly Dictionary<GameAction, bool> _wasReleased = new();
    private readonly Dictionary<GameAction, float> _heldTime = new();
    private readonly Dictionary<GameAction, float> _repeatTimer = new();

    public InputState()
    {
        _inHandle = GetStdHandle(STD_INPUT_HANDLE);
        foreach (GameAction action in Enum.GetValues<GameAction>())
        {
            _bindings[action] = new List<int>();
            _isDown[action] = false;
            _wasPressed[action] = false;
            _wasReleased[action] = false;
            _heldTime[action] = 0f;
            _repeatTimer[action] = 0f;
        }
    }

    public void Bind(GameAction action, params int[] virtualKeys) =>
        _bindings[action].AddRange(virtualKeys);

    public void BindDefaults()
    {
        Bind(GameAction.Left, VKey.Left, VKey.A);
        Bind(GameAction.Right, VKey.Right, VKey.D);
        Bind(GameAction.Up, VKey.Up, VKey.W);
        Bind(GameAction.Down, VKey.Down, VKey.S);
        Bind(GameAction.Confirm, VKey.Enter, VKey.Space);
        Bind(GameAction.Cancel, VKey.Escape, VKey.X);
        Bind(GameAction.Action, VKey.Space, VKey.Z);
        Bind(GameAction.SubAction, VKey.Shift, VKey.X);
        Bind(GameAction.Pause, VKey.Escape, VKey.P);
        Bind(GameAction.Slot1, VKey.D1, VKey.Num1);
        Bind(GameAction.Slot2, VKey.D2, VKey.Num2);
        Bind(GameAction.Slot3, VKey.D3, VKey.Num3);
        Bind(GameAction.Slot4, VKey.D4, VKey.Num4);
        Bind(GameAction.Shovel, VKey.C);
        Bind(GameAction.DevToggle, VKey.J);
    }

    public void Update(float dt)
    {
        if (GetNumberOfConsoleInputEvents(_inHandle, out uint numEvents) && numEvents > 0)
        {
            uint toRead = Math.Min(numEvents, (uint)_eventBuffer.Length);
            if (ReadConsoleInput(_inHandle, _eventBuffer, toRead, out uint readCount))
            {
                for (int i = 0; i < readCount; i++)
                {
                    if (_eventBuffer[i].EventType == KEY_EVENT)
                    {
                        var ke = _eventBuffer[i].KeyEvent;
                        if (ke.bKeyDown != 0)
                            _downKeys.Add(ke.wVirtualKeyCode);
                        else
                            _downKeys.Remove(ke.wVirtualKeyCode);
                    }
                }
            }
        }

        if (_downKeys.Count > 0)
        {
            List<int>? toRemove = null;
            foreach (int vk in _downKeys)
            {
                if ((GetAsyncKeyState(vk) & 0x8000) == 0)
                {
                    toRemove ??= new List<int>();
                    toRemove.Add(vk);
                }
            }
            if (toRemove != null)
            {
                foreach (int vk in toRemove) _downKeys.Remove(vk);
            }
        }

        foreach (GameAction action in Enum.GetValues<GameAction>())
        {
            bool currentlyDown = false;
            foreach (int vk in _bindings[action])
            {
                if (_downKeys.Contains(vk))
                {
                    currentlyDown = true;
                    break;
                }
            }

            bool prevDown = _isDown[action];
            _wasPressed[action] = currentlyDown && !prevDown;
            _wasReleased[action] = !currentlyDown && prevDown;
            _isDown[action] = currentlyDown;

            if (currentlyDown)
            {
                _heldTime[action] += dt;
            }
            else
            {
                _heldTime[action] = 0f;
                _repeatTimer[action] = 0f;
            }
        }
    }

    public bool IsDown(GameAction action) => _isDown[action];
    public bool WasPressed(GameAction action) => _wasPressed[action];
    public bool WasReleased(GameAction action) => _wasReleased[action];
    public float HeldTime(GameAction action) => _heldTime[action];

    public bool Repeat(GameAction action, float delay, float interval)
    {
        if (!_isDown[action]) return false;
        if (_wasPressed[action])
        {
            _repeatTimer[action] = delay;
            return true;
        }
        if (_heldTime[action] >= _repeatTimer[action])
        {
            _repeatTimer[action] += interval;
            return true;
        }
        return false;
    }

    public (float X, float Y) MoveAxis()
    {
        float x = (IsDown(GameAction.Right) ? 1f : 0f) - (IsDown(GameAction.Left) ? 1f : 0f);
        float y = (IsDown(GameAction.Down) ? 1f : 0f) - (IsDown(GameAction.Up) ? 1f : 0f);
        float lenSq = x * x + y * y;
        if (lenSq > 1f)
        {
            float inv = 1f / MathF.Sqrt(lenSq);
            x *= inv;
            y *= inv;
        }
        return (x, y);
    }
}
