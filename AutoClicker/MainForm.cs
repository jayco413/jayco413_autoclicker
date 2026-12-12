namespace AutoClicker;

public class MainForm : Form
{
    private const int HotkeyId = 1;

    private readonly System.Windows.Forms.Timer _clickTimer = new();
    private readonly Label _statusLabel = new();
    private readonly TextBox _hotkeyBox = new();
    private readonly NumericUpDown _intervalBox = new();
    private readonly Button _toggleButton = new();

    private Keys _hotkey = Keys.F6;
    private Keys _hotkeyModifiers = Keys.None;
    private bool _capturingHotkey;
    private bool _hotkeyRegistered;

    public MainForm()
    {
        Text = "AutoClicker";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            Dock = DockStyle.Fill,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _statusLabel.AutoSize = true;
        _statusLabel.Font = new Font(Font.FontFamily, 14f, FontStyle.Bold);
        _statusLabel.Margin = new Padding(3, 3, 3, 12);
        layout.Controls.Add(_statusLabel, 0, 0);
        layout.SetColumnSpan(_statusLabel, 2);

        layout.Controls.Add(MakeLabel("Toggle hotkey:"), 0, 1);
        _hotkeyBox.ReadOnly = true;
        _hotkeyBox.Width = 160;
        _hotkeyBox.Cursor = Cursors.Hand;
        _hotkeyBox.Click += (_, _) => BeginHotkeyCapture();
        _hotkeyBox.KeyDown += HotkeyBox_KeyDown;
        _hotkeyBox.Leave += (_, _) => EndHotkeyCapture();
        layout.Controls.Add(_hotkeyBox, 1, 1);

        layout.Controls.Add(MakeLabel("Interval (ms):"), 0, 2);
        _intervalBox.Minimum = 10;
        _intervalBox.Maximum = 3_600_000;
        _intervalBox.Increment = 100;
        _intervalBox.Value = 1000;
        _intervalBox.Width = 160;
        _intervalBox.ValueChanged += (_, _) => _clickTimer.Interval = (int)_intervalBox.Value;
        layout.Controls.Add(_intervalBox, 1, 2);

        _toggleButton.AutoSize = true;
        _toggleButton.Margin = new Padding(3, 12, 3, 3);
        _toggleButton.Click += (_, _) => ToggleClicking();
        layout.Controls.Add(_toggleButton, 0, 3);
        layout.SetColumnSpan(_toggleButton, 2);

        var hint = MakeLabel("Click the hotkey box, then press a new key combination.");
        hint.ForeColor = SystemColors.GrayText;
        layout.Controls.Add(hint, 0, 4);
        layout.SetColumnSpan(hint, 2);

        Controls.Add(layout);

        _clickTimer.Interval = (int)_intervalBox.Value;
        _clickTimer.Tick += (_, _) => NativeMethods.LeftClick();

        UpdateUi();
    }

    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
    };

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterCurrentHotkey();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _clickTimer.Stop();
        UnregisterCurrentHotkey();
        base.OnFormClosing(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
        {
            ToggleClicking();
            return;
        }
        base.WndProc(ref m);
    }

    private void ToggleClicking()
    {
        if (_clickTimer.Enabled)
            _clickTimer.Stop();
        else
            _clickTimer.Start();
        UpdateUi();
    }

    private void RegisterCurrentHotkey()
    {
        uint mods = HotkeyText.ToNativeModifiers(_hotkeyModifiers);
        _hotkeyRegistered = NativeMethods.RegisterHotKey(Handle, HotkeyId, mods, (uint)_hotkey);
        if (!_hotkeyRegistered)
        {
            MessageBox.Show(this,
                $"Could not register hotkey {FormatHotkey()}. It may already be in use by another application.",
                "AutoClicker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        UpdateUi();
    }

    private void UnregisterCurrentHotkey()
    {
        if (_hotkeyRegistered)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
            _hotkeyRegistered = false;
        }
    }

    private void BeginHotkeyCapture()
    {
        if (_capturingHotkey) return;
        _capturingHotkey = true;
        // Unregister while capturing so pressing the current hotkey doesn't toggle clicking.
        UnregisterCurrentHotkey();
        _hotkeyBox.Text = "Press a key...";
    }

    private void EndHotkeyCapture()
    {
        if (!_capturingHotkey) return;
        _capturingHotkey = false;
        RegisterCurrentHotkey();
    }

    private void HotkeyBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_capturingHotkey) return;
        e.SuppressKeyPress = true;

        // Wait for a non-modifier key.
        if (HotkeyText.IsModifierOnly(e.KeyCode))
            return;

        if (e.KeyCode != Keys.Escape)
        {
            _hotkey = e.KeyCode;
            _hotkeyModifiers = e.Modifiers;
        }
        EndHotkeyCapture();
        ActiveControl = null;
    }

    private string FormatHotkey() => HotkeyText.Format(_hotkey, _hotkeyModifiers);

    private void UpdateUi()
    {
        bool running = _clickTimer.Enabled;
        _statusLabel.Text = running ? "● Clicking" : "○ Stopped";
        _statusLabel.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        _toggleButton.Text = running ? $"Stop ({FormatHotkey()})" : $"Start ({FormatHotkey()})";
        if (!_capturingHotkey)
            _hotkeyBox.Text = FormatHotkey() + (_hotkeyRegistered ? "" : "  (not registered)");
    }
}
