using System.Windows.Forms;
using AutoClicker;
using Xunit;

namespace AutoClicker.Tests;

public class HotkeyTextTests
{
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint ModNoRepeat = 0x4000;

    [Fact]
    public void Format_KeyWithoutModifiers_IsKeyName()
    {
        Assert.Equal("F6", HotkeyText.Format(Keys.F6, Keys.None));
    }

    [Fact]
    public void Format_ModifiersAreListedInCtrlAltShiftOrder()
    {
        Assert.Equal("Ctrl + Alt + Shift + A", HotkeyText.Format(Keys.A, Keys.Shift | Keys.Alt | Keys.Control));
    }

    [Theory]
    [InlineData(Keys.None, ModNoRepeat)]
    [InlineData(Keys.Control, ModNoRepeat | ModControl)]
    [InlineData(Keys.Alt, ModNoRepeat | ModAlt)]
    [InlineData(Keys.Shift, ModNoRepeat | ModShift)]
    [InlineData(Keys.Control | Keys.Alt | Keys.Shift, ModNoRepeat | ModControl | ModAlt | ModShift)]
    public void ToNativeModifiers_MapsEachModifierAndAlwaysSetsNoRepeat(Keys modifiers, uint expected)
    {
        Assert.Equal(expected, HotkeyText.ToNativeModifiers(modifiers));
    }

    [Theory]
    [InlineData(Keys.ControlKey, true)]
    [InlineData(Keys.ShiftKey, true)]
    [InlineData(Keys.Menu, true)]
    [InlineData(Keys.LWin, true)]
    [InlineData(Keys.RWin, true)]
    [InlineData(Keys.F6, false)]
    [InlineData(Keys.Escape, false)]
    public void IsModifierOnly_IdentifiesModifierKeys(Keys key, bool expected)
    {
        Assert.Equal(expected, HotkeyText.IsModifierOnly(key));
    }
}
