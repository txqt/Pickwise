using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Pickwise.Services;

/// <summary>
/// System-wide hotkey registered on the main window handle.
/// </summary>
public sealed class GlobalHotkey : IDisposable
{
    public const uint ModControl = 0x0002;
    public const uint ModShift = 0x0004;
    public const uint KeyA = 0x41;

    private const int HotkeyId = 0x5049;
    private const int WmHotkey = 0x0312;

    private readonly TopLevel _topLevel;
    private readonly uint _modifiers;
    private readonly uint _virtualKey;
    private readonly Action _onPressed;
    private readonly Win32Properties.CustomWndProcHookCallback _hook;
    private nint _handle;
    private bool _hooked;
    private bool _registered;

    public GlobalHotkey(TopLevel topLevel, uint modifiers, uint virtualKey, Action onPressed)
    {
        _topLevel = topLevel;
        _modifiers = modifiers;
        _virtualKey = virtualKey;
        _onPressed = onPressed;
        _hook = Hook;
    }

    public bool TryRegister()
    {
        if (!OperatingSystem.IsWindows()
            || _hooked
            || _topLevel.TryGetPlatformHandle()?.Handle is not { } handle
            || handle == nint.Zero)
        {
            return false;
        }

        _handle = handle;
        Win32Properties.AddWndProcHookCallback(_topLevel, _hook);
        _hooked = true;
        _registered = RegisterHotKey(_handle, HotkeyId, _modifiers, _virtualKey);
        return _registered;
    }

    private nint Hook(nint hWnd, uint msg, nint wParam, nint lParam, ref bool handled)
    {
        if (msg == WmHotkey && wParam == HotkeyId)
        {
            _onPressed();
            handled = true;
        }

        return nint.Zero;
    }

    public void Dispose()
    {
        if (_registered)
        {
            UnregisterHotKey(_handle, HotkeyId);
            _registered = false;
        }

        if (_hooked)
        {
            Win32Properties.RemoveWndProcHookCallback(_topLevel, _hook);
            _hooked = false;
        }
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(nint hWnd, int id);
}
