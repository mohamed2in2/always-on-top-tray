# Always-On-Top Tray Panel (Windows C# / Win32)

A zero-dependency native Windows system tray utility (~25 KB `.exe`) that lets you pin **any** open application Always on Top while guaranteeing the tray panel itself always rises above pinned windows so you can disable them at any time.

## Features
- **Always reachable above pinned apps:** Automatically excludes itself from pinning and asserts Z-order strictly above any `HWND_TOPMOST` window when opened.
- **One-click Pin / Disable & Disable All:** Real-time `WS_EX_TOPMOST` inspection (detects windows pinned externally too), pinned apps sorted to the top, live search filter, and one-click `Disable All`.
- **Zero-hook Drag-to-Pick (`+ Pick`):** Hold and drag onto any window across monitors to toggle Always-on-Top without global keyboard/mouse hooks.
- **Stay mode & Global Hotkeys:** Auto-hides like a native taskbar flyout or stays floating (`Stay`), plus `Ctrl+Alt+T` (toggle active window), `Ctrl+Alt+P` (open/hide panel), and `Ctrl+Alt+U` (disable all).
- **High-DPI & Windows 11 native styling:** Per-monitor DPI awareness, DWM rounded dark border, non-focus-stealing toast confirmations, Administrator elevation helper, and Windows Startup toggle.

## Build (Zero External Dependencies)
Uses the built-in .NET Framework 4.8 C# compiler (`csc.exe`):
```bat
build.bat
```

## Self-Test
```bat
AlwaysOnTopTray.exe --self-test
```

## Author
**Ahmed Ehab Abd El Hafez** — [github.com/mohamed2in2](https://github.com/mohamed2in2) · [kemetcraft.me](https://kemetcraft.me)
