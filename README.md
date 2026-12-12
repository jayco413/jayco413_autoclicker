# AutoClicker

[![CI](https://github.com/jayco413/jayco413_autoclicker/actions/workflows/ci.yml/badge.svg)](https://github.com/jayco413/jayco413_autoclicker/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A tiny Windows auto clicker. Press a global hotkey and it left-clicks at the current mouse position at a
fixed interval until you press the hotkey again.

## Why

Most auto clickers are bundled with ads, installers or features nobody needs. This one is a single
small window, about 250 lines of C#, with no installer, no network access and no settings files.

## Features

- **Global toggle hotkey**: works while any other window has focus. Default `F6`; click the hotkey box and
  press any key, optionally with Ctrl, Alt and/or Shift. `Esc` cancels the change.
- **Interval** from 10 ms to 3,600,000 ms (1 hour), in milliseconds.
- **Always on top**, with a large Clicking / Stopped indicator.
- Clicks are sent with the Win32 `SendInput` API at the current cursor position.

## Install

1. Download `AutoClicker-<version>-win-x64.zip` from the
   [latest release](https://github.com/jayco413/jayco413_autoclicker/releases/latest).
2. Optionally verify it against the `.sha256` file next to it.
3. Unzip anywhere and run `AutoClicker.exe`. The build is self-contained; no .NET install is needed.

Requires Windows 10 or later, x64.

## Usage

1. Start `AutoClicker.exe`.
2. Set the interval in milliseconds.
3. Move the mouse where you want the clicks and press the hotkey (`F6` by default) to start.
4. Press the hotkey again (or click **Stop**) to stop.

If the hotkey is already taken by another program, AutoClicker shows a warning and the hotkey box says
`(not registered)`; pick another key.

> Note: Windows does not let a normal program send input to windows of programs running as administrator.
> Run AutoClicker elevated if you need to click into an elevated program.

## Build from source

Requirements: Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/jayco413/jayco413_autoclicker.git
cd jayco413_autoclicker
dotnet build -c Release
dotnet test -c Release
dotnet run --project AutoClicker
```

Publish a self-contained single-file build like the release does:

```powershell
dotnet publish AutoClicker/AutoClicker.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o publish
```

## Project layout

| Path | What |
|---|---|
| `AutoClicker/` | The WinForms app (`MainForm`, Win32 interop in `NativeMethods`, hotkey helpers in `HotkeyText`). |
| `tests/AutoClicker.Tests/` | xUnit tests. |
| `.github/workflows/` | CI (build + test) and the tag-triggered release. |

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) and the
[Code of Conduct](CODE_OF_CONDUCT.md). Report security issues privately as described in
[SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE) © Slade Digital, LLC
