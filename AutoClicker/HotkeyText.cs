namespace AutoClicker;

/// <summary>
/// Pure helpers for the toggle hotkey: display text and the modifier flags passed to RegisterHotKey.
/// </summary>
public static class HotkeyText
{
    /// <summary>Formats a hotkey as shown in the UI, for example <c>Ctrl + Shift + F6</c>.</summary>
    public static string Format(Keys key, Keys modifiers)
    {
        var parts = new List<string>();
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        parts.Add(key.ToString());
        return string.Join(" + ", parts);
    }

    /// <summary>Maps WinForms modifier keys to the Win32 <c>MOD_*</c> flags, always including <c>MOD_NOREPEAT</c>.</summary>
    public static uint ToNativeModifiers(Keys modifiers)
    {
        uint mods = NativeMethods.MOD_NOREPEAT;
        if (modifiers.HasFlag(Keys.Control)) mods |= NativeMethods.MOD_CONTROL;
        if (modifiers.HasFlag(Keys.Alt)) mods |= NativeMethods.MOD_ALT;
        if (modifiers.HasFlag(Keys.Shift)) mods |= NativeMethods.MOD_SHIFT;
        return mods;
    }

    /// <summary>True for keys that are only modifiers and cannot be a hotkey on their own.</summary>
    public static bool IsModifierOnly(Keys keyCode) =>
        keyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin;
}
