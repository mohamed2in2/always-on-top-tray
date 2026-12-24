using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AlwaysOnTopTray
{
    internal static class NativeMethods
    {
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOPMOST = 0x00000008L;
        public const long WS_EX_TOOLWINDOW = 0x00000080L;
        public const long WS_EX_APPWINDOW = 0x00040000L;
        public const long WS_EX_NOACTIVATE = 0x08000000L;

        public const uint GW_HWNDNEXT = 2;
        public const uint GW_OWNER = 4;
        public const uint GA_ROOT = 2;

        public const int DWMWA_CLOAKED = 14;
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWA_BORDER_COLOR = 34;
        public const int DWMWCP_ROUND = 2;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;
        public const int WM_HOTKEY = 0x0312;

        public const uint WM_GETICON = 0x007F;
        public const int ICON_SMALL = 0;
        public const int ICON_BIG = 1;
        public const int ICON_SMALL2 = 2;
        public const int GCLP_HICON = -14;
        public const int GCLP_HICONSM = -34;
        public const uint SMTO_ABORTIFHUNG = 0x0002;
        public const uint EM_SETCUEBANNER = 0x1501;

        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_RESTORE = 9;

        public const int ATTACH_PARENT_PROCESS = -1;

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        public static long GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8)
                return GetWindowLongPtr64(hWnd, nIndex).ToInt64();
            return GetWindowLong32(hWnd, nIndex);
        }

        [DllImport("user32.dll", EntryPoint = "GetClassLongW")]
        private static extern uint GetClassLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetClassLongPtrW")]
        private static extern IntPtr GetClassLongPtr64(IntPtr hWnd, int nIndex);

        public static IntPtr GetClassLongPtr(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8)
                return GetClassLongPtr64(hWnd, nIndex);
            return new IntPtr(unchecked((int)GetClassLong32(hWnd, nIndex)));
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SendMessageTimeout(
            IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam,
            uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(
            IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(
            IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT Point);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("kernel32.dll")]
        public static extern bool AttachConsole(int dwProcessId);

        public static void EnableDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (SetProcessDpiAwarenessContext(new IntPtr(-4)))
                    return;
            }
            catch
            {
                // Older Windows versions without SetProcessDpiAwarenessContext
            }
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }
        }

        public static void ApplyWin11Styling(IntPtr hwnd, Color borderColor)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
                int round = DWMWCP_ROUND;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));
                int colorRef = (borderColor.B << 16) | (borderColor.G << 8) | borderColor.R;
                DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref colorRef, sizeof(int));
            }
            catch
            {
                // Ignored on Windows 10 or older builds
            }
        }
    }

    internal enum PinOutcome
    {
        Success,
        RequiresAdmin,
        WindowClosed,
        IgnoredSelfOrShell
    }

    internal sealed class WindowEntry
    {
        public IntPtr Handle;
        public string Title;
        public string ProcessName;
        public uint ProcessId;
        public bool IsTopMost;
        public bool IsMinimized;
        public Bitmap IconBitmap;
    }

    internal static class WindowManager
    {
        private static readonly uint SelfPid = (uint)Process.GetCurrentProcess().Id;
        private static readonly HashSet<string> ExcludedClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman",
            "WorkerW",
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            "NotifyIconOverflowWindow",
            "TaskListThumbnailWnd",
            "Windows.UI.Core.CoreWindow",
            "MultitaskingViewFrame",
            "ForegroundStaging",
            "EdgeUiInputTopWndClass",
            "Shell_InputSwitchTopLevelWindow"
        };

        private static readonly Dictionary<IntPtr, Bitmap> IconCache = new Dictionary<IntPtr, Bitmap>();
        private static readonly HashSet<IntPtr> PinnedByUser = new HashSet<IntPtr>();

        public static bool IsCurrentProcessAdmin()
        {
            try
            {
                using (WindowsIdentity id = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(id);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsTopMost(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
                return false;
            long exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE);
            return (exStyle & NativeMethods.WS_EX_TOPMOST) != 0;
        }

        public static bool IsSelfOrShell(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
                return true;
            if (hwnd == NativeMethods.GetShellWindow())
                return true;

            uint pid;
            NativeMethods.GetWindowThreadProcessId(hwnd, out pid);
            if (pid == SelfPid)
                return true;

            string cls = GetClassName(hwnd);
            if (ExcludedClasses.Contains(cls))
                return true;

            return false;
        }

        public static string GetTitle(IntPtr hwnd)
        {
            int len = NativeMethods.GetWindowTextLength(hwnd);
            if (len <= 0)
                return string.Empty;
            StringBuilder sb = new StringBuilder(len + 1);
            NativeMethods.GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString().Trim();
        }

        public static string GetClassName(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(128);
            NativeMethods.GetClassName(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        public static bool IsCloaked(IntPtr hwnd)
        {
            try
            {
                int cloaked;
                int hr = NativeMethods.DwmGetWindowAttribute(hwnd, NativeMethods.DWMWA_CLOAKED, out cloaked, sizeof(int));
                return hr == 0 && cloaked != 0;
            }
            catch
            {
                return false;
            }
        }

        public static string GetProcessName(uint pid)
        {
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    return p.ProcessName;
                }
            }
            catch
            {
                return "app";
            }
        }

        public static PinOutcome SetTopMost(IntPtr hwnd, bool enable, IntPtr keepAboveHwnd)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                PinnedByUser.Remove(hwnd);
                return PinOutcome.WindowClosed;
            }
            if (IsSelfOrShell(hwnd))
                return PinOutcome.IgnoredSelfOrShell;

            if (enable && NativeMethods.IsIconic(hwnd))
            {
                NativeMethods.ShowWindow(hwnd, NativeMethods.SW_RESTORE);
            }

            IntPtr insertAfter = enable ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_NOTOPMOST;
            NativeMethods.SetWindowPos(
                hwnd, insertAfter, 0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);

            // Re-assert our own tray panel strictly above the pinned window
            // so the user can ALWAYS reach the panel to disable Always-on-Top.
            if (keepAboveHwnd != IntPtr.Zero && NativeMethods.IsWindow(keepAboveHwnd))
            {
                NativeMethods.SetWindowPos(
                    keepAboveHwnd, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }

            bool nowTopMost = IsTopMost(hwnd);
            if (nowTopMost != enable)
            {
                return PinOutcome.RequiresAdmin;
            }

            if (enable)
                PinnedByUser.Add(hwnd);
            else
                PinnedByUser.Remove(hwnd);

            return PinOutcome.Success;
        }

        public static int UnpinAll(IntPtr keepAboveHwnd, out int failedAdminCount)
        {
            failedAdminCount = 0;
            int unpinned = 0;

            HashSet<IntPtr> targets = new HashSet<IntPtr>(PinnedByUser);
            List<WindowEntry> visible = GetOpenWindows(20);
            for (int i = 0; i < visible.Count; i++)
            {
                if (visible[i].IsTopMost)
                    targets.Add(visible[i].Handle);
            }

            foreach (IntPtr hwnd in targets)
            {
                if (!NativeMethods.IsWindow(hwnd))
                {
                    PinnedByUser.Remove(hwnd);
                    continue;
                }
                if (IsSelfOrShell(hwnd))
                    continue;
                if (!IsTopMost(hwnd))
                {
                    PinnedByUser.Remove(hwnd);
                    continue;
                }
                PinOutcome res = SetTopMost(hwnd, false, keepAboveHwnd);
                if (res == PinOutcome.Success)
                    unpinned++;
                else if (res == PinOutcome.RequiresAdmin)
                    failedAdminCount++;
            }

            return unpinned;
        }

        public static int CountPinnedWindows()
        {
            List<IntPtr> stale = new List<IntPtr>();
            foreach (IntPtr h in PinnedByUser)
            {
                if (!NativeMethods.IsWindow(h) || !IsTopMost(h))
                    stale.Add(h);
            }
            for (int i = 0; i < stale.Count; i++)
                PinnedByUser.Remove(stale[i]);

            int count = 0;
            List<WindowEntry> list = GetOpenWindows(0);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].IsTopMost)
                    count++;
            }
            return count;
        }

        public static List<WindowEntry> GetOpenWindows(int iconSize)
        {
            List<WindowEntry> results = new List<WindowEntry>();
            HashSet<IntPtr> aliveHandles = new HashSet<IntPtr>();

            NativeMethods.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
            {
                if (IsSelfOrShell(hwnd))
                    return true;

                bool userPinned = PinnedByUser.Contains(hwnd);
                if (!userPinned)
                {
                    if (!NativeMethods.IsWindowVisible(hwnd))
                        return true;
                    if (IsCloaked(hwnd))
                        return true;

                    long exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE);
                    bool isTool = (exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0;
                    bool isApp = (exStyle & NativeMethods.WS_EX_APPWINDOW) != 0;
                    if (isTool && !isApp)
                        return true;

                    IntPtr owner = NativeMethods.GetWindow(hwnd, NativeMethods.GW_OWNER);
                    if (owner != IntPtr.Zero && !isApp)
                        return true;
                }

                string title = GetTitle(hwnd);
                if (string.IsNullOrEmpty(title))
                    return true;

                uint pid;
                NativeMethods.GetWindowThreadProcessId(hwnd, out pid);
                string procName = GetProcessName(pid);
                bool topMost = IsTopMost(hwnd);

                aliveHandles.Add(hwnd);

                WindowEntry entry = new WindowEntry();
                entry.Handle = hwnd;
                entry.Title = title;
                entry.ProcessName = procName;
                entry.ProcessId = pid;
                entry.IsTopMost = topMost;
                entry.IsMinimized = NativeMethods.IsIconic(hwnd);
                entry.IconBitmap = iconSize > 0 ? GetOrCacheIcon(hwnd, pid, iconSize) : null;
                results.Add(entry);
                return true;
            }, IntPtr.Zero);

            // Clean up icon cache for closed windows
            if (iconSize > 0 && IconCache.Count > 64)
            {
                List<IntPtr> toRemove = new List<IntPtr>();
                foreach (IntPtr key in IconCache.Keys)
                {
                    if (!aliveHandles.Contains(key))
                        toRemove.Add(key);
                }
                for (int i = 0; i < toRemove.Count; i++)
                {
                    Bitmap bmp = IconCache[toRemove[i]];
                    if (bmp != null) bmp.Dispose();
                    IconCache.Remove(toRemove[i]);
                }
            }

            // Sort: Pinned windows ALWAYS first so they can be disabled immediately
            results.Sort(delegate(WindowEntry a, WindowEntry b)
            {
                if (a.IsTopMost != b.IsTopMost)
                    return a.IsTopMost ? -1 : 1;
                return string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase);
            });

            return results;
        }

        private static Bitmap GetOrCacheIcon(IntPtr hwnd, uint pid, int size)
        {
            Bitmap cached;
            if (IconCache.TryGetValue(hwnd, out cached))
                return cached;

            Bitmap bmp = TryExtractWindowBitmap(hwnd, pid, size);
            IconCache[hwnd] = bmp;
            return bmp;
        }

        private static Bitmap TryExtractWindowBitmap(IntPtr hwnd, uint pid, int size)
        {
            IntPtr hIcon = IntPtr.Zero;
            IntPtr result;

            NativeMethods.SendMessageTimeout(hwnd, NativeMethods.WM_GETICON, new IntPtr(NativeMethods.ICON_SMALL2), IntPtr.Zero, NativeMethods.SMTO_ABORTIFHUNG, 40, out result);
            hIcon = result;

            if (hIcon == IntPtr.Zero)
            {
                NativeMethods.SendMessageTimeout(hwnd, NativeMethods.WM_GETICON, new IntPtr(NativeMethods.ICON_SMALL), IntPtr.Zero, NativeMethods.SMTO_ABORTIFHUNG, 40, out result);
                hIcon = result;
            }
            if (hIcon == IntPtr.Zero)
            {
                NativeMethods.SendMessageTimeout(hwnd, NativeMethods.WM_GETICON, new IntPtr(NativeMethods.ICON_BIG), IntPtr.Zero, NativeMethods.SMTO_ABORTIFHUNG, 40, out result);
                hIcon = result;
            }
            if (hIcon == IntPtr.Zero)
                hIcon = NativeMethods.GetClassLongPtr(hwnd, NativeMethods.GCLP_HICONSM);
            if (hIcon == IntPtr.Zero)
                hIcon = NativeMethods.GetClassLongPtr(hwnd, NativeMethods.GCLP_HICON);

            if (hIcon != IntPtr.Zero)
            {
                try
                {
                    using (Icon ico = Icon.FromHandle(hIcon))
                    using (Bitmap raw = ico.ToBitmap())
                    {
                        return ResizeBitmap(raw, size);
                    }
                }
                catch
                {
                }
            }

            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    string path = p.MainModule != null ? p.MainModule.FileName : null;
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        using (Icon assoc = Icon.ExtractAssociatedIcon(path))
                        {
                            if (assoc != null)
                            {
                                using (Bitmap raw = assoc.ToBitmap())
                                    return ResizeBitmap(raw, size);
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        private static Bitmap ResizeBitmap(Bitmap src, int size)
        {
            Bitmap dst = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(src, 0, 0, size, size);
            }
            return dst;
        }

        public static void DisposeIconCache()
        {
            foreach (Bitmap bmp in IconCache.Values)
            {
                if (bmp != null) bmp.Dispose();
            }
            IconCache.Clear();
        }
    }

    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(18, 21, 28);
        public static readonly Color Surface = Color.FromArgb(26, 31, 41);
        public static readonly Color SurfaceHover = Color.FromArgb(34, 41, 54);
        public static readonly Color SurfacePinned = Color.FromArgb(20, 38, 35);
        public static readonly Color SurfacePinnedHover = Color.FromArgb(26, 48, 43);
        public static readonly Color Border = Color.FromArgb(46, 54, 70);
        public static readonly Color BorderPinned = Color.FromArgb(30, 96, 78);

        public static readonly Color TextPrimary = Color.FromArgb(241, 245, 249);
        public static readonly Color TextSecondary = Color.FromArgb(148, 163, 184);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Color Accent = Color.FromArgb(16, 185, 129);
        public static readonly Color AccentBright = Color.FromArgb(52, 211, 153);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color DangerHover = Color.FromArgb(220, 38, 38);
        public static readonly Color Amber = Color.FromArgb(245, 158, 11);
        public static readonly Color PillOff = Color.FromArgb(42, 50, 66);
        public static readonly Color PillOffHover = Color.FromArgb(56, 68, 90);

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Icon CreateTrayIcon(int pinnedCount)
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                g.Clear(Color.Transparent);

                Color bgCol = pinnedCount > 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(46, 54, 70);
                Color borderCol = pinnedCount > 0 ? Color.FromArgb(110, 231, 183) : Color.FromArgb(120, 136, 160);

                using (GraphicsPath bg = RoundedRect(new Rectangle(2, 2, 27, 27), 8))
                using (SolidBrush br = new SolidBrush(bgCol))
                using (Pen p = new Pen(borderCol, 1.5f))
                {
                    g.FillPath(br, bg);
                    g.DrawPath(p, bg);
                }

                // Draw clean minimalist pushpin rotated 45 deg
                g.TranslateTransform(16f, 16f);
                g.RotateTransform(45f);

                using (SolidBrush pinBrush = new SolidBrush(Color.White))
                using (Pen pinPen = new Pen(Color.White, 2.2f))
                {
                    pinPen.StartCap = LineCap.Round;
                    pinPen.EndCap = LineCap.Round;
                    // Pin head
                    g.FillRectangle(pinBrush, -4.5f, -8.5f, 9f, 2.8f);
                    // Pin body
                    g.FillRectangle(pinBrush, -2.5f, -6.0f, 5f, 5.5f);
                    // Pin collar
                    g.FillRectangle(pinBrush, -5.5f, -1.2f, 11f, 2.5f);
                    // Pin needle
                    g.DrawLine(pinPen, 0f, 1.2f, 0f, 8.2f);
                }
                g.ResetTransform();

                if (pinnedCount > 0)
                {
                    string badge = pinnedCount > 9 ? "9+" : pinnedCount.ToString();
                    using (SolidBrush badgeBg = new SolidBrush(Color.FromArgb(15, 23, 42)))
                    using (Pen badgeBorder = new Pen(Color.FromArgb(52, 211, 153), 1.2f))
                    using (Font f = new Font("Segoe UI", 7.2f, FontStyle.Bold))
                    using (SolidBrush txt = new SolidBrush(Color.White))
                    {
                        Rectangle brRect = new Rectangle(17, 17, 14, 14);
                        g.FillEllipse(badgeBg, brRect);
                        g.DrawEllipse(badgeBorder, brRect);
                        StringFormat sf = new StringFormat();
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString(badge, f, txt, new RectangleF(16.5f, 17.2f, 15f, 14f), sf);
                        sf.Dispose();
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tmp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }
    }

    internal sealed class FlatPillButton : Control
    {
        private bool hovered;
        private bool pressed;
        private bool activeState;

        public Color BackNormal { get; set; }
        public Color BackHover { get; set; }
        public Color BackActive { get; set; }
        public Color ForeNormal { get; set; }
        public Color ForeActive { get; set; }
        public Color BorderNormal { get; set; }
        public int CornerRadius { get; set; }

        public bool ActiveState
        {
            get { return activeState; }
            set
            {
                if (activeState != value)
                {
                    activeState = value;
                    Invalidate();
                }
            }
        }

        public FlatPillButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            BackNormal = Theme.Surface;
            BackHover = Theme.SurfaceHover;
            BackActive = Theme.Accent;
            ForeNormal = Theme.TextPrimary;
            ForeActive = Color.White;
            BorderNormal = Theme.Border;
            CornerRadius = 7;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovered = false;
            pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color bg;
            Color fg;
            if (!Enabled)
            {
                bg = Color.FromArgb(24, 28, 36);
                fg = Theme.TextMuted;
            }
            else if (activeState)
            {
                bg = pressed ? ControlPaint.Dark(BackActive, 0.1f) : BackActive;
                fg = ForeActive;
            }
            else if (pressed)
            {
                bg = ControlPaint.Light(BackHover, 0.08f);
                fg = ForeNormal;
            }
            else if (hovered)
            {
                bg = BackHover;
                fg = ForeNormal;
            }
            else
            {
                bg = BackNormal;
                fg = ForeNormal;
            }

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.RoundedRect(rect, CornerRadius))
            using (SolidBrush br = new SolidBrush(bg))
            {
                g.FillPath(br, path);
                if (!activeState && BorderNormal != Color.Transparent)
                {
                    using (Pen pen = new Pen(Enabled ? BorderNormal : Color.FromArgb(34, 40, 52), 1f))
                        g.DrawPath(pen, path);
                }
            }

            TextRenderer.DrawText(
                g, Text, Font, new Rectangle(0, 0, Width, Height), fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    internal sealed class WindowListControl : Control
    {
        public event Action<WindowEntry> WindowToggleRequested;

        private List<WindowEntry> items = new List<WindowEntry>();
        private int scrollY;
        private int hoveredIndex = -1;
        private bool hoveredOnPill;
        private float dpiScale = 1f;

        private Font titleFont;
        private Font subFont;
        private Font pillFont;

        public WindowListControl(float scale)
        {
            dpiScale = scale;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;

            titleFont = new Font("Segoe UI Semibold", 9.2f);
            subFont = new Font("Segoe UI", 7.8f);
            pillFont = new Font("Segoe UI Semibold", 8.2f);
        }

        private int S(int px) { return (int)Math.Round(px * dpiScale); }

        private int RowHeight { get { return S(50); } }
        private int RowGap { get { return S(6); } }
        private int Step { get { return RowHeight + RowGap; } }

        public void SetItems(List<WindowEntry> newItems)
        {
            items = newItems ?? new List<WindowEntry>();
            ClampScroll();
            Invalidate();
        }

        private int MaxScroll
        {
            get
            {
                int total = items.Count * Step;
                return Math.Max(0, total - Height + S(4));
            }
        }

        private void ClampScroll()
        {
            if (scrollY < 0) scrollY = 0;
            int max = MaxScroll;
            if (scrollY > max) scrollY = max;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ClampScroll();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            scrollY -= (e.Delta / 120) * S(46);
            ClampScroll();
            UpdateHover(PointToClient(Cursor.Position));
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            UpdateHover(e.Location);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoveredIndex != -1 || hoveredOnPill)
            {
                hoveredIndex = -1;
                hoveredOnPill = false;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left)
                return;
            int idx = HitTestRow(e.Location);
            if (idx >= 0 && idx < items.Count)
            {
                Action<WindowEntry> handler = WindowToggleRequested;
                if (handler != null)
                    handler(items[idx]);
            }
        }

        private int HitTestRow(Point pt)
        {
            int y = pt.Y + scrollY;
            if (y < 0) return -1;
            int idx = y / Step;
            if (idx < 0 || idx >= items.Count) return -1;
            int offsetInStep = y % Step;
            if (offsetInStep > RowHeight) return -1;
            return idx;
        }

        private Rectangle GetPillRect(Rectangle rowRect)
        {
            int pw = S(70);
            int ph = S(26);
            return new Rectangle(
                rowRect.Right - pw - S(10),
                rowRect.Y + (rowRect.Height - ph) / 2,
                pw, ph);
        }

        private void UpdateHover(Point pt)
        {
            int idx = HitTestRow(pt);
            bool onPill = false;
            if (idx >= 0)
            {
                int scrollBarSpace = MaxScroll > 0 ? S(8) : 0;
                Rectangle rowRect = new Rectangle(0, idx * Step - scrollY, Width - scrollBarSpace - 1, RowHeight);
                onPill = GetPillRect(rowRect).Contains(pt);
            }
            if (idx != hoveredIndex || onPill != hoveredOnPill)
            {
                hoveredIndex = idx;
                hoveredOnPill = onPill;
                Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);

            if (items.Count == 0)
            {
                TextRenderer.DrawText(
                    g, "No matching open windows found.", subFont,
                    new Rectangle(0, S(30), Width, S(40)), Theme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            bool hasScroll = MaxScroll > 0;
            int contentWidth = Width - (hasScroll ? S(9) : 1);

            for (int i = 0; i < items.Count; i++)
            {
                int y = i * Step - scrollY;
                if (y + RowHeight < 0) continue;
                if (y > Height) break;

                WindowEntry item = items[i];
                bool isHover = (i == hoveredIndex);
                Rectangle rowRect = new Rectangle(0, y, contentWidth, RowHeight);

                Color cardBg = item.IsTopMost
                    ? (isHover ? Theme.SurfacePinnedHover : Theme.SurfacePinned)
                    : (isHover ? Theme.SurfaceHover : Theme.Surface);
                Color cardBorder = item.IsTopMost ? Theme.BorderPinned : Theme.Border;

                using (GraphicsPath path = Theme.RoundedRect(rowRect, S(8)))
                using (SolidBrush br = new SolidBrush(cardBg))
                using (Pen pen = new Pen(cardBorder, 1f))
                {
                    g.FillPath(br, path);
                    g.DrawPath(pen, path);
                }

                // Active left indicator stripe for pinned windows
                if (item.IsTopMost)
                {
                    using (SolidBrush stripe = new SolidBrush(Theme.Accent))
                    {
                        g.FillRectangle(stripe, rowRect.X + S(2), rowRect.Y + S(10), S(3), rowRect.Height - S(20));
                    }
                }

                // Icon
                int iconSize = S(20);
                int iconX = rowRect.X + S(12);
                int iconY = rowRect.Y + (rowRect.Height - iconSize) / 2;
                if (item.IconBitmap != null)
                {
                    g.DrawImage(item.IconBitmap, iconX, iconY, iconSize, iconSize);
                }
                else
                {
                    using (GraphicsPath ip = Theme.RoundedRect(new Rectangle(iconX, iconY, iconSize, iconSize), S(4)))
                    using (SolidBrush ibr = new SolidBrush(Theme.PillOff))
                    {
                        g.FillPath(ibr, ip);
                    }
                }

                // Pill button
                Rectangle pillRect = GetPillRect(rowRect);
                bool showUnpinRed = item.IsTopMost && isHover;
                Color pillBg;
                string pillText;
                Color pillFg = Color.White;

                if (item.IsTopMost)
                {
                    pillBg = showUnpinRed ? Theme.Danger : Theme.Accent;
                    pillText = showUnpinRed ? "Disable" : "Pinned";
                }
                else
                {
                    pillBg = isHover ? Theme.PillOffHover : Theme.PillOff;
                    pillText = "Pin";
                    pillFg = Theme.TextPrimary;
                }

                using (GraphicsPath pPath = Theme.RoundedRect(pillRect, S(6)))
                using (SolidBrush pBr = new SolidBrush(pillBg))
                {
                    g.FillPath(pBr, pPath);
                }

                TextRenderer.DrawText(
                    g, pillText, pillFont, pillRect, pillFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

                // Title & subtitle
                int textX = iconX + iconSize + S(10);
                int textW = Math.Max(S(40), pillRect.Left - textX - S(8));
                Rectangle titleRect = new Rectangle(textX, rowRect.Y + S(7), textW, S(20));
                Rectangle subRect = new Rectangle(textX, rowRect.Y + S(26), textW, S(17));

                TextRenderer.DrawText(
                    g, item.Title, titleFont, titleRect, Theme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                string sub = item.ProcessName;
                if (item.IsTopMost)
                    sub += "  •  Always on top";
                else if (item.IsMinimized)
                    sub += "  •  Minimized";

                TextRenderer.DrawText(
                    g, sub, subFont, subRect, item.IsTopMost ? Theme.AccentBright : Theme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            // Minimal scrollbar thumb
            if (hasScroll)
            {
                int trackH = Height - S(4);
                int totalH = items.Count * Step;
                int thumbH = Math.Max(S(28), (int)((float)Height / totalH * trackH));
                int thumbY = S(2) + (int)((float)scrollY / MaxScroll * (trackH - thumbH));
                Rectangle thumbRect = new Rectangle(Width - S(5), thumbY, S(4), thumbH);
                using (GraphicsPath tp = Theme.RoundedRect(thumbRect, S(2)))
                using (SolidBrush tbr = new SolidBrush(Color.FromArgb(80, 96, 122)))
                {
                    g.FillPath(tbr, tp);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (titleFont != null) titleFont.Dispose();
                if (subFont != null) subFont.Dispose();
                if (pillFont != null) pillFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class ToastForm : Form
    {
        private readonly System.Windows.Forms.Timer hideTimer;
        private string message = string.Empty;
        private Color accentColor = Theme.Accent;
        private float dpiScale = 1f;

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= (int)(NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_TOPMOST);
                return cp;
            }
        }

        public ToastForm(float scale)
        {
            dpiScale = scale;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Theme.Bg;
            DoubleBuffered = true;
            Size = new Size((int)(320 * scale), (int)(44 * scale));

            hideTimer = new System.Windows.Forms.Timer();
            hideTimer.Interval = 1800;
            hideTimer.Tick += delegate
            {
                hideTimer.Stop();
                Hide();
            };
        }

        public void ShowToast(string text, Color accent)
        {
            message = text;
            accentColor = accent;

            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int w = (int)(320 * dpiScale);
            int h = (int)(44 * dpiScale);
            Size = new Size(w, h);
            Location = new Point(wa.Right - w - (int)(14 * dpiScale), wa.Bottom - h - (int)(14 * dpiScale));

            NativeMethods.ApplyWin11Styling(Handle, accent);
            NativeMethods.ShowWindow(Handle, NativeMethods.SW_SHOWNOACTIVATE);
            NativeMethods.SetWindowPos(
                Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
            Invalidate();

            hideTimer.Stop();
            hideTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);

            using (Pen border = new Pen(accentColor, 1.5f))
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            int dot = (int)(9 * dpiScale);
            int dotX = (int)(14 * dpiScale);
            int dotY = (Height - dot) / 2;
            using (SolidBrush br = new SolidBrush(accentColor))
                g.FillEllipse(br, dotX, dotY, dot, dot);

            int txtX = dotX + dot + (int)(10 * dpiScale);
            using (Font f = new Font("Segoe UI Semibold", 9f))
            {
                TextRenderer.DrawText(
                    g, message, f, new Rectangle(txtX, 0, Width - txtX - (int)(10 * dpiScale), Height),
                    Theme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && hideTimer != null)
                hideTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class TrayPanelForm : Form
    {
        private const int HOTKEY_TOGGLE_ACTIVE = 101;
        private const int HOTKEY_TOGGLE_PANEL = 102;
        private const int HOTKEY_UNPIN_ALL = 103;
        private const string STARTUP_REG_PATH = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string STARTUP_REG_NAME = "AlwaysOnTopTray";

        private readonly uint showPanelMessage;
        private float dpiScale = 1f;

        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem menuUnpinAll;
        private ToolStripMenuItem menuKeepOpen;
        private ToolStripMenuItem menuStartup;
        private ToolStripMenuItem menuAdmin;
        private Icon currentTrayIcon;

        private Panel headerPanel;
        private Label titleLabel;
        private Label badgeLabel;
        private FlatPillButton pickBtn;
        private FlatPillButton keepOpenBtn;
        private FlatPillButton refreshBtn;
        private FlatPillButton closeBtn;

        private Panel searchWrap;
        private TextBox searchBox;
        private FlatPillButton clearSearchBtn;

        private Panel statusBar;
        private Label statusLabel;
        private LinkLabel elevateLink;

        private WindowListControl listControl;

        private Panel footerPanel;
        private FlatPillButton unpinAllBtn;
        private Label hintLabel;

        private ToastForm toastForm;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Timer traySyncTimer;

        private List<WindowEntry> allWindows = new List<WindowEntry>();
        private bool keepPanelOpen;
        private bool isDraggingForm;
        private Point dragStartOffset;
        private bool isPickingWindow;
        private IntPtr pickedHoverHwnd = IntPtr.Zero;
        private DateTime lastDeactivatedUtc = DateTime.MinValue;
        private int lastKnownPinnedCount = -1;
        private bool reallyExiting;
        private bool hasCustomPosition;
        private IntPtr lastExternalWindow = IntPtr.Zero;
        private ToolTip toolTip;

        public TrayPanelForm(uint showMsg)
        {
            showPanelMessage = showMsg;

            using (Graphics g = CreateGraphics())
            {
                dpiScale = Math.Max(1f, g.DpiX / 96f);
            }

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Theme.Bg;
            ForeColor = Theme.TextPrimary;
            DoubleBuffered = true;
            KeyPreview = true;
            Size = new Size(S(372), S(476));

            BuildUi();
            BuildTrayIcon();
            toastForm = new ToastForm(dpiScale);

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 1200;
            refreshTimer.Tick += delegate
            {
                if (Visible && !isPickingWindow)
                    RefreshWindowList();
            };

            traySyncTimer = new System.Windows.Forms.Timer();
            traySyncTimer.Interval = 1500;
            traySyncTimer.Tick += delegate
            {
                IntPtr fg = NativeMethods.GetForegroundWindow();
                if (fg != IntPtr.Zero)
                {
                    IntPtr root = NativeMethods.GetAncestor(fg, NativeMethods.GA_ROOT);
                    if (root != IntPtr.Zero) fg = root;
                    if (!WindowManager.IsSelfOrShell(fg))
                        lastExternalWindow = fg;
                }
                if (!Visible)
                    SyncTrayBadge(WindowManager.CountPinnedWindows());
            };
            traySyncTimer.Start();

            // Force handle creation early so global hotkeys work immediately while hidden in tray
            IntPtr h = Handle;
            if (h != IntPtr.Zero)
            {
                NativeMethods.ApplyWin11Styling(h, Theme.Border);
                RegisterGlobalHotkeys();
            }

            SyncTrayBadge(WindowManager.CountPinnedWindows());
        }

        private int S(int px) { return (int)Math.Round(px * dpiScale); }

        private void BuildUi()
        {
            toolTip = new ToolTip();
            toolTip.InitialDelay = 300;
            ToolTip tip = toolTip;

            int pad = S(12);
            int w = Width;

            // --- Header ---
            headerPanel = new Panel();
            headerPanel.Bounds = new Rectangle(0, 0, w, S(48));
            headerPanel.BackColor = Theme.Bg;
            headerPanel.MouseDown += Header_MouseDown;
            headerPanel.MouseMove += Header_MouseMove;
            headerPanel.MouseUp += Header_MouseUp;
            Controls.Add(headerPanel);

            titleLabel = new Label();
            titleLabel.Text = "Always On Top";
            titleLabel.Font = new Font("Segoe UI Semibold", 10.5f);
            titleLabel.ForeColor = Theme.TextPrimary;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(pad, S(13));
            titleLabel.MouseDown += Header_MouseDown;
            titleLabel.MouseMove += Header_MouseMove;
            titleLabel.MouseUp += Header_MouseUp;
            headerPanel.Controls.Add(titleLabel);

            int measuredTitleW = TextRenderer.MeasureText(titleLabel.Text, titleLabel.Font).Width;

            badgeLabel = new Label();
            badgeLabel.Text = "0 pinned";
            badgeLabel.Font = new Font("Segoe UI Semibold", 7.8f);
            badgeLabel.ForeColor = Theme.TextSecondary;
            badgeLabel.BackColor = Theme.Surface;
            badgeLabel.AutoSize = true;
            badgeLabel.Padding = new Padding(S(6), S(2), S(6), S(2));
            badgeLabel.Location = new Point(pad + measuredTitleW + S(6), S(16));
            headerPanel.Controls.Add(badgeLabel);

            int btnSize = S(28);
            int btnY = S(10);
            int rightX = w - pad;

            closeBtn = new FlatPillButton();
            closeBtn.Text = "×";
            closeBtn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            closeBtn.Bounds = new Rectangle(rightX - btnSize, btnY, btnSize, btnSize);
            closeBtn.BackHover = Theme.Danger;
            closeBtn.BorderNormal = Color.Transparent;
            closeBtn.Click += delegate { HidePanel(); };
            tip.SetToolTip(closeBtn, "Hide to system tray (Esc)");
            headerPanel.Controls.Add(closeBtn);
            rightX -= btnSize + S(4);

            refreshBtn = new FlatPillButton();
            refreshBtn.Text = "↻";
            refreshBtn.Font = new Font("Segoe UI Semibold", 10.5f);
            refreshBtn.Bounds = new Rectangle(rightX - btnSize, btnY, btnSize, btnSize);
            refreshBtn.BorderNormal = Color.Transparent;
            refreshBtn.Click += delegate { RefreshWindowList(); };
            tip.SetToolTip(refreshBtn, "Refresh open windows");
            headerPanel.Controls.Add(refreshBtn);
            rightX -= btnSize + S(4);

            keepOpenBtn = new FlatPillButton();
            keepOpenBtn.Text = "Stay";
            keepOpenBtn.Font = new Font("Segoe UI Semibold", 7.8f);
            keepOpenBtn.Bounds = new Rectangle(rightX - S(40), btnY, S(40), btnSize);
            keepOpenBtn.BackActive = Color.FromArgb(37, 99, 235);
            keepOpenBtn.Click += delegate { ToggleKeepOpen(); };
            tip.SetToolTip(keepOpenBtn, "Keep this tray panel open on top while you work");
            headerPanel.Controls.Add(keepOpenBtn);
            rightX -= S(40) + S(4);

            pickBtn = new FlatPillButton();
            pickBtn.Text = "+ Pick";
            pickBtn.Font = new Font("Segoe UI Semibold", 7.8f);
            pickBtn.Bounds = new Rectangle(rightX - S(48), btnY, S(48), btnSize);
            pickBtn.BackActive = Theme.Amber;
            pickBtn.ForeActive = Color.Black;
            pickBtn.MouseDown += PickBtn_MouseDown;
            pickBtn.MouseMove += PickBtn_MouseMove;
            pickBtn.MouseUp += PickBtn_MouseUp;
            tip.SetToolTip(pickBtn, "Hold and drag onto ANY window to toggle Always on Top");
            headerPanel.Controls.Add(pickBtn);

            // --- Search Box ---
            searchWrap = new Panel();
            searchWrap.Bounds = new Rectangle(pad, headerPanel.Bottom + S(2), w - pad * 2, S(34));
            searchWrap.BackColor = Theme.Surface;
            searchWrap.Paint += delegate(object sender, PaintEventArgs pe)
            {
                using (Pen p = new Pen(Theme.Border, 1f))
                    pe.Graphics.DrawRectangle(p, 0, 0, searchWrap.Width - 1, searchWrap.Height - 1);
            };
            Controls.Add(searchWrap);

            clearSearchBtn = new FlatPillButton();
            clearSearchBtn.Text = "×";
            clearSearchBtn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            clearSearchBtn.Bounds = new Rectangle(searchWrap.Width - S(28), S(5), S(24), S(24));
            clearSearchBtn.BackNormal = Theme.Surface;
            clearSearchBtn.BackHover = Theme.SurfaceHover;
            clearSearchBtn.BorderNormal = Color.Transparent;
            clearSearchBtn.ForeNormal = Theme.TextSecondary;
            clearSearchBtn.Visible = false;
            clearSearchBtn.Click += delegate
            {
                searchBox.Clear();
                searchBox.Focus();
            };
            searchWrap.Controls.Add(clearSearchBtn);

            searchBox = new TextBox();
            searchBox.BorderStyle = BorderStyle.None;
            searchBox.BackColor = Theme.Surface;
            searchBox.ForeColor = Theme.TextPrimary;
            searchBox.Font = new Font("Segoe UI", 9.2f);
            searchBox.Bounds = new Rectangle(S(11), S(8), searchWrap.Width - S(44), S(20));
            searchBox.HandleCreated += delegate
            {
                NativeMethods.SendMessage(searchBox.Handle, NativeMethods.EM_SETCUEBANNER, new IntPtr(1), "Filter open apps...");
            };
            searchBox.TextChanged += delegate
            {
                clearSearchBtn.Visible = !string.IsNullOrEmpty(searchBox.Text);
                ApplyFilter();
            };
            searchWrap.Controls.Add(searchBox);

            // --- Status / Notice Bar (collapsed by default) ---
            statusBar = new Panel();
            statusBar.Bounds = new Rectangle(pad, searchWrap.Bottom + S(6), w - pad * 2, S(28));
            statusBar.BackColor = Color.FromArgb(46, 36, 18);
            statusBar.Visible = false;
            Controls.Add(statusBar);

            statusLabel = new Label();
            statusLabel.Font = new Font("Segoe UI Semibold", 8.2f);
            statusLabel.ForeColor = Color.FromArgb(253, 224, 71);
            statusLabel.AutoSize = false;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Bounds = new Rectangle(S(8), 0, statusBar.Width - S(96), statusBar.Height);
            statusBar.Controls.Add(statusLabel);

            elevateLink = new LinkLabel();
            elevateLink.Text = "Run as Admin";
            elevateLink.Font = new Font("Segoe UI Semibold", 8.2f);
            elevateLink.LinkColor = Theme.AccentBright;
            elevateLink.ActiveLinkColor = Color.White;
            elevateLink.AutoSize = false;
            elevateLink.TextAlign = ContentAlignment.MiddleRight;
            elevateLink.Bounds = new Rectangle(statusBar.Width - S(90), 0, S(84), statusBar.Height);
            elevateLink.Visible = false;
            elevateLink.LinkClicked += delegate { RestartAsAdmin(); };
            statusBar.Controls.Add(elevateLink);

            // --- Footer ---
            footerPanel = new Panel();
            footerPanel.Bounds = new Rectangle(0, Height - S(52), w, S(52));
            footerPanel.BackColor = Color.FromArgb(14, 17, 23);
            footerPanel.Paint += delegate(object sender, PaintEventArgs pe)
            {
                using (Pen p = new Pen(Theme.Border, 1f))
                    pe.Graphics.DrawLine(p, 0, 0, footerPanel.Width, 0);
            };
            Controls.Add(footerPanel);

            unpinAllBtn = new FlatPillButton();
            unpinAllBtn.Text = "Disable All";
            unpinAllBtn.Font = new Font("Segoe UI Semibold", 8.5f);
            unpinAllBtn.Bounds = new Rectangle(pad, S(11), S(108), S(30));
            unpinAllBtn.BackNormal = Color.FromArgb(52, 24, 28);
            unpinAllBtn.BackHover = Theme.Danger;
            unpinAllBtn.BorderNormal = Color.FromArgb(120, 42, 48);
            unpinAllBtn.ForeNormal = Color.FromArgb(254, 202, 202);
            unpinAllBtn.Enabled = false;
            unpinAllBtn.Click += delegate { DoUnpinAll(false); };
            tip.SetToolTip(unpinAllBtn, "Disable Always on Top for every pinned window (Ctrl+Alt+U)");
            footerPanel.Controls.Add(unpinAllBtn);

            hintLabel = new Label();
            hintLabel.Text = "Ctrl+Alt+T: Pin active\nCtrl+Alt+P: Open panel";
            hintLabel.Font = new Font("Segoe UI", 7.6f);
            hintLabel.ForeColor = Theme.TextMuted;
            hintLabel.TextAlign = ContentAlignment.MiddleRight;
            hintLabel.Bounds = new Rectangle(unpinAllBtn.Right + S(6), S(8), w - pad - (unpinAllBtn.Right + S(6)), S(36));
            footerPanel.Controls.Add(hintLabel);

            // --- Window List ---
            listControl = new WindowListControl(dpiScale);
            listControl.WindowToggleRequested += OnWindowToggleRequested;
            Controls.Add(listControl);
            LayoutList();
        }

        private void LayoutList()
        {
            int pad = S(12);
            int top = statusBar.Visible ? statusBar.Bottom + S(6) : searchWrap.Bottom + S(8);
            int h = Math.Max(S(80), footerPanel.Top - top - S(8));
            listControl.Bounds = new Rectangle(pad, top, Width - pad * 2, h);
        }

        private void BuildTrayIcon()
        {
            trayMenu = new ContextMenuStrip();

            ToolStripMenuItem openItem = new ToolStripMenuItem("Open Panel (Ctrl+Alt+P)");
            openItem.Font = new Font(trayMenu.Font, FontStyle.Bold);
            openItem.Click += delegate { ShowPanel(); };
            trayMenu.Items.Add(openItem);

            ToolStripMenuItem toggleActiveItem = new ToolStripMenuItem("Pin / Unpin Last Active Window (Ctrl+Alt+T)");
            toggleActiveItem.Click += delegate { ToggleActiveForegroundWindow(true); };
            trayMenu.Items.Add(toggleActiveItem);

            menuUnpinAll = new ToolStripMenuItem("Disable All Pinned (0)");
            menuUnpinAll.Enabled = false;
            menuUnpinAll.Click += delegate { DoUnpinAll(true); };
            trayMenu.Items.Add(menuUnpinAll);

            trayMenu.Items.Add(new ToolStripSeparator());

            menuKeepOpen = new ToolStripMenuItem("Keep Panel Open");
            menuKeepOpen.CheckOnClick = false;
            menuKeepOpen.Click += delegate { ToggleKeepOpen(); };
            trayMenu.Items.Add(menuKeepOpen);

            menuStartup = new ToolStripMenuItem("Run at Windows Startup");
            menuStartup.Checked = IsStartupEnabled();
            menuStartup.Click += delegate { ToggleStartup(); };
            trayMenu.Items.Add(menuStartup);

            if (!WindowManager.IsCurrentProcessAdmin())
            {
                menuAdmin = new ToolStripMenuItem("Restart as Administrator (for Admin apps)");
                menuAdmin.Click += delegate { RestartAsAdmin(); };
                trayMenu.Items.Add(menuAdmin);
            }

            trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem unpinExitItem = new ToolStripMenuItem("Disable All && Exit");
            unpinExitItem.Click += delegate
            {
                int failed;
                WindowManager.UnpinAll(IntPtr.Zero, out failed);
                ExitApp();
            };
            trayMenu.Items.Add(unpinExitItem);

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += delegate { ExitApp(); };
            trayMenu.Items.Add(exitItem);

            trayIcon = new NotifyIcon();
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.MouseUp += delegate(object sender, MouseEventArgs me)
            {
                if (me.Button == MouseButtons.Left)
                {
                    if (Visible)
                    {
                        HidePanel();
                    }
                    else if ((DateTime.UtcNow - lastDeactivatedUtc).TotalMilliseconds > 260)
                    {
                        ShowPanel();
                    }
                }
            };
        }

        private void RegisterGlobalHotkeys()
        {
            NativeMethods.RegisterHotKey(Handle, HOTKEY_TOGGLE_ACTIVE, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.T);
            NativeMethods.RegisterHotKey(Handle, HOTKEY_TOGGLE_PANEL, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.P);
            NativeMethods.RegisterHotKey(Handle, HOTKEY_UNPIN_ALL, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.U);
        }

        private void UnregisterGlobalHotkeys()
        {
            try
            {
                NativeMethods.UnregisterHotKey(Handle, HOTKEY_TOGGLE_ACTIVE);
                NativeMethods.UnregisterHotKey(Handle, HOTKEY_TOGGLE_PANEL);
                NativeMethods.UnregisterHotKey(Handle, HOTKEY_UNPIN_ALL);
            }
            catch
            {
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HOTKEY_TOGGLE_ACTIVE)
                {
                    ToggleActiveForegroundWindow(false);
                    return;
                }
                if (id == HOTKEY_TOGGLE_PANEL)
                {
                    if (Visible) HidePanel();
                    else ShowPanel();
                    return;
                }
                if (id == HOTKEY_UNPIN_ALL)
                {
                    DoUnpinAll(!Visible);
                    return;
                }
            }
            else if (showPanelMessage != 0 && (uint)m.Msg == showPanelMessage)
            {
                ShowPanel();
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                if (!string.IsNullOrEmpty(searchBox.Text))
                {
                    searchBox.Clear();
                }
                else
                {
                    HidePanel();
                }
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen border = new Pen(Theme.Border, 1f))
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!keepPanelOpen && !isPickingWindow && Visible)
            {
                lastDeactivatedUtc = DateTime.UtcNow;
                HidePanel();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!reallyExiting && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HidePanel();
                return;
            }
            base.OnFormClosing(e);
        }

        public void ShowPanel()
        {
            if (!hasCustomPosition)
            {
                PositionNearTray();
            }
            else
            {
                ClampToScreen();
            }

            ClearStatus();
            RefreshWindowList();

            TopMost = true;
            Show();
            // Always place our tray panel ABOVE any pinned TopMost windows so the user can disable them
            NativeMethods.SetWindowPos(
                Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_SHOWWINDOW);
            Activate();
            NativeMethods.SetForegroundWindow(Handle);

            refreshTimer.Start();
        }

        public void HidePanel()
        {
            refreshTimer.Stop();
            Hide();
        }

        private void PositionNearTray()
        {
            Screen scr = Screen.FromPoint(Cursor.Position);
            Rectangle wa = scr.WorkingArea;
            int margin = S(10);
            int x = wa.Right - Width - margin;
            int y = wa.Bottom - Height - margin;
            if (x < wa.Left + margin) x = wa.Left + margin;
            if (y < wa.Top + margin) y = wa.Top + margin;
            Location = new Point(x, y);
        }

        private void ClampToScreen()
        {
            Screen scr = Screen.FromControl(this);
            Rectangle wa = scr.WorkingArea;
            int x = Math.Max(wa.Left, Math.Min(Location.X, wa.Right - Width));
            int y = Math.Max(wa.Top, Math.Min(Location.Y, wa.Bottom - Height));
            Location = new Point(x, y);
        }

        private void RefreshWindowList()
        {
            allWindows = WindowManager.GetOpenWindows(S(20));

            int pinnedCount = 0;
            for (int i = 0; i < allWindows.Count; i++)
            {
                if (allWindows[i].IsTopMost)
                    pinnedCount++;
            }

            SyncTrayBadge(pinnedCount);
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string q = searchBox.Text != null ? searchBox.Text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(q))
            {
                listControl.SetItems(allWindows);
                return;
            }

            List<WindowEntry> filtered = new List<WindowEntry>();
            for (int i = 0; i < allWindows.Count; i++)
            {
                WindowEntry w = allWindows[i];
                if (w.Title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    w.ProcessName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filtered.Add(w);
                }
            }
            listControl.SetItems(filtered);
        }

        private void SyncTrayBadge(int pinnedCount)
        {
            badgeLabel.Text = pinnedCount == 1 ? "1 pinned" : string.Format("{0} pinned", pinnedCount);
            badgeLabel.ForeColor = pinnedCount > 0 ? Theme.AccentBright : Theme.TextSecondary;
            badgeLabel.BackColor = pinnedCount > 0 ? Theme.SurfacePinned : Theme.Surface;
            int measuredTitleW = TextRenderer.MeasureText(titleLabel.Text, titleLabel.Font).Width;
            badgeLabel.Location = new Point(S(12) + measuredTitleW + S(6), S(16));

            unpinAllBtn.Enabled = pinnedCount > 0;
            unpinAllBtn.Text = pinnedCount > 0 ? string.Format("Disable All ({0})", pinnedCount) : "Disable All";

            if (menuUnpinAll != null)
            {
                menuUnpinAll.Enabled = pinnedCount > 0;
                menuUnpinAll.Text = string.Format("Disable All Pinned ({0})", pinnedCount);
            }

            if (pinnedCount != lastKnownPinnedCount)
            {
                lastKnownPinnedCount = pinnedCount;
                Icon nextIcon = Theme.CreateTrayIcon(pinnedCount);
                Icon prevIcon = currentTrayIcon;
                currentTrayIcon = nextIcon;
                trayIcon.Icon = currentTrayIcon;
                if (prevIcon != null)
                    prevIcon.Dispose();

                string tipText = pinnedCount > 0
                    ? string.Format("Always On Top ({0} pinned) — Click to manage", pinnedCount)
                    : "Always On Top — Click to pin any app";
                if (tipText.Length > 63) tipText = tipText.Substring(0, 63);
                trayIcon.Text = tipText;
            }
        }

        private void OnWindowToggleRequested(WindowEntry entry)
        {
            bool wantPin = !entry.IsTopMost;
            PinOutcome outcome = WindowManager.SetTopMost(entry.Handle, wantPin, Handle);

            if (outcome == PinOutcome.RequiresAdmin)
            {
                ShowStatus("Admin app requires elevated access.", true, Theme.Amber);
            }
            else if (outcome == PinOutcome.WindowClosed)
            {
                ShowStatus("That window was closed.", false, Theme.TextSecondary);
            }
            else if (outcome == PinOutcome.Success)
            {
                ClearStatus();
            }

            RefreshWindowList();
            // Guarantee our panel remains above whatever was just pinned
            if (Visible)
            {
                NativeMethods.SetWindowPos(
                    Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }
        }

        private void ToggleActiveForegroundWindow(bool allowLastFallback)
        {
            IntPtr fg = NativeMethods.GetForegroundWindow();
            if (fg != IntPtr.Zero)
            {
                IntPtr root = NativeMethods.GetAncestor(fg, NativeMethods.GA_ROOT);
                if (root != IntPtr.Zero) fg = root;
            }
            if (allowLastFallback && (fg == IntPtr.Zero || WindowManager.IsSelfOrShell(fg)))
            {
                if (lastExternalWindow != IntPtr.Zero && NativeMethods.IsWindow(lastExternalWindow) && !WindowManager.IsSelfOrShell(lastExternalWindow))
                    fg = lastExternalWindow;
            }
            if (fg == IntPtr.Zero || WindowManager.IsSelfOrShell(fg))
            {
                toastForm.ShowToast("Select an app window first (panel excluded)", Theme.TextSecondary);
                return;
            }

            string title = WindowManager.GetTitle(fg);
            if (string.IsNullOrEmpty(title))
                title = "Window";

            bool wantPin = !WindowManager.IsTopMost(fg);
            PinOutcome outcome = WindowManager.SetTopMost(fg, wantPin, Visible ? Handle : IntPtr.Zero);

            if (outcome == PinOutcome.Success)
            {
                toastForm.ShowToast(
                    (wantPin ? "Pinned on top: " : "Disabled always on top: ") + title,
                    wantPin ? Theme.Accent : Theme.TextSecondary);
                if (Visible) RefreshWindowList();
                else SyncTrayBadge(WindowManager.CountPinnedWindows());
            }
            else if (outcome == PinOutcome.RequiresAdmin)
            {
                toastForm.ShowToast("Run as Admin to pin: " + title, Theme.Amber);
                if (Visible) ShowStatus("Admin app requires elevated access.", true, Theme.Amber);
            }
        }

        private void DoUnpinAll(bool showToast)
        {
            int failedAdmin;
            int unpinned = WindowManager.UnpinAll(Visible ? Handle : IntPtr.Zero, out failedAdmin);

            if (failedAdmin > 0)
            {
                string msg = string.Format("Unpinned {0}; {1} admin window(s) need elevation.", unpinned, failedAdmin);
                if (Visible) ShowStatus(msg, true, Theme.Amber);
                if (showToast) toastForm.ShowToast(msg, Theme.Amber);
            }
            else
            {
                ClearStatus();
                if (showToast)
                {
                    toastForm.ShowToast(
                        unpinned > 0 ? string.Format("Disabled always on top on {0} app(s)", unpinned) : "No pinned windows",
                        Theme.TextSecondary);
                }
            }

            if (Visible) RefreshWindowList();
            else SyncTrayBadge(WindowManager.CountPinnedWindows());
        }

        private void ToggleKeepOpen()
        {
            keepPanelOpen = !keepPanelOpen;
            keepOpenBtn.ActiveState = keepPanelOpen;
            if (menuKeepOpen != null)
                menuKeepOpen.Checked = keepPanelOpen;
            if (keepPanelOpen && !Visible)
                ShowPanel();
        }

        // --- Drag Header to Reposition ---
        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDraggingForm = true;
                Point screenPt = ((Control)sender).PointToScreen(e.Location);
                dragStartOffset = new Point(screenPt.X - Location.X, screenPt.Y - Location.Y);
            }
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDraggingForm)
            {
                Point screenPt = ((Control)sender).PointToScreen(e.Location);
                Location = new Point(screenPt.X - dragStartOffset.X, screenPt.Y - dragStartOffset.Y);
                hasCustomPosition = true;
            }
        }

        private void Header_MouseUp(object sender, MouseEventArgs e)
        {
            isDraggingForm = false;
        }

        // --- Drag Crosshair Window Picker (Zero Global Hooks!) ---
        private void PickBtn_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            isPickingWindow = true;
            pickedHoverHwnd = IntPtr.Zero;
            pickBtn.ActiveState = true;
            Cursor = Cursors.Cross;
            pickBtn.Cursor = Cursors.Cross;
            ShowStatus("Drag onto any app window, then release...", false, Theme.AccentBright);
        }

        private void PickBtn_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isPickingWindow)
                return;

            Point pt = Cursor.Position;
            if (Bounds.Contains(pt))
            {
                pickedHoverHwnd = IntPtr.Zero;
                ShowStatus("Drag outside this panel onto any app...", false, Theme.TextSecondary);
                return;
            }

            NativeMethods.POINT np;
            np.X = pt.X;
            np.Y = pt.Y;
            IntPtr raw = NativeMethods.WindowFromPoint(np);
            IntPtr root = raw != IntPtr.Zero ? NativeMethods.GetAncestor(raw, NativeMethods.GA_ROOT) : IntPtr.Zero;
            if (root == IntPtr.Zero) root = raw;

            if (WindowManager.IsSelfOrShell(root))
            {
                pickedHoverHwnd = IntPtr.Zero;
                ShowStatus("Desktop / taskbar cannot be pinned.", false, Theme.TextSecondary);
                return;
            }

            pickedHoverHwnd = root;
            string title = WindowManager.GetTitle(root);
            if (string.IsNullOrEmpty(title)) title = "Window";
            bool alreadyPinned = WindowManager.IsTopMost(root);
            ShowStatus(
                (alreadyPinned ? "Release to DISABLE: " : "Release to PIN: ") + title,
                false,
                alreadyPinned ? Theme.Danger : Theme.AccentBright);
        }

        private void PickBtn_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isPickingWindow)
                return;

            isPickingWindow = false;
            pickBtn.ActiveState = false;
            Cursor = Cursors.Default;
            pickBtn.Cursor = Cursors.Hand;

            if (pickedHoverHwnd != IntPtr.Zero && NativeMethods.IsWindow(pickedHoverHwnd))
            {
                bool wantPin = !WindowManager.IsTopMost(pickedHoverHwnd);
                PinOutcome outcome = WindowManager.SetTopMost(pickedHoverHwnd, wantPin, Handle);
                if (outcome == PinOutcome.RequiresAdmin)
                    ShowStatus("Admin app requires elevated access.", true, Theme.Amber);
                else
                    ClearStatus();
                RefreshWindowList();
            }
            else
            {
                ShowStatus("Tip: Hold & drag '+ Pick' onto any window.", false, Theme.TextSecondary);
            }
            pickedHoverHwnd = IntPtr.Zero;
        }

        private void ShowStatus(string text, bool showAdminLink, Color textColor)
        {
            statusLabel.Text = text;
            statusLabel.ForeColor = textColor;
            elevateLink.Visible = showAdminLink && !WindowManager.IsCurrentProcessAdmin();
            statusLabel.Width = elevateLink.Visible ? statusBar.Width - S(96) : statusBar.Width - S(16);
            statusBar.BackColor = showAdminLink ? Color.FromArgb(48, 36, 16) : Color.FromArgb(24, 32, 46);
            if (!statusBar.Visible)
            {
                statusBar.Visible = true;
                LayoutList();
            }
        }

        private void ClearStatus()
        {
            if (statusBar.Visible)
            {
                statusBar.Visible = false;
                elevateLink.Visible = false;
                LayoutList();
            }
        }

        private bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(STARTUP_REG_PATH, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(STARTUP_REG_NAME);
                    return val != null && !string.IsNullOrEmpty(val.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        private void ToggleStartup()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(STARTUP_REG_PATH, true))
                {
                    if (key == null) return;
                    if (IsStartupEnabled())
                    {
                        key.DeleteValue(STARTUP_REG_NAME, false);
                        menuStartup.Checked = false;
                    }
                    else
                    {
                        key.SetValue(STARTUP_REG_NAME, "\"" + Application.ExecutablePath + "\" --minimized");
                        menuStartup.Checked = true;
                    }
                }
            }
            catch
            {
            }
        }

        private void RestartAsAdmin()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Application.ExecutablePath;
                psi.Arguments = "--show";
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
                ExitApp();
            }
            catch
            {
                // User cancelled UAC prompt
            }
        }

        private void CleanupResources()
        {
            UnregisterGlobalHotkeys();
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
                refreshTimer = null;
            }
            if (traySyncTimer != null)
            {
                traySyncTimer.Stop();
                traySyncTimer.Dispose();
                traySyncTimer = null;
            }
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayIcon = null;
            }
            if (trayMenu != null)
            {
                trayMenu.Dispose();
                trayMenu = null;
            }
            if (currentTrayIcon != null)
            {
                currentTrayIcon.Dispose();
                currentTrayIcon = null;
            }
            if (toastForm != null)
            {
                toastForm.Dispose();
                toastForm = null;
            }
            if (toolTip != null)
            {
                toolTip.Dispose();
                toolTip = null;
            }
            WindowManager.DisposeIconCache();
        }

        private void ExitApp()
        {
            reallyExiting = true;
            CleanupResources();
            Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CleanupResources();
            }
            base.Dispose(disposing);
        }
    }

    internal static class Program
    {
        private const string MUTEX_NAME = "Local\\AlwaysOnTopTray_SingleInstance_v1";
        private const string SHOW_MSG_NAME = "AlwaysOnTopTray_ShowPanel_v1";
        private const string DUMMY_TITLE = "AlwaysOnTopTray_SelfTest_Target";

        [STAThread]
        private static int Main(string[] args)
        {
            NativeMethods.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool selfTest = false;
            string previewPath = null;
            bool dummyWindow = false;
            bool startMinimized = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--self-test", StringComparison.OrdinalIgnoreCase))
                    {
                        selfTest = true;
                        if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                            previewPath = args[++i];
                    }
                    else if (string.Equals(args[i], "--dummy-window", StringComparison.OrdinalIgnoreCase))
                        dummyWindow = true;
                    else if (string.Equals(args[i], "--minimized", StringComparison.OrdinalIgnoreCase))
                        startMinimized = true;
                }
            }

            if (dummyWindow)
                return RunDummyWindow();

            if (selfTest)
                return RunSelfTest(previewPath);

            uint showMsg = NativeMethods.RegisterWindowMessage(SHOW_MSG_NAME);
            bool createdNew;
            using (Mutex mutex = new Mutex(true, MUTEX_NAME, out createdNew))
            {
                if (!createdNew)
                {
                    NativeMethods.PostMessage(NativeMethods.HWND_BROADCAST, showMsg, IntPtr.Zero, IntPtr.Zero);
                    return 0;
                }

                TrayPanelForm panel = new TrayPanelForm(showMsg);
                if (!startMinimized)
                {
                    panel.ShowPanel();
                }

                Application.Run();
                panel.Dispose();
                return 0;
            }
        }

        private static int RunDummyWindow()
        {
            Form f = new Form();
            f.Text = DUMMY_TITLE;
            f.Size = new Size(260, 120);
            f.StartPosition = FormStartPosition.Manual;
            f.Location = new Point(40, 40);
            f.ShowInTaskbar = true;

            System.Windows.Forms.Timer killTimer = new System.Windows.Forms.Timer();
            killTimer.Interval = 8000;
            killTimer.Tick += delegate { f.Close(); };
            killTimer.Start();

            Application.Run(f);
            killTimer.Dispose();
            return 0;
        }

        private static bool IsWindowAbove(IntPtr topHwnd, IntPtr lowerHwnd)
        {
            IntPtr cur = NativeMethods.GetWindow(topHwnd, NativeMethods.GW_HWNDNEXT);
            int guard = 0;
            while (cur != IntPtr.Zero && guard < 4096)
            {
                if (cur == lowerHwnd)
                    return true;
                cur = NativeMethods.GetWindow(cur, NativeMethods.GW_HWNDNEXT);
                guard++;
            }
            return false;
        }

        private static int RunSelfTest(string previewPath)
        {
            NativeMethods.AttachConsole(NativeMethods.ATTACH_PARENT_PROCESS);
            Process dummyProc = null;
            try
            {
                dummyProc = Process.Start(Application.ExecutablePath, "--dummy-window");
                IntPtr dummyHwnd = IntPtr.Zero;
                for (int tries = 0; tries < 40; tries++)
                {
                    Thread.Sleep(50);
                    List<WindowEntry> scan = WindowManager.GetOpenWindows(0);
                    for (int i = 0; i < scan.Count; i++)
                    {
                        if (scan[i].Title == DUMMY_TITLE)
                        {
                            dummyHwnd = scan[i].Handle;
                            break;
                        }
                    }
                    if (dummyHwnd != IntPtr.Zero)
                        break;
                }

                if (dummyHwnd == IntPtr.Zero)
                    throw new Exception("Dummy test window did not appear in GetOpenWindows()");

                using (TrayPanelForm panel = new TrayPanelForm(0))
                {
                    panel.ShowPanel();
                    Application.DoEvents();

                    bool panelIsTopMost = WindowManager.IsTopMost(panel.Handle);
                    List<WindowEntry> open = WindowManager.GetOpenWindows(20);
                    bool panelExcluded = true;
                    bool dummyFound = false;
                    for (int i = 0; i < open.Count; i++)
                    {
                        if (open[i].Handle == panel.Handle) panelExcluded = false;
                        if (open[i].Handle == dummyHwnd) dummyFound = true;
                    }

                    PinOutcome selfPin = WindowManager.SetTopMost(panel.Handle, true, panel.Handle);
                    bool selfRejected = (selfPin == PinOutcome.IgnoredSelfOrShell);

                    PinOutcome pinRes = WindowManager.SetTopMost(dummyHwnd, true, panel.Handle);
                    bool dummyNowPinned = WindowManager.IsTopMost(dummyHwnd);
                    bool panelAbovePinned = IsWindowAbove(panel.Handle, dummyHwnd);

                    if (!string.IsNullOrEmpty(previewPath))
                    {
                        panel.ShowPanel();
                        Application.DoEvents();
                        using (Bitmap shot = new Bitmap(panel.Width, panel.Height))
                        {
                            panel.DrawToBitmap(shot, new Rectangle(0, 0, panel.Width, panel.Height));
                            Directory.CreateDirectory(Path.GetDirectoryName(previewPath));
                            shot.Save(previewPath, System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }

                    PinOutcome unpinRes = WindowManager.SetTopMost(dummyHwnd, false, panel.Handle);
                    bool dummyNowUnpinned = !WindowManager.IsTopMost(dummyHwnd);

                    using (Icon i0 = Theme.CreateTrayIcon(0))
                    using (Icon i3 = Theme.CreateTrayIcon(3))
                    {
                        if (i0 == null || i3 == null)
                            throw new Exception("Icon generation failed");
                    }

                    Console.WriteLine(string.Format(
                        "SELF_TEST OK panelIsTopMost={0} panelExcluded={1} selfRejected={2} dummyFound={3} pin={4} dummyNowPinned={5} panelAbovePinned={6} unpin={7} dummyNowUnpinned={8} openCount={9}",
                        panelIsTopMost, panelExcluded, selfRejected, dummyFound,
                        pinRes, dummyNowPinned, panelAbovePinned, unpinRes, dummyNowUnpinned, open.Count));

                    if (!panelIsTopMost || !panelExcluded || !selfRejected || !dummyFound ||
                        pinRes != PinOutcome.Success || !dummyNowPinned || !panelAbovePinned ||
                        unpinRes != PinOutcome.Success || !dummyNowUnpinned)
                    {
                        return 2;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SELF_TEST FAILED: " + ex);
                return 1;
            }
            finally
            {
                try
                {
                    if (dummyProc != null && !dummyProc.HasExited)
                        dummyProc.Kill();
                }
                catch
                {
                }
            }
        }
    }
}
