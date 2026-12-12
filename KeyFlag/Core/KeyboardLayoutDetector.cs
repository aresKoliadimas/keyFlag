using System.Runtime.InteropServices;

namespace KeyFlag.Core;

/// <summary>Reads the HKL assigned to the foreground window's input thread.</summary>
public sealed class KeyboardLayoutDetector
{
    private const ushort GreekGreece = 0x0408;
    private const ushort EnglishUnitedStates = 0x0409;

    public KeyboardLayoutInfo Detect()
    {
        var foregroundWindow = GetForegroundWindow();
        if (foregroundWindow == IntPtr.Zero)
            return KeyboardLayoutInfo.Unknown(0);

        var threadId = GetWindowThreadProcessId(foregroundWindow, out _);
        if (threadId == 0)
            return KeyboardLayoutInfo.Unknown(0);

        var layout = GetKeyboardLayout(threadId);
        var languageId = unchecked((ushort)(layout.ToInt64() & 0xFFFF));

        return languageId switch
        {
            GreekGreece => new(languageId, "Greek (Greece)", "GR"),
            EnglishUnitedStates => new(languageId, "English (United States)", "US"),
            _ => KeyboardLayoutInfo.Unknown(languageId)
        };
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    private static extern IntPtr GetKeyboardLayout(uint idThread);
}
