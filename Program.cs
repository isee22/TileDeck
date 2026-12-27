using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace TileDeck;

internal static class Native
{
    public const int GWL_EXSTYLE = -20;
    public const uint GW_OWNER = 4;
    public const uint GW_HWNDPREV = 3;
    public const long WS_EX_TOOLWINDOW = 0x00000080L;
    public const int DWMWA_CLOAKED = 14;
    public const int SW_HIDE = 0;
    public const int SW_SHOWMAXIMIZED = 3;
    public const int SW_SHOW = 5;
    public const int SW_SHOWMINNOACTIVE = 7;
    public const int SW_SHOWNA = 8;
    public const int SW_RESTORE = 9;
    public const uint SWP_NOSIZE = 0x0001;
    public const uint SWP_NOMOVE = 0x0002;
    public const uint SWP_NOZORDER = 0x0004;
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_SHOWWINDOW = 0x0040;
    public static readonly IntPtr HWND_TOP = IntPtr.Zero;
    public static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
    public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
    public const uint SPI_GETWORKAREA = 0x0030;
    public const int DWM_TNP_RECTDESTINATION = 0x1;
    public const int DWM_TNP_OPACITY = 0x4;
    public const int DWM_TNP_VISIBLE = 0x8;
    public const int DWM_TNP_SOURCECLIENTAREAONLY = 0x10;

    // AppBar (the mechanism the Windows taskbar itself uses to reserve screen space)
    public const uint ABM_NEW = 0x00000000;
    public const uint ABM_REMOVE = 0x00000001;
    public const uint ABM_QUERYPOS = 0x00000002;
    public const uint ABM_SETPOS = 0x00000003;
    public const uint ABE_LEFT = 0;
    public const uint ABE_TOP = 1;
    public const uint ABE_RIGHT = 2;
    public const uint ABE_BOTTOM = 3;
    public const long ABN_POSCHANGED = 1;

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X, Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct WINDOWPLACEMENT
    {
        public int length;
        public int flags;
        public int showCmd;
        public POINT ptMinPosition;
        public POINT ptMaxPosition;
        public RECT rcNormalPosition;
    }

    [DllImport("user32.dll")]
    public static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT wp);

    [StructLayout(LayoutKind.Sequential)]
    public struct APPBARDATA
    {
        public int cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public IntPtr lParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DWM_THUMBNAIL_PROPERTIES
    {
        public int dwFlags;
        public RECT rcDestination;
        public RECT rcSource;
        public byte opacity;
        [MarshalAs(UnmanagedType.Bool)] public bool fVisible;
        [MarshalAs(UnmanagedType.Bool)] public bool fSourceClientAreaOnly;
    }

    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool IsZoomed(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindow(IntPtr hWnd, uint cmd);

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    // 0.6: 固定排序（进程名） + 拦截平铺窗口的移动/缩放循环
    public const uint EVENT_SYSTEM_MOVESIZESTART = 0x000A;
    public const uint EVENT_SYSTEM_MOVESIZEEND = 0x000B;
    public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
    public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
    public delegate void WinEventProcDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

    [DllImport("user32.dll")]
    public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc,
        WinEventProcDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

    [DllImport("user32.dll")]
    public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int idx);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(IntPtr hWnd, StringBuilder sb, int max);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetClassName(IntPtr hWnd, StringBuilder sb, int max);

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT r);

    [DllImport("user32.dll")]
    public static extern bool GetClientRect(IntPtr hWnd, out RECT r);

    [DllImport("user32.dll")]
    public static extern bool ClientToScreen(IntPtr hWnd, ref POINT p);

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int cmd);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    /// <summary>1.3.1: 这个窗口我们能不能移动/改大小？用一次 no-op SetWindowPos 探测（SWP_NOMOVE|NOSIZE|NOZORDER|NOACTIVATE，不改任何东西）：
    /// 普通窗口返回 True；以管理员身份运行的窗口被 UIPI 拒绝，返回 False 且 GetLastError = 5 (ERROR_ACCESS_DENIED)。</summary>
    public static bool CanManageWindow(IntPtr hWnd)
    {
        if (!IsWindow(hWnd)) return false;
        bool ok = SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0010);
        return ok;
    }

    public static int LastError() => System.Runtime.InteropServices.Marshal.GetLastWin32Error();

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool BringWindowToTop(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

    public const uint WM_SYSCOMMAND = 0x0112;
    public const int SC_RESTORE = 0xF120;
    public const int SC_MAXIMIZE = 0xF030;

    /// <summary>1.3.1: 把窗口恢复到普通态（非最小化 / 非最大化）。部分 App（实测拼多多工作台 PddWorkbench）不响应
    /// 跨进程 ShowWindow(SW_RESTORE)：调用返回 False、窗口仍是 minimized；此时回退发 WM_SYSCOMMAND SC_RESTORE
    /// （任务栏点击同款，实测有效），并短暂轮询等待窗口状态变化。对正常窗口行为与原来一致。</summary>
    public static void EnsureRestored(IntPtr hWnd)
    {
        if (!IsWindow(hWnd)) return;
        if (IsIconic(hWnd))
        {
            ShowWindow(hWnd, SW_RESTORE);
            if (IsIconic(hWnd))
            {
                PostMessageW(hWnd, WM_SYSCOMMAND, (IntPtr)SC_RESTORE, IntPtr.Zero);
                for (int i = 0; i < 40 && IsIconic(hWnd); i++) Thread.Sleep(10);
            }
        }
        if (IsZoomed(hWnd))
        {
            ShowWindow(hWnd, SW_RESTORE);
            if (IsZoomed(hWnd))
            {
                // SC_RESTORE 对「最大化」窗口 = 取消最大化（实测 PddWorkbench 如此）
                PostMessageW(hWnd, WM_SYSCOMMAND, (IntPtr)SC_RESTORE, IntPtr.Zero);
                for (int i = 0; i < 40 && IsZoomed(hWnd); i++) Thread.Sleep(10);
            }
        }
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    public static extern bool SystemParametersInfoGet(uint action, uint param, out RECT r, uint ini);

    [DllImport("shell32.dll")]
    public static extern UIntPtr SHAppBarMessage(uint dwMessage, ref APPBARDATA p);

    [DllImport("dwmapi.dll")]
    public static extern int DwmRegisterThumbnail(IntPtr dest, IntPtr src, out IntPtr thumb);

    [DllImport("dwmapi.dll")]
    public static extern int DwmUnregisterThumbnail(IntPtr thumb);

    [DllImport("dwmapi.dll")]
    public static extern int DwmUpdateThumbnailProperties(IntPtr thumb, ref DWM_THUMBNAIL_PROPERTIES props);

    [DllImport("dwmapi.dll")]
    public static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int val, int size);

    // 毛玻璃（Windows 10 1803+ / Windows 11 的 Acrylic 背景材质，未公开的 uxtheme 接口）
    [StructLayout(LayoutKind.Sequential)]
    public struct ACCENT_POLICY
    {
        public int AccentState;
        public int AccentFlags;
        public uint GradientColor;   // 0xAABBGGRR
        public int AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct WINDOWCOMPOSITIONATTRIBDATA
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("user32.dll")]
    public static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WINDOWCOMPOSITIONATTRIBDATA data);

    // ---- 1.0: 桌面图标（系统图像列表 48px 大图标）+ 快捷方式解析
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct SHFILEINFO
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string szTypeName;
    }
    public const uint SHGFI_ICON = 0x100;
    public const uint SHGFI_LARGEICON = 0x0;
    public const uint SHGFI_SYSICONINDEX = 0x4000;
    public const int SHIL_EXTRALARGE = 2;
    public const int ILD_TRANSPARENT = 1;

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

    [DllImport("shell32.dll")]
    public static extern int SHGetImageList(int iImageList, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IImageList ppv);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool DestroyIcon(IntPtr hIcon);

    // ---- 1.3: 真实桌面图标重排（跨进程读写资源管理器桌面 SysListView32）
    public const uint LVM_GETITEMCOUNT = 0x1004;
    public const uint LVM_SETITEMPOSITION = 0x100F;
    public const uint LVM_GETITEMPOSITION = 0x1010;
    public const uint LVM_GETORIGIN = 0x1029;
    public const uint LVM_GETITEMSPACING = 0x1033;
    public const uint LVM_SETITEMPOSITION32 = 0x1031;
    public const uint LVM_GETITEMTEXTW = 0x1073;
    public const long LVS_AUTOARRANGE = 0x0100L;
    public const int GWL_STYLE = -16;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr FindWindowExW(IntPtr parent, IntPtr after, string cls, string title);

    
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr SendMessageTimeoutW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int idx, IntPtr val);

    [DllImport("user32.dll")]
    public static extern uint GetDpiForWindow(IntPtr hWnd);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr VirtualAllocEx(IntPtr hProc, IntPtr addr, IntPtr size, uint type, uint prot);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool VirtualFreeEx(IntPtr hProc, IntPtr addr, IntPtr size, uint type);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool WriteProcessMemory(IntPtr hProc, IntPtr addr, byte[] buf, IntPtr size, out IntPtr written);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool ReadProcessMemory(IntPtr hProc, IntPtr addr, byte[] buf, IntPtr size, out IntPtr read);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr h);
}

[ComImport, Guid("46eb5926-582e-4017-9fdf-e8998daa0950"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IImageList
{
    [PreserveSig] int Add(IntPtr hbmImage, IntPtr hbmMask, ref int pi);
    [PreserveSig] int ReplaceIcon(int i, IntPtr hicon, ref int pi);
    [PreserveSig] int SetOverlayImage(int iImage, int iOverlay);
    [PreserveSig] int Replace(int i, IntPtr hbmImage, IntPtr hbmMask);
    [PreserveSig] int AddMasked(IntPtr hbmImage, int crMask, ref int pi);
    [PreserveSig] int Draw(IntPtr pimldp);
    [PreserveSig] int Remove(int i);
    [PreserveSig] int GetIcon(int i, int flags, ref IntPtr picon);
}

[ComImport, Guid("00021401-0000-0000-C000-000000000046")]
internal class ShellLink { }

[ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellLinkW
{
    [PreserveSig] int GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cchMaxPath, IntPtr pfd, uint fFlags);
}

[ComImport, Guid("0000010b-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPersistFile
{
    [PreserveSig] int GetClassID(out Guid pClassID);
    [PreserveSig] int IsDirty();
    [PreserveSig] int Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);
    [PreserveSig] int Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, bool fRemember);
    [PreserveSig] int SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);
    [PreserveSig] int GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
}

/// <summary>Acrylic（毛玻璃）窗口背景。绘制时不能铺不透明底色，未绘制的像素透出模糊后的桌面 / 窗口。</summary>
internal static class Acrylic
{
    public const int ACCENT_DISABLED = 0;
    public const int ACCENT_ENABLE_ACRYLICBLURBEHIND = 4;
    public const int WCA_ACCENT_POLICY = 19;
    public const uint TINT = 0xCC1A1B20;   // 0xAABBGGRR：80% 不透明的深灰底，叠在模糊画面上

    public static bool Set(IntPtr hwnd, int state, uint gradient)
    {
        try
        {
            var policy = new Native.ACCENT_POLICY { AccentState = state, AccentFlags = 2, GradientColor = gradient, AnimationId = 0 };
            int size = Marshal.SizeOf<Native.ACCENT_POLICY>();
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(policy, ptr, false);
                var data = new Native.WINDOWCOMPOSITIONATTRIBDATA { Attribute = WCA_ACCENT_POLICY, Data = ptr, SizeOfData = size };
                return Native.SetWindowCompositionAttribute(hwnd, ref data) != 0;
            }
            finally { Marshal.FreeHGlobal(ptr); }
        }
        catch { return false; }
    }
}

/// <summary>1.0: 全局主题。默认浅色（白色窗口）；可一键切换深色。所有窗口 / 浮层 / 虚拟桌面的颜色都从这里取。</summary>
internal static class Th
{
    public static bool IsLight = true;
    public static Color Bg, Cell, CellBorder, Accent, Text, Sub, Warn, Sep;
    public static Color BarBg, BarText, ChipBg, ChipBorder, ChipOnBg, ChipOnText, ChipOnBorder, ChipOffBg, ChipOffBorder, ChipOffText, BtnBg, BtnBorder;
    public static Color FrameBg, HudBg, HudBorder, HudText, GlassBg;
    public static uint AcrylicTint;

    static Th() { Apply(true); }

    public static void Apply(bool light)
    {
        IsLight = light;
        if (light)
        {
            Bg = Color.FromArgb(246, 247, 250);
            Cell = Color.White;
            CellBorder = Color.FromArgb(206, 212, 222);
            Accent = Color.FromArgb(37, 99, 235);
            Text = Color.FromArgb(22, 26, 36);
            Sub = Color.FromArgb(98, 106, 122);
            Warn = Color.FromArgb(190, 108, 0);
            Sep = Color.FromArgb(219, 224, 232);
            BarBg = Color.FromArgb(226, 236, 252);
            BarText = Color.FromArgb(20, 64, 150);
            ChipBg = Color.FromArgb(236, 239, 245);
            ChipBorder = Color.FromArgb(203, 210, 221);
            ChipOnBg = Color.FromArgb(37, 99, 235);
            ChipOnText = Color.White;
            ChipOnBorder = Color.FromArgb(37, 99, 235);
            ChipOffBg = Color.FromArgb(249, 250, 252);
            ChipOffBorder = Color.FromArgb(232, 235, 241);
            ChipOffText = Color.FromArgb(178, 184, 196);
            BtnBg = Color.White;
            BtnBorder = Color.FromArgb(200, 207, 218);
            FrameBg = Color.FromArgb(233, 236, 242);
            HudBg = Color.FromArgb(232, 255, 255, 255);
            HudBorder = Color.FromArgb(160, 37, 99, 235);
            HudText = Color.FromArgb(30, 41, 59);
            GlassBg = Color.FromArgb(240, 243, 247);
            AcrylicTint = 0xF2FAFBFC;   // 浅色：接近不透明的白，仍有轻微通透
        }
        else
        {
            Bg = Color.FromArgb(22, 23, 27);
            Cell = Color.FromArgb(33, 35, 42);
            CellBorder = Color.FromArgb(54, 57, 68);
            Accent = Color.FromArgb(77, 163, 255);
            Text = Color.FromArgb(232, 233, 238);
            Sub = Color.FromArgb(138, 142, 155);
            Warn = Color.FromArgb(255, 176, 84);
            Sep = Color.FromArgb(42, 44, 53);
            BarBg = Color.FromArgb(32, 46, 70);
            BarText = Color.FromArgb(232, 233, 238);
            ChipBg = Color.FromArgb(38, 40, 48);
            ChipBorder = Color.FromArgb(60, 63, 75);
            ChipOnBg = Color.FromArgb(30, 66, 110);
            ChipOnText = Color.White;
            ChipOnBorder = Color.FromArgb(77, 163, 255);
            ChipOffBg = Color.FromArgb(28, 29, 34);
            ChipOffBorder = Color.FromArgb(46, 49, 58);
            ChipOffText = Color.FromArgb(86, 91, 104);
            BtnBg = Color.FromArgb(38, 40, 48);
            BtnBorder = Color.FromArgb(60, 63, 75);
            FrameBg = Color.FromArgb(15, 16, 20);
            HudBg = Color.FromArgb(190, 16, 18, 24);
            HudBorder = Color.FromArgb(90, 110, 140);
            HudText = Color.FromArgb(225, 232, 245);
            GlassBg = Color.FromArgb(20, 21, 25);
            AcrylicTint = 0xCC1A1B20;
        }
    }
}

internal sealed class ThumbEntry
{
    public IntPtr Source;
    public IntPtr Thumb;
}

// ---------------------------------------------------------------------- layout tree

/// <summary>1.7: 虚拟屏窗口（自身最小尺寸大于格子、只能缩小显示）在格子帧（TileFrame）里的显示方式。
/// 1.7 起默认 Fill「铺满」—— DWM 缩略图直接拉伸到整个格子，不留黑边；托盘右键菜单可切换 铺满 / 宽度适配 / 高度适配 / 等比完整（1.1~1.6 的等比居中）。</summary>
internal enum FrameFit { Fill = 0, Width = 1, Height = 2, Contain = 3 }

internal static class FrameFits
{
    public static readonly string[] Names = { "铺满", "宽度适配", "高度适配", "等比完整" };
    public static readonly string[] Keys = { "fill", "width", "height", "contain" };
    public static string Key(FrameFit f) => Keys[(int)f];
    public static bool TryParse(string s, out FrameFit f)
    {
        f = FrameFit.Fill;
        if (string.IsNullOrEmpty(s)) return false;
        s = s.Trim().ToLowerInvariant();
        for (int i = 0; i < Keys.Length; i++) if (Keys[i] == s) { f = (FrameFit)i; return true; }
        return false;
    }
}

internal enum SplitDir { Row, Col }   // Row: children side by side (left -> right); Col: stacked (top -> bottom)

internal sealed class Leaf
{
    public readonly int Index;
    public Leaf(int i) { Index = i; }
}

internal sealed class SplitNode
{
    public SplitDir Dir;
    public double[] W = Array.Empty<double>();
    public object[] Kids = Array.Empty<object>();
}

/// <summary>Layout styles per tile count. Each style builds a fresh split tree whose leaves are tiled indices in reading order.</summary>
internal static class Styles
{
    private static Leaf L(int i) => new Leaf(i);

    private static double[] Eq(int k)
    {
        var a = new double[k];
        for (int i = 0; i < k; i++) a[i] = 1;
        return a;
    }

    private static SplitNode Row(double[] w, params object[] kids) => new() { Dir = SplitDir.Row, W = w, Kids = kids };
    private static SplitNode Col(double[] w, params object[] kids) => new() { Dir = SplitDir.Col, W = w, Kids = kids };

    private static object[] Leaves(int n)
    {
        var a = new object[n];
        for (int i = 0; i < n; i++) a[i] = L(i);
        return a;
    }

    // 1.5: 「1-N 主窗布局」（1 号主窗占 70% + N=n-1 个小窗在剩余 30% 的条带里排小网格）有 4 个方向：
    //      MasterDir: -1 = 非主窗布局；0=主左 1=主右 2=主上 3=主下。每个 Styles.For(n) 列表前 4 个就是这 4 个方向（下标 = 方向号）。
    //      原来的 1 主多小旧布局全部并入 4 个方向变体（不再单独存在）：上下/上1下2→主上；左2右1→主右；三行/四行/单列→主上；
    //      左1右3/上1下3（旧 50/50）也由 70/30 的 1-3 主右 / 主上 代替。只保留纯均分/网格/列类：三列(n=3)、2×2、四列(n=4)、网格 C×R、单行(n≥5)。
    public const int DirLeft = 0, DirRight = 1, DirTop = 2, DirBottom = 3;
    public static readonly string[] MasterDirNames = { "主左", "主右", "主上", "主下" };

    public static List<(string Name, Func<SplitNode> Build, int MasterDir)> For(int n)
    {
        var list = new List<(string, Func<SplitNode>, int)>();
        if (n < 2) return list;
        for (int d = 0; d < 4; d++)
        {
            int dir = d;
            list.Add(($"1-{n - 1} {MasterDirNames[d]}", () => Master(n, dir), dir));
        }
        if (n == 3)
        {
            list.Add(("三列", () => Row(new[] { 0.7, 0.15, 0.15 }, L(0), L(1), L(2)), -1));
        }
        else if (n == 4)
        {
            list.Add(("2×2", () => Col(Eq(2), Row(Eq(2), L(0), L(1)), Row(Eq(2), L(2), L(3))), -1));
            list.Add(("四列", () => Row(Eq(4), L(0), L(1), L(2), L(3)), -1));
        }
        else if (n >= 5)
        {
            // 1.1: 网格按屏幕比例自适应行列（15 窗 → 5×3 近方形格，不再固定 3 列把 15 窗压成 5 行细条）
            var gd = GridDim(n);
            list.Add(($"网格 {gd.Cols}×{gd.Rows}", () => Grid(n), -1));
            list.Add(("单行", () => Row(Eq(n), Leaves(n)), -1));
        }
        return list;
    }

    /// <summary>1.5: 每个窗数的默认风格下标（新进窗数时用）：2/3 窗 = 0（1-1 主左 / 1-2 主左）；4 窗 = 2×2；5+ 窗 = 网格 C×R。</summary>
    public static int DefaultIndex(int n)
    {
        if (n < 2) return 0;
        if (n <= 3) return 0;
        var l = For(n);
        string want = n == 4 ? "2×2" : "网格 ";
        for (int i = 0; i < l.Count; i++) if (l[i].Name == want || (want.EndsWith(" ") && l[i].Name.StartsWith(want))) return i;
        return 0;
    }

    /// <summary>1.5: 方向为 dir（0 主左 / 1 主右 / 2 主上 / 3 主下）的 1-N 主窗风格在 Styles.For(n) 里的下标；n &lt; 2 返回 -1。</summary>
    public static int MasterIndex(int n, int dir = 0)
    {
        if (n < 2) return -1;
        var l = For(n);
        for (int i = 0; i < l.Count; i++) if (l[i].MasterDir == dir) return i;
        return -1;
    }

    /// <summary>1.5: 风格的 MasterDir（-1 = 非主窗布局）；越界返回 -1。</summary>
    public static int MasterDirOf(int n, int styleIndex)
    {
        if (n < 2) return -1;
        var l = For(n);
        if (styleIndex < 0 || styleIndex >= l.Count) return -1;
        return l[styleIndex].MasterDir;
    }

    // 1.4/1.5: 1-N 主窗布局的小网格：主左/主右时在 30% 竖条里（条带宽高比 0.502）；主上/主下时在 30% 横条里（条带宽高比 5.579：2360×423）。
    //      列×行按「条带宽高比 + 近横向格子 1.2 + 少空位」自适应：
    //      竖条：N=1..4 → 1 列竖排（708×1410/705/470/352）；N=5..8 → 2 列（1-5 是 2+2+1 行）；N=9..14 → 2 列 5~7 行。
    //      横条：N=1..9 → 1 行横排（N 个等高 423 的格子）；N=10..14 → 2 行（10: 5+5，11: 6+5，12: 6+6，13: 7+6，14: 7+7）。
    private const double StripVertAspect = 0.3 * (2360.0 / 1410.0);
    private const double StripHorizAspect = 2360.0 / (0.3 * 1410.0);
    private const double MasterWasteWeight = 0.9;

    internal static (int Cols, int Rows) SmallGridDim(int n, bool vertical = true)
    {
        double stripAspect = vertical ? StripVertAspect : StripHorizAspect;
        int bestC = 1, bestR = Math.Max(1, n);
        double best = double.MaxValue;
        for (int r = 1; r <= n; r++)
        {
            int c = (n + r - 1) / r;
            double cellAspect = stripAspect * r / c;
            double waste = (double)(r * c - n) / n;
            double score = Math.Abs(Math.Log(cellAspect / GridTargetCellAspect)) + MasterWasteWeight * waste;
            if (score < best - 1e-9) { best = score; bestR = r; bestC = c; }
        }
        return (bestC, bestR);
    }

    private static SplitNode SmallGrid(int n, bool vertical)
    {
        int rows = SmallGridDim(n, vertical).Rows;
        if (rows <= 1)
        {
            var one = new object[n];
            for (int i = 0; i < n; i++) one[i] = L(i + 1);
            return Row(Eq(n), one);
        }
        int baseCount = n / rows, extra = n % rows;
        var rowNodes = new List<object>();
        int idx = 1;
        for (int r = 0; r < rows; r++)
        {
            int cnt = baseCount + (r < extra ? 1 : 0);
            var kids = new object[cnt];
            for (int c = 0; c < cnt; c++) kids[c] = L(idx++);
            rowNodes.Add(Row(Eq(cnt), kids));
        }
        return Col(Eq(rows), rowNodes.ToArray());
    }

    // 1.5: 1 号主窗（tiled[0]）占 70%：主左 = 左上主窗 + 右侧竖条小网格；主右 = 左侧竖条 + 右主窗；
    //     主上 = 上主窗 + 下方横条小网格；主下 = 上方横条 + 下主窗。小窗叶子按 1..n-1 顺序填。
    private static SplitNode Master(int n, int dir)
    {
        switch (dir)
        {
            case DirRight: return Row(new[] { 0.3, 0.7 }, SmallGrid(n - 1, true), L(0));
            case DirTop: return Col(new[] { 0.7, 0.3 }, L(0), SmallGrid(n - 1, false));
            case DirBottom: return Col(new[] { 0.3, 0.7 }, SmallGrid(n - 1, false), L(0));
            default: return Row(new[] { 0.7, 0.3 }, L(0), SmallGrid(n - 1, true));
        }
    }

    // 1.1: 网格行列自适应 —— 工作区约 2320×1410（16:9），目标让每格接近 GridTargetCellAspect 的横向矩形（又不至于太扁）。
    private const double GridAspect = 2320.0 / 1410.0;
    private const double GridTargetCellAspect = 1.2;

    /// <summary>1.1: 给 n 个窗口挑一套「列×行」（rows 行，rows 行均分）：格子宽高比 = 屏幕宽高比 × 行/列，越接近目标越好；空位越少越好。
    /// 例：n=4 → 2×2；n=15 → 5×3（不是 3×5）；n=9 → 3×3；n=16 → 4×4。</summary>
    internal static (int Cols, int Rows) GridDim(int n)
    {
        int bestR = 1, bestC = Math.Max(1, n);
        double best = double.MaxValue;
        for (int r = 1; r <= n; r++)
        {
            int c = (n + r - 1) / r;
            double cellAspect = GridAspect * r / c;
            double waste = (double)(r * c - n) / n;
            double score = Math.Abs(Math.Log(cellAspect / GridTargetCellAspect)) + 0.3 * waste;
            if (score < best - 1e-9) { best = score; bestR = r; bestC = c; }
        }
        return (bestC, bestR);
    }

    private static SplitNode Grid(int n)
    {
        int rows = GridDim(n).Rows;
        int baseCount = n / rows, extra = n % rows;
        var rowNodes = new List<object>();
        int idx = 0;
        for (int r = 0; r < rows; r++)
        {
            int cnt = baseCount + (r < extra ? 1 : 0);
            var kids = new object[cnt];
            for (int c = 0; c < cnt; c++) kids[c] = L(idx++);
            rowNodes.Add(Row(Eq(cnt), kids));
        }
        return Col(Eq(rows), rowNodes.ToArray());
    }
}

internal sealed class GutterInfo
{
    public SplitNode Node = null!;
    public int Boundary;
    public bool Vertical;          // true: vertical bar (Row split boundary, drag left/right)
    public Rectangle NodeRect;
    public Rectangle Seg;          // screen rect of the drag handle
}

/// <summary>Thin top-most, never-activated window sitting on a pane boundary; drag it to resize panes.</summary>
internal sealed class GutterForm : Form
{
    private readonly SidebarForm _deck;
    public readonly int Index;
    private bool _down;
    private bool _hot;
    // 0.5 起格子无间隔：分隔条平时完全藏起来（Opacity 0.01 而不是 0 —— 完全透明的分层窗口会点不到），
    // 鼠标移到边界附近才亮出来
    private const float IdleOpacity = 0.01f;
    private const float HotOpacity = 0.55f;
    private const float DragOpacity = 0.85f;

    public GutterForm(SidebarForm deck, int index)
    {
        _deck = deck;
        Index = index;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        TabStop = false;
        BackColor = Th.Accent;
        Opacity = IdleOpacity;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; } // WM_MOUSEACTIVATE -> MA_NOACTIVATE
        base.WndProc(ref m);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hot = true; Opacity = HotOpacity; }
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hot = false;
        if (!_down) Opacity = IdleOpacity;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _down = true;
            Capture = true;
            Opacity = DragOpacity;
            _deck.BeginGutterDrag(Index);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_down) _deck.DragGutterTo(Index, PointToScreen(e.Location));
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left && _down)
        {
            _down = false;
            Capture = false;
            Opacity = _hot ? HotOpacity : IdleOpacity;
            _deck.EndGutterDrag(Index);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(_hot ? Color.White : Th.Accent, 1f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

/// <summary>
/// Virtual-screen frame for a tile whose window refuses to shrink to the cell size:
/// covers the cell and shows the real window (positioned at its own "virtual resolution",
/// kept at the bottom of the z-order so its overflow is hidden behind neighbours) scaled to fit
/// through a DWM thumbnail, and forwards clicks to it with mapped coordinates.
/// </summary>
internal sealed class TileFrame : Form
{
    private readonly SidebarForm _deck;
    public IntPtr Target = IntPtr.Zero;      // real window shown behind this frame
    public IntPtr Thumb = IntPtr.Zero;
    public Rectangle Fit = Rectangle.Empty;  // where the scaled image is drawn (client coords; 1.7: 可能超出帧 = 被帧裁掉)
    public double ScaleX = 1, ScaleY = 1;    // 1.7: 像素映射比例（铺满 = 非等比；其余 = 等比）
    public int VirtW, VirtH;                 // real window outer size (virtual screen)
    public string Hud = "";                  // 左上角比例角标（空 = 不画）
    private Font? _font;
    private Font? _fontHud;

    public TileFrame(SidebarForm deck)
    {
        _deck = deck;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        BackColor = Th.FrameBg;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; } // WM_MOUSEACTIVATE -> MA_NOACTIVATE
        base.WndProc(ref m);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _deck.FrameMouseDown(this, e);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        _deck.FrameMouseWheel(this, e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        using (var pen = new Pen(Th.CellBorder, 1f))
            g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        if (Thumb == IntPtr.Zero)
        {
            _font ??= new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            TextRenderer.DrawText(g, "虚拟屏适配中…", _font, ClientRectangle, Th.Sub,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        if (!string.IsNullOrEmpty(Hud))
        {
            _fontHud ??= new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            var sz = TextRenderer.MeasureText(Hud, _fontHud);
            var r = new Rectangle(6, 6, sz.Width + 12, sz.Height + 4);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Rounded(r, 5))
            using (var br = new SolidBrush(Th.HudBg))
            using (var pn = new Pen(Th.HudBorder, 1f))
            {
                g.FillPath(br, path);
                g.DrawPath(pn, path);
            }
            TextRenderer.DrawText(g, Hud, _fontHud, r, Th.HudText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath Rounded(Rectangle r, int rad)
    {
        var p = new System.Drawing.Drawing2D.GraphicsPath();
        int d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

/// <summary>
/// 工作区毛玻璃背景层：在有并排窗口时铺满工作区，压在 z 序最底部（虚拟屏窗口之下、桌面之上）。
/// 以前窗口之间的 5px 缝隙直接露出桌面/别的程序，现在缝隙里看到的是模糊后的毛玻璃。
/// 不抢焦点、不接收鼠标（WS_EX_TRANSPARENT），点击缝隙仍穿透到桌面。
/// </summary>
internal sealed class GlassBackdrop : Form
{
    public bool GlassOn;

    public GlassBackdrop()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        Text = "";
        BackColor = Th.GlassBg;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.Opaque, true);
    }

    /// <summary>1.0: 主题切换后重新上 tint。</summary>
    public void ReapplyGlass()
    {
        if (!IsHandleCreated) return;
        GlassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Th.AcrylicTint);
        BackColor = Th.GlassBg;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080 | 0x00000020; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TRANSPARENT
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; } // WM_MOUSEACTIVATE -> MA_NOACTIVATE
        base.WndProc(ref m);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        GlassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Th.AcrylicTint);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (GlassOn) return;
        base.OnPaintBackground(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        if (GlassOn) g.Clear(Color.Transparent);   // 全透明像素 → DWM 亚克力透出
        else g.Clear(BackColor);                   // 不支持亚克力时退回纯色
    }
}

/// <summary>0.7: 悬停大预览浮窗 —— 鼠标停在九宫格某个格子上时，在侧栏左侧弹出的实时 DWM 缩略图大预览。
/// 不抢焦点、鼠标穿透（WS_EX_TRANSPARENT）、不进任务栏，置顶显示。</summary>
internal sealed class PreviewPopup : Form
{
    public IntPtr Target = IntPtr.Zero;
    public IntPtr Thumb = IntPtr.Zero;
    public string TitleText = "";
    public Color AccentColor => Th.Accent;
    public int TitleH = 0;            // 1.0: 预览窗不再显示程序名字，标题栏高度 0
    public int Pad = 8;

    public PreviewPopup()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        TopMost = true;
        Text = "";
        BackColor = Th.Cell;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080 | 0x00000020; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TRANSPARENT
            return cp;
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; } // WM_MOUSEACTIVATE -> MA_NOACTIVATE
        base.WndProc(ref m);
    }

    public Rectangle ContentRect()
    {
        return new Rectangle(Pad, Pad, Math.Max(1, ClientSize.Width - 2 * Pad), Math.Max(1, ClientSize.Height - TitleH - Pad));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        using (var pen = new Pen(AccentColor, 1.6f))
        using (var path = Rounded(ClientRectangle, 8))
            g.DrawPath(pen, path);
        if (Thumb == IntPtr.Zero)
        {
            using var f = new Font("Microsoft YaHei UI", 9f);
            TextRenderer.DrawText(g, "预览不可用", f, ContentRect(), Th.Sub,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        if (!string.IsNullOrEmpty(TitleText) && TitleH > 0)
        {
            using var f = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            var tr = new Rectangle(Pad + 2, ClientSize.Height - TitleH, ClientSize.Width - 2 * Pad - 4, TitleH - 2);
            TextRenderer.DrawText(g, TitleText, f, tr, Th.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath Rounded(Rectangle r, int rad)
    {
        var p = new System.Drawing.Drawing2D.GraphicsPath();
        int d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

/// <summary>1.3: 把真实桌面（用户桌面 + 公共桌面目录）里的图标名字归类成「类型 + rank」，供真实桌面网格分类排序使用。</summary>
internal static class DesktopTypeMap
{
    private static readonly HashSet<string> DocExt = new(StringComparer.OrdinalIgnoreCase)
        { ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".pdf", ".txt", ".md", ".wps", ".et", ".dps", ".csv", ".rtf", ".one", ".xmind", ".epub" };
    private static readonly HashSet<string> ImgExt = new(StringComparer.OrdinalIgnoreCase)
        { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp", ".psd", ".svg", ".ico", ".tif", ".tiff", ".ai", ".cdr" };
    private static readonly HashSet<string> MediaExt = new(StringComparer.OrdinalIgnoreCase)
        { ".mp3", ".wav", ".flac", ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".m4a", ".aac", ".ts", ".flv", ".rmvb", ".wma" };
    private static readonly HashSet<string> ArchExt = new(StringComparer.OrdinalIgnoreCase)
        { ".zip", ".rar", ".7z", ".tar", ".gz", ".bz2", ".iso", ".xz" };

    public const string TypeFolder = "文件夹";

    private static readonly Dictionary<string, string> SpecialNames = new(StringComparer.Ordinal)
    {
        { "回收站", "系统工具" }, { "Recycle Bin", "系统工具" },
        { "此电脑", "系统工具" }, { "This PC", "系统工具" },
        { "控制面板", "系统工具" }, { "Control Panel", "系统工具" },
        { "网络", "系统工具" }, { "Network", "系统工具" },
    };

    /// <summary>桌面显示名（快捷方式/网址不带扩展名）→ (类型, rank)。</summary>
    public static Dictionary<string, (string Type, int Rank)> Load()
    {
        var map = new Dictionary<string, (string, int)>(StringComparer.Ordinal);
        string[] dirs =
        {
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
        };
        foreach (var dir in dirs)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
            IEnumerable<FileSystemInfo> entries;
            try { entries = new DirectoryInfo(dir).EnumerateFileSystemInfos(); }
            catch { continue; }
            foreach (var fi in entries)
            {
                try
                {
                    if ((fi.Attributes & FileAttributes.Hidden) != 0 || (fi.Attributes & FileAttributes.System) != 0) continue;
                    string p = fi.FullName;
                    bool isDir = (fi.Attributes & FileAttributes.Directory) != 0;
                    string ext = fi.Extension.ToLowerInvariant();
                    string name = fi.Name;
                    if (!isDir && (ext == ".lnk" || ext == ".url")) name = Path.GetFileNameWithoutExtension(fi.Name);
                    if (map.ContainsKey(name)) continue;
                    string type = Classify(path: p, ext: ext, isDir: isDir);
                    int rank = type == TypeFolder ? 5 : SidebarForm.TypeRankOf(type);
                    map[name] = (type, rank);
                }
                catch { }
            }
        }
        return map;
    }

    public static string GuessSpecial(string name)
        => SpecialNames.TryGetValue(name, out var t) ? t : SidebarForm.TypeOther;

    private static string Classify(string path, string ext, bool isDir)
    {
        if (isDir) return TypeFolder;
        if (ext == ".lnk")
        {
            if (TryResolveLink(path, out string target, out bool targetDir))
            {
                if (targetDir) return TypeFolder;
                string te = Path.GetExtension(target).ToLowerInvariant();
                if (te == ".exe" || te == ".com" || te == ".bat" || te == ".cmd")
                    return SidebarForm.ClassifyType(Path.GetFileNameWithoutExtension(target));
                return TypeByExt(te) ?? SidebarForm.ClassifyType(Path.GetFileNameWithoutExtension(target));
            }
            return SidebarForm.TypeOther;
        }
        if (ext == ".url") return "浏览器";
        if (ext == ".exe" || ext == ".bat" || ext == ".cmd" || ext == ".msc")
            return ext == ".msc" ? "系统工具" : SidebarForm.ClassifyType(Path.GetFileNameWithoutExtension(path));
        return TypeByExt(ext) ?? SidebarForm.TypeOther;
    }

    private static string TypeByExt(string ext)
    {
        if (DocExt.Contains(ext)) return "办公文档";
        if (ImgExt.Contains(ext)) return "设计图形";
        if (MediaExt.Contains(ext)) return "影音播放";
        if (ArchExt.Contains(ext)) return "文件管理";
        return null;
    }

    private static bool TryResolveLink(string path, out string target, out bool isDir)
    {
        target = ""; isDir = false;
        try
        {
            var link = (IShellLinkW)new ShellLink();
            ((IPersistFile)link).Load(path, 0 /* STGM_READ */);
            var sb = new StringBuilder(1024);
            link.GetPath(sb, sb.Capacity, IntPtr.Zero, 4 /* SLGP_RAWPATH */);
            target = sb.ToString();
            if (string.IsNullOrEmpty(target)) return false;
            isDir = Directory.Exists(target);
            return true;
        }
        catch { return false; }
    }
}

internal sealed class DeskIcon
{
    public int Index;
    public string Name = "";
    public string Key = "";
    public int Occ;
    public string Type = "";
    public int Rank;
    public int X, Y;
}

internal sealed class DeskGroupInfo
{
    public string Type = "";
    public int Count;
    public int BlockCols, BlockRows;   // 该类型的九宫格块大小（列数 × 行数）
    public int Col, Row;               // 块左上角在可用网格里的列 / 行
}

internal sealed class DeskTarget
{
    public string Type = "";
    public string Name = "";
    public int Occ;
    public int X, Y;
}

/// <summary>
/// 1.3: 真实桌面网格分类排序 —— 不画自绘「虚拟桌面」、不给桌面加任何背景 / 遮罩，
/// 直接用资源管理器桌面的 SysListView32 把真实 Windows 桌面图标按「类型倒序」重排成网格：
/// 每种类型一个独立的九宫格块（近方形），块与块之间空 1 格；块从左往右排，放不下换到下一带（空 1 行）。
///
/// 1.3 关键约束（实测）：桌面开着「对齐到网格」时 ListView 只接受系统图标网格点上的坐标（步距 = LVM_GETITEMSPACING，75×78），
/// 其他坐标会被吸附；写到别的图标占着的格子时，原主人会被链式挤到下一格。
/// 因此：① 排版直接建立在系统图标网格上（起点取现有图标共同的余数 = 系统网格锚点，格子 = spacing）；
/// ② 写坐标分两阶段：先把要动的图标全部挪到屏幕下方的空暂存格，再逐个写到目标格（此时目标格必为空）。
/// 退出时把仍停在我们摆放位置上的图标原样搬回启动前的位置（运行期间用户自己拖过的保留不动）。
/// </summary>
internal sealed class DesktopArranger
{
    private readonly Action<string> _log;
    private IntPtr _lv, _defView, _hProc, _mem;
    private uint _pid;
    private double _f = 1.0;                 // 资源管理器 DPI 缩放
    private Native.POINT _clientOrigin;      // 桌面 ListView 客户区左上角的屏幕坐标
    private Native.POINT _scrollOrigin;      // 桌面 ListView 滚动原点（LVM_GETORIGIN）
    private int _spacingX = 75, _spacingY = 78;

    // 每个图标（唯一键 = 名称 + \u0001 + 出现序，重名图标也能区分）的启动前原位置 / 我们最近一次摆放并回读到的实际位置
    private readonly Dictionary<string, (int X, int Y)> _orig = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (int X, int Y)> _placed = new(StringComparer.Ordinal);
    private HashSet<(int X, int Y)> _placedPosSet = new();

    public bool Disabled;
    public bool Ok;
    public bool AutoWasOn;
    public bool GridSnap;                    // 系统桌面开着「对齐到网格」→ 只能落在系统图标网格点上
    public bool Fits = true;
    public string Err = "";
    public int TotalItems, Cols = 1, Rows = 1, CellW, CellH, StartX, StartY;
    public List<DeskGroupInfo> Groups = new();
    public List<DeskTarget> Targets = new();

    private int _lastSig = -1, _lastCount = -1;
    private long _lastAttemptAt;
    private bool _restored;

    public DesktopArranger(Action<string> log) { _log = log; }

    private void Log(string s) { try { _log(s); } catch { } }

    private static string KeyOf(string name, int occ) => name + "\u0001" + occ;

    // ---------- 打开资源管理器桌面 ListView（跨进程）

    private bool EnsureOpen()
    {
        if (_lv != IntPtr.Zero && _hProc != IntPtr.Zero && Native.IsWindow(_lv)) return true;
        CloseHandles();
        _lv = IntPtr.Zero; _defView = IntPtr.Zero;
        Native.EnumWindows((h, _) =>
        {
            IntPtr dv = Native.FindWindowExW(h, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (dv != IntPtr.Zero)
            {
                IntPtr list = Native.FindWindowExW(dv, IntPtr.Zero, "SysListView32", null);
                if (list != IntPtr.Zero) { _defView = dv; _lv = list; return false; }
            }
            return true;
        }, IntPtr.Zero);
        if (_lv == IntPtr.Zero) { Err = "desktop listview not found"; return false; }
        Native.GetWindowThreadProcessId(_lv, out _pid);
        _hProc = Native.OpenProcess(0x0008 | 0x0010 | 0x0020 | 0x0400, false, _pid);
        if (_hProc == IntPtr.Zero) { Err = "OpenProcess failed"; _lv = IntPtr.Zero; return false; }
        _mem = Native.VirtualAllocEx(_hProc, IntPtr.Zero, (IntPtr)4096, 0x3000, 0x04);
        if (_mem == IntPtr.Zero) { Err = "VirtualAllocEx failed"; CloseHandles(); _lv = IntPtr.Zero; return false; }
        uint dpi = Native.GetDpiForWindow(_lv);
        _f = dpi > 0 ? dpi / 96.0 : 1.0;
        if (Math.Abs(_f - 1.0) < 0.02) _f = 1.0;
        var c = new Native.POINT();
        Native.ClientToScreen(_lv, ref c);
        _clientOrigin = c;
        _scrollOrigin = new Native.POINT();
        var buf = new byte[8];
        IntPtr rd;
        IntPtr zp = (IntPtr)(_mem.ToInt64() + 2048);
        if (Send(Native.LVM_GETORIGIN, IntPtr.Zero, zp) != IntPtr.Zero
            && Native.ReadProcessMemory(_hProc, zp, buf, (IntPtr)8, out rd))
        {
            _scrollOrigin.X = BitConverter.ToInt32(buf, 0);
            _scrollOrigin.Y = BitConverter.ToInt32(buf, 4);
        }
        IntPtr sp = Send(Native.LVM_GETITEMSPACING, IntPtr.Zero, IntPtr.Zero);
        long spv = sp.ToInt64();
        if (spv > 0)
        {
            int sx = (short)(spv & 0xFFFF), sy = (short)((spv >> 16) & 0xFFFF);
            if (sx >= 32 && sx <= 400) _spacingX = sx;
            if (sy >= 32 && sy <= 400) _spacingY = sy;
        }
        Err = "";
        return true;
    }

    private void CloseHandles()
    {
        if (_mem != IntPtr.Zero && _hProc != IntPtr.Zero) { try { Native.VirtualFreeEx(_hProc, _mem, IntPtr.Zero, 0x8000); } catch { } }
        _mem = IntPtr.Zero;
        if (_hProc != IntPtr.Zero) { try { Native.CloseHandle(_hProc); } catch { } }
        _hProc = IntPtr.Zero;
        _defView = IntPtr.Zero;
    }

    private IntPtr Send(uint msg, IntPtr w, IntPtr l, uint timeoutMs = 1500)
    {
        if (_lv == IntPtr.Zero) return IntPtr.Zero;
        if (Native.SendMessageTimeoutW(_lv, msg, w, l, 0x0002, timeoutMs, out IntPtr res) == IntPtr.Zero) return IntPtr.Zero;
        return res;
    }

    private int ReadCount() => (int)Send(Native.LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt64();

    private string ReadItemName(int i)
    {
        if (_mem == IntPtr.Zero) return "";
        var item = new byte[96];
        BitConverter.GetBytes((uint)0x1).CopyTo(item, 0);                      // LVIF_TEXT
        BitConverter.GetBytes(i).CopyTo(item, 4);                              // iItem
        BitConverter.GetBytes(0).CopyTo(item, 8);                              // iSubItem
        BitConverter.GetBytes((long)(_mem.ToInt64() + 256)).CopyTo(item, 24);  // pszText
        BitConverter.GetBytes(260).CopyTo(item, 32);                           // cchTextMax
        IntPtr wr;
        if (!Native.WriteProcessMemory(_hProc, _mem, item, (IntPtr)item.Length, out wr)) return "";
        if (Send(Native.LVM_GETITEMTEXTW, (IntPtr)i, _mem) == IntPtr.Zero) return "";
        var txt = new byte[520];
        IntPtr rd;
        if (!Native.ReadProcessMemory(_hProc, (IntPtr)(_mem.ToInt64() + 256), txt, (IntPtr)txt.Length, out rd)) return "";
        string s = Encoding.Unicode.GetString(txt);
        int z = s.IndexOf('\0');
        return z >= 0 ? s.Substring(0, z) : s;
    }

    private bool ReadItemPos(int i, out int x, out int y)
    {
        x = y = 0;
        if (_mem == IntPtr.Zero) return false;
        IntPtr ptr = (IntPtr)(_mem.ToInt64() + 2048);
        if (Send(Native.LVM_GETITEMPOSITION, (IntPtr)i, ptr) == IntPtr.Zero) return false;
        var b = new byte[8]; IntPtr rd;
        if (!Native.ReadProcessMemory(_hProc, ptr, b, (IntPtr)8, out rd)) return false;
        x = BitConverter.ToInt32(b, 0); y = BitConverter.ToInt32(b, 4);
        return true;
    }

    // 1.3.1: 批量搬运提速 —— 只写不逐次回读，最后统一回读校验；整段关重绘，末尾一次性整屏重画。
    private const uint WM_SETREDRAW = 0x000B;

    private void SetRedraw(bool on)
    {
        if (_lv == IntPtr.Zero) return;
        Send(WM_SETREDRAW, (IntPtr)(on ? 1 : 0), IntPtr.Zero);
    }

    /// <summary>开回重绘并让桌面视图立刻整体重画一次（否则批量移动时图标会一个个跳，看起来像“动画”）。</summary>
    private void RedrawDesktopNow()
    {
        if (_lv == IntPtr.Zero) return;
        Send(WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
        IntPtr target = _defView != IntPtr.Zero ? _defView : _lv;
        Native.RedrawWindow(target, IntPtr.Zero, IntPtr.Zero,
            0x0001 /* RDW_INVALIDATE */ | 0x0004 /* RDW_ERASE */ | 0x0080 /* RDW_ALLCHILDREN */ |
            0x0100 /* RDW_UPDATENOW */ | 0x0400 /* RDW_FRAME */);
    }

    /// <summary>写一个图标的视图坐标（32 位接口，不校验不重试 —— 调用方最后统一回读校验）。</summary>
    private bool SetItemPos32(int i, int x, int y)
    {
        if (_mem == IntPtr.Zero) return false;
        var pt = new byte[8];
        BitConverter.GetBytes(x).CopyTo(pt, 0); BitConverter.GetBytes(y).CopyTo(pt, 4);
        IntPtr wr;
        IntPtr ptr = (IntPtr)(_mem.ToInt64() + 3072);
        if (!Native.WriteProcessMemory(_hProc, ptr, pt, (IntPtr)8, out wr)) return false;
        return Send(Native.LVM_SETITEMPOSITION32, (IntPtr)i, ptr) != IntPtr.Zero;
    }

    /// <summary>16 位打包坐标接口（校验失败时的兜底重试）。</summary>
    private bool SetItemPos16(int i, int x, int y)
    {
        long lp = ((long)(y & 0xFFFF) << 16) | (uint)(x & 0xFFFF);
        return Send(Native.LVM_SETITEMPOSITION, (IntPtr)i, (IntPtr)lp) != IntPtr.Zero;
    }

    private int ToViewX(int screenX) => (int)Math.Round(((screenX - _clientOrigin.X) / _f) + _scrollOrigin.X);
    private int ToViewY(int screenY) => (int)Math.Round(((screenY - _clientOrigin.Y) / _f) + _scrollOrigin.Y);

    private static int Sig(Rectangle w) => w.Width * 100000 + w.Height;

    private List<DeskIcon> ReadAllItems()
    {
        var list = new List<DeskIcon>();
        int count = ReadCount();
        if (count <= 0) return list;
        var occ = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < count; i++)
        {
            string name = ReadItemName(i);
            if (string.IsNullOrEmpty(name)) continue;
            if (!ReadItemPos(i, out int px, out int py)) continue;
            occ.TryGetValue(name, out int o);
            occ[name] = o + 1;
            list.Add(new DeskIcon { Index = i, Name = name, Key = KeyOf(name, o), Occ = o, X = px, Y = py });
        }
        return list;
    }

    // ---------- 每 800ms 检查：首次 / 工作区变化 / 图标数量变化 / 被外部重置 → 重排

    public void Tick(Rectangle workspace)
    {
        if (Disabled) return;
        if (workspace.Width < 200 || workspace.Height < 120) return;
        if (!EnsureOpen()) { Ok = false; return; }
        int count = ReadCount();
        if (count <= 0) return;
        bool hard = Sig(workspace) != _lastSig || count != _lastCount;
        bool need = !Ok || hard || ArrangementLost();
        if (!need) return;
        if (!hard && Environment.TickCount64 - _lastAttemptAt < 2500) return;   // 失败 / 外部重置冷却，避免每 800ms 轰炸资源管理器
        Arrange(workspace);
    }

    /// <summary>抽查首尾各 ≤16 个图标是否还在我们摆放的位置上：一个都不在 → 被外部整体重排（如系统刷新 / 改分辨率）。</summary>
    private bool ArrangementLost()
    {
        if (_placedPosSet.Count == 0) return true;
        int n = ReadCount();
        if (n <= 0) return true;
        int head = Math.Min(16, n), tailStart = Math.Max(0, n - 16);
        int hits = 0, probes = 0;
        for (int k = 0; k < head; k++)
        {
            probes++;
            if (ReadItemPos(k, out int x, out int y) && _placedPosSet.Contains((x, y))) hits++;
        }
        for (int i = tailStart; i < n; i++)
        {
            if (i < head) continue;
            probes++;
            if (ReadItemPos(i, out int x, out int y) && _placedPosSet.Contains((x, y))) hits++;
        }
        return probes == 0 || hits == 0;
    }

    // ---------- 网格分类排版

    /// <summary>从现有图标坐标反推系统图标网格的锚点（余数）：多数图标 x ≡ ax (mod spX)、y ≡ ay (mod spY) → 开着「对齐到网格」。</summary>
    private static bool DetectGridAnchor(List<DeskIcon> items, int spX, int spY, out int ax, out int ay)
    {
        ax = ay = 0;
        if (items.Count == 0 || spX <= 0 || spY <= 0) return false;
        var hx = new Dictionary<int, int>();
        var hy = new Dictionary<int, int>();
        int prevX = 0, prevY = 0;
        foreach (var it in items)
        {
            // 对首项之前的坐标用正模（C# 负数取模为负，这里手动归一）
            prevX = ((it.X % spX) + spX) % spX;
            prevY = ((it.Y % spY) + spY) % spY;
            hx.TryGetValue(prevX, out int c1); hx[prevX] = c1 + 1;
            hy.TryGetValue(prevY, out int c2); hy[prevY] = c2 + 1;
        }
        int bx = 0, bn = 0;
        foreach (var kv in hx) if (kv.Value > bn) { bn = kv.Value; bx = kv.Key; }
        int by = 0, bm = 0;
        foreach (var kv in hy) if (kv.Value > bm) { bm = kv.Value; by = kv.Key; }
        // 图标很少（≤4 个）时没有统计意义：只要它们的余数一致就认为是网格对齐的
        int need = items.Count <= 4 ? items.Count : Math.Max(2, (int)Math.Ceiling(items.Count * 0.6));
        if (bn < need || bm < need) return false;
        ax = bx; ay = by;
        return true;
    }

    /// <summary>≥ from 且 ≡ residue (mod step) 的最小整数。</summary>
    private static int FirstAtLeast(int from, int residue, int step)
    {
        int m = step <= 0 ? 1 : step;
        int r = ((from % m) + m) % m;
        int res = ((residue % m) + m) % m;
        int d = res - r;
        if (d < 0) d += m;
        return from + d;
    }

    /// <summary>一个类型的块形状：尽量接近正方形（按格子的物理宽高比平衡），不浪费空位。</summary>
    private static (int Bc, int Br) BlockShape(int n, int cellW, int cellH)
    {
        if (n <= 1) return (1, 1);
        double idealCols = Math.Sqrt(n * (double)Math.Max(1, cellH) / Math.Max(1, cellW));
        int bc = Math.Max(1, (int)Math.Round(idealCols));
        if (bc > n) bc = n;
        int br = (n + bc - 1) / bc;
        bc = (n + br - 1) / br;
        return (bc, br);
    }

    /// <summary>把各类型块按「从左到右、放不下换带」摆进 cols×rows 的可用网格；放不下返回 false。</summary>
    private static bool TryBlocks(List<(string Type, List<DeskIcon> Items)> groups, int cols, int rows,
        int gapC, int gapR, int cellW, int cellH, List<(int Col, int Row, int Bc, int Br)> blocks)
    {
        int penC = 0, bandRow = 0, bandH = 0;
        foreach (var g in groups)
        {
            var (bc, br) = BlockShape(g.Items.Count, cellW, cellH);
            if (bc > cols) return false;                                     // 单组比整行还宽 → 交给退化布局
            if (penC > 0 && penC + bc > cols)
            {
                penC = 0;
                bandRow += bandH + gapR;
                bandH = 0;
            }
            blocks.Add((penC, bandRow, bc, br));
            bandH = Math.Max(bandH, br);
            penC += bc + gapC;
        }
        return bandRow + bandH <= rows;
    }

    /// <summary>
    /// 两阶段搬运：先把 ops 里所有图标挪到屏下方的空暂存格（列与网格对齐、行从当前所有图标最下方再空 2 格开始），
    /// 再逐个写到目标坐标。写入目标格时所有目标格必然为空，不会被链式挤走。
    /// 1.3.1 秒排：整段关掉 listview 重绘、末尾一次性整屏重画（不再逐个图标跳过去）；写阶段不逐次回读，
    /// 最后统一回读校验（对不上的单独用 16 位接口重试再校验）。actual 返回每个 op 回读到的实际坐标（校验失败时为期望值）。
    /// </summary>
    private bool MoveAll(List<(int Index, int X, int Y)> ops, int baseX, int baseY, int cellW, int cellH, int stageCols, out int verified,
        List<(int X, int Y)>? actual = null, int maxYIn = int.MinValue)
    {
        verified = 0;
        actual?.Clear();
        if (ops.Count == 0) return true;
        if (_mem == IntPtr.Zero) return false;
        int maxY = maxYIn;
        if (maxY == int.MinValue)
        {
            int cnt = ReadCount();
            for (int i = 0; i < cnt; i++)
                if (ReadItemPos(i, out int _, out int py) && py > maxY) maxY = py;
            if (maxY == int.MinValue) maxY = baseY;
        }
        int sc = Math.Max(1, stageCols);
        int stageY0 = maxY + cellH * 2;
        var slots = new List<(int X, int Y)>(ops.Count);
        for (int k = 0; k < ops.Count; k++)
            slots.Add((baseX + (k % sc) * cellW, stageY0 + (k / sc) * cellH));

        SetRedraw(false);
        try
        {
            // 阶段一：全部进暂存格（只写不读；真写不进去的话阶段二/回读校验会发现并触发回滚）
            for (int k = 0; k < ops.Count; k++) SetItemPos32(ops[k].Index, slots[k].X, slots[k].Y);
            // 阶段二：逐个写到目标坐标（此时目标格全空）
            for (int k = 0; k < ops.Count; k++) SetItemPos32(ops[k].Index, ops[k].X, ops[k].Y);
            // 批量回读校验；对不上的用 16 位打包接口重试一次
            for (int k = 0; k < ops.Count; k++)
            {
                bool ok = ReadItemPos(ops[k].Index, out int cx, out int cy) && Math.Abs(cx - ops[k].X) <= 1 && Math.Abs(cy - ops[k].Y) <= 1;
                if (!ok)
                {
                    SetItemPos16(ops[k].Index, ops[k].X, ops[k].Y);
                    ok = ReadItemPos(ops[k].Index, out cx, out cy) && Math.Abs(cx - ops[k].X) <= 1 && Math.Abs(cy - ops[k].Y) <= 1;
                }
                if (ok) verified++;
                actual?.Add(ok ? (cx, cy) : (ops[k].X, ops[k].Y));
            }
        }
        finally
        {
            RedrawDesktopNow();
        }
        return verified == ops.Count;
    }

    private void SetAutoArrange(bool on)
    {
        if (_lv == IntPtr.Zero) return;
        long style = Native.GetWindowLongPtr(_lv, Native.GWL_STYLE).ToInt64();
        bool cur = (style & Native.LVS_AUTOARRANGE) != 0;
        if (cur == on) return;
        Native.SetWindowLongPtr(_lv, Native.GWL_STYLE, (IntPtr)(on ? (style | Native.LVS_AUTOARRANGE) : (style & ~Native.LVS_AUTOARRANGE)));
    }

    public void Arrange(Rectangle workspace)
    {
        if (Disabled) return;
        _lastAttemptAt = Environment.TickCount64;
        Err = "";
        var swArrange = System.Diagnostics.Stopwatch.StartNew();
        if (!EnsureOpen()) { Ok = false; return; }
        var items = ReadAllItems();
        int count = ReadCount();
        if (items.Count == 0) { Err = "no desktop icons"; Ok = false; _lastCount = count; return; }
        var pre = new List<(int Index, int X, int Y)>(items.Count);
        foreach (var it in items) pre.Add((it.Index, it.X, it.Y));

        var map = DesktopTypeMap.Load();
        foreach (var it in items)
        {
            if (map.TryGetValue(it.Name, out var t)) { it.Type = t.Type; it.Rank = t.Rank; }
            else { it.Type = DesktopTypeMap.GuessSpecial(it.Name); it.Rank = SidebarForm.TypeRankOf(it.Type); }
            if (!_orig.ContainsKey(it.Key)) _orig[it.Key] = (it.X, it.Y);   // 第一次见到的位置 = 启动前原位置
        }

        // 排序：类型 rank 倒序 → 类型名倒序 → 图标名升序
        var ordered = items
            .OrderByDescending(i => i.Rank)
            .ThenByDescending(i => i.Type, StringComparer.Ordinal)
            .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(i => i.Name, StringComparer.Ordinal)
            .ThenBy(i => i.Occ)
            .ToList();
        var groups = new List<(string Type, List<DeskIcon> Items)>();
        for (int i = 0; i < ordered.Count; )
        {
            int j = i;
            while (j < ordered.Count && ordered[j].Type == ordered[i].Type) j++;
            groups.Add((ordered[i].Type, ordered.GetRange(i, j - i)));
            i = j;
        }

        // 网格几何
        int vx0 = ToViewX(workspace.Left), vy0 = ToViewY(workspace.Top);
        int vx1 = ToViewX(workspace.Right), vy1 = ToViewY(workspace.Bottom);
        if (vx1 - vx0 < 240 || vy1 - vy0 < 180) { Err = "workspace too small"; Ok = false; return; }

        int spX = _spacingX, spY = _spacingY;
        bool snap = DetectGridAnchor(items, spX, spY, out int gax, out int gay);
        int cellW, cellH, baseX, baseY, cols, rows;
        if (snap)
        {
            cellW = spX; cellH = spY;
            baseX = FirstAtLeast(vx0, gax, spX);
            baseY = FirstAtLeast(vy0, gay, spY);
            // 图标中心必须落在工作区内（避免列/行压到右侧 deck 或伸出任务栏外）
            cols = Math.Max(1, (vx1 - baseX - spX / 2) / spX + 1);
            rows = Math.Max(1, (vy1 - baseY - spY / 2) / spY + 1);
        }
        else
        {
            cellW = spX + 16; cellH = spY + 10;
            baseX = vx0 + 8; baseY = vy0 + 8;
            cols = Math.Max(1, (vx1 - baseX) / cellW);
            rows = Math.Max(1, (vy1 - baseY) / cellH);
        }

        // 网格分类排版：每种类型一个独立九宫格块；先留 1 格空隙排，排不下再试无空隙，再排不下退化为整体连续网格
        var blocks = new List<(int Col, int Row, int Bc, int Br)>();
        bool fits = TryBlocks(groups, cols, rows, 1, 1, cellW, cellH, blocks);
        if (!fits) fits = TryBlocks(groups, cols, rows, 0, 1, cellW, cellH, blocks);

        var plan = new List<(DeskIcon It, int X, int Y)>(ordered.Count);
        if (fits)
        {
            for (int gi = 0; gi < groups.Count; gi++)
            {
                var blk = blocks[gi];
                var g = groups[gi].Items;
                for (int m = 0; m < g.Count; m++)
                {
                    int c = blk.Col + (m % blk.Bc);
                    int r = blk.Row + (m / blk.Bc);
                    plan.Add((g[m], baseX + c * cellW, baseY + r * cellH));
                }
            }
        }
        else
        {
            blocks.Clear();
            for (int gi = 0, m0 = 0; gi < groups.Count; gi++)
            {
                int n = groups[gi].Items.Count;
                blocks.Add((0, m0 / cols, cols, (n + cols - 1) / cols));
                m0 += n;
            }
            for (int m = 0; m < ordered.Count; m++)
                plan.Add((ordered[m], baseX + (m % cols) * cellW, baseY + (m / cols) * cellH));
        }

        // 桌面原本开着「自动排列图标」→ 运行时临时去掉 LVS_AUTOARRANGE（退出还原）
        long style = Native.GetWindowLongPtr(_lv, Native.GWL_STYLE).ToInt64();
        if ((style & Native.LVS_AUTOARRANGE) != 0)
        {
            AutoWasOn = true;
            SetAutoArrange(false);
        }

        var ops = new List<(int Index, int X, int Y)>(plan.Count);
        foreach (var p in plan) ops.Add((p.It.Index, p.X, p.Y));
        int maxY = baseY;
        foreach (var it in items) if (it.Y > maxY) maxY = it.Y;
        var actual = new List<(int X, int Y)>(plan.Count);
        bool moved = MoveAll(ops, baseX, baseY, cellW, cellH, cols, out int verified, actual, maxY);
        if (!moved)
        {
            // 半拉子状态回滚到重排前的位置
            Err = $"verify failed {verified}/{plan.Count}";
            Ok = false;
            MoveAll(pre, baseX, baseY, cellW, cellH, cols, out int back, null, maxY);
            Log($"desksort arrange FAIL {Err} rollback={back}/{pre.Count}");
            _lastAttemptAt = Environment.TickCount64;
            _lastSig = Sig(workspace);
            _lastCount = count;
            return;
        }

        // 读回每项实际位置（用 MoveAll 统一回读校验的结果，不再重复读一遍），记入 _placed（退出还原 / 用户拖动判定依据）
        _placed.Clear();
        _placedPosSet = new HashSet<(int X, int Y)>();
        Targets = new List<DeskTarget>(plan.Count);
        for (int k = 0; k < plan.Count; k++)
        {
            var p = plan[k];
            int ax = k < actual.Count ? actual[k].X : p.X, ay = k < actual.Count ? actual[k].Y : p.Y;
            _placed[p.It.Key] = (ax, ay);
            _placedPosSet.Add((p.X, p.Y));
            Targets.Add(new DeskTarget { Type = p.It.Type, Name = p.It.Name, Occ = p.It.Occ, X = p.X, Y = p.Y });
        }
        Groups = new List<DeskGroupInfo>(groups.Count);
        for (int gi = 0; gi < groups.Count; gi++)
        {
            var blk = blocks[gi];
            Groups.Add(new DeskGroupInfo
            {
                Type = groups[gi].Type, Count = groups[gi].Items.Count,
                BlockCols = blk.Bc, BlockRows = blk.Br, Col = blk.Col, Row = blk.Row,
            });
        }
        TotalItems = plan.Count;
        Cols = cols; Rows = rows; CellW = cellW; CellH = cellH; StartX = baseX; StartY = baseY;
        GridSnap = snap; Fits = fits; Ok = true;
        _lastSig = Sig(workspace);
        _lastCount = count;
        Log($"desksort arrange items={plan.Count} groups={groups.Count} grid={cols}x{rows} cell={cellW}x{cellH} start={baseX},{baseY} snap={(snap ? 1 : 0)} fits={(fits ? 1 : 0)} auto={(AutoWasOn ? 1 : 0)} verified={verified} ms={swArrange.ElapsedMilliseconds}");
    }

    // ---------- 退出还原

    public void Restore()
    {
        if (_restored) return;
        _restored = true;
        if (Disabled) { CloseHandles(); return; }
        try
        {
            if (_orig.Count == 0) { CloseHandles(); return; }
            if (!EnsureOpen()) { Log("desksort restore skip: " + Err); CloseHandles(); return; }
            var swRestore = System.Diagnostics.Stopwatch.StartNew();
            var items = ReadAllItems();
            var ops = new List<(int Index, int X, int Y)>();
            int kept = 0, already = 0;
            foreach (var it in items)
            {
                if (!_orig.TryGetValue(it.Key, out var o)) continue;
                if (_placed.TryGetValue(it.Key, out var p) && (Math.Abs(it.X - p.X) > 2 || Math.Abs(it.Y - p.Y) > 2))
                {
                    kept++;   // 运行期间用户自己拖过 / 系统挪过 → 保留它现在的位置
                    continue;
                }
                if (it.X == o.X && it.Y == o.Y) { already++; continue; }
                ops.Add((it.Index, o.X, o.Y));
            }
            int verified = 0;
            int maxY = int.MinValue;
            foreach (var it in items) if (it.Y > maxY) maxY = it.Y;
            if (ops.Count > 0)
            {
                int cw = CellW > 0 ? CellW : _spacingX, ch = CellH > 0 ? CellH : _spacingY;
                int bx = CellW > 0 ? StartX : 0, by = CellH > 0 ? StartY : 0;
                int sc = Cols > 0 ? Cols : 8;
                if (!MoveAll(ops, bx, by, cw, ch, sc, out verified, null, maxY))
                    Log($"desksort restore partial {verified}/{ops.Count}");
            }
            if (AutoWasOn) SetAutoArrange(true);
            AutoWasOn = false;
            Ok = false;
            Log($"desksort restore restored={verified}/{ops.Count} already={already} kept={kept} orig={_orig.Count} ms={swRestore.ElapsedMilliseconds}");
        }
        catch (Exception ex) { Log("desksort restore EX " + ex.Message); }
        finally { CloseHandles(); }
    }
}

public sealed class SidebarForm : Form
{
    private const uint AppBarCallbackMsg = 0x8000 + 0x42;

    // 1.0: 颜色全部跟随全局主题 Th（默认浅色，可切深色）
    private static Color BgColor => Th.Bg;
    private static Color CellColor => Th.Cell;
    private static Color CellBorder => Th.CellBorder;
    private static Color Accent => Th.Accent;
    private static Color TextColor => Th.Text;
    private static Color SubText => Th.Sub;
    private static Color WarnColor => Th.Warn;

    private readonly bool _reserveWorkArea;
    // 1.3: 真实桌面图标网格分类排序（不画假桌面 / 不加背景，直接重排真实桌面图标成一个个类型九宫格块；退出还原）
    private DesktopArranger? _deskArranger;
    private readonly bool _noDesktop = Environment.GetEnvironmentVariable("TILEDECK_NO_DESKTOP") == "1";
    private readonly string _logPath = Environment.GetEnvironmentVariable("TILEDECK_LOG");
    private readonly string _filter = Environment.GetEnvironmentVariable("TILEDECK_FILTER");

    private float _s = 1f;
    private Rectangle _workspace;
    private Native.RECT _baseWork;
    private bool _appBarRegistered;
    private bool _placingAppBar;
    private int _appBarWidth;

    // 毛玻璃背景（0.4）
    private bool _glassOn;                    // 侧栏亚克力是否生效
    private GlassBackdrop? _backdrop;         // 工作区毛玻璃背景层
    // 侧栏左边缘拖动改宽
    private bool _deckDrag;
    private int _deckDragStartX, _deckDragStartW;
    private int DeckEdge => Math.Max(4, (int)Math.Round(6 * _s));
    // 0.8: deck 可拖 150~900；1.0 起固定单列显示（不再有 2 列/翻页阈值）；1.2: 默认宽度 240 → 200
    private int DefaultDeckWidth => (int)Math.Round(200 * _s);
    private int MinDeckWidth => (int)Math.Round(150 * _s);
    private int MaxDeckWidth
    {
        get
        {
            int bw = _baseWork.Right - _baseWork.Left;
            return Math.Max(MinDeckWidth + 40, Math.Min((int)Math.Round(900 * _s), bw - (int)Math.Round(900 * _s)));
        }
    }
    private Rectangle _headerRect;
    private Rectangle _closeRect, _themeBtn;   // 1.0: 分页按钮已去掉，换成「主题切换」按钮
    private Rectangle _styleLabelRect;
    private Rectangle _styleSub1Rect, _styleDirRect, _styleSub2Rect;   // 1.4/1.5: 「1 主窗 + N 小窗」「主窗位置」「其他布局」分组小标题
    private readonly Dictionary<int, int> _masterDir = new();          // 1.5: 每个窗数上次用的 1-N 主窗方向（0 主左 1 主右 2 主上 3 主下）
    private int MasterDirFor(int n) => n >= 2 && _masterDir.TryGetValue(n, out var d) ? d : Styles.DirLeft;
    private Rectangle _hintRect;
    // 1.0: deck 固定单列 —— 候选窗口按 _cellRects（每个格子只显示缩略图，不显示名字）
    private readonly List<Rectangle> _cellRects = new();
    private readonly List<Rectangle> _thumbRects = new();
    private float _deckScale = 1f;             // 缩略图整体缩小比例（窗口太多时 < 1）
    private int _pad, _labelH;

    private Font _fontHeader, _fontLabel, _fontSmall;

    // 1.0: 单列 deck 的全部候选窗口（固定排序：类型倒序 → 程序名降序 → 标题降序 → 句柄）。不翻页，窗口全在一个列表里。
    private readonly List<IntPtr> _deck = new();
    private readonly List<IntPtr> _tiled = new();
    private readonly Dictionary<IntPtr, ThumbEntry> _thumbs = new();
    private readonly Dictionary<IntPtr, string> _titles = new();
    private readonly System.Windows.Forms.Timer _timer;
    private string _status = "";
    private DateTime _statusUntil = DateTime.MinValue;

    // layout styles / resizable splits
    // 1.4: 快速排版 chips 常显：Enabled=false 的灰掉（不可点，点了只在状态栏提示还差几个窗口）
    private sealed class ChipInfo { public Rectangle Rect; public int Kind; public int Index; public string Text = ""; public bool Enabled = true; public int Need = 2; }
    private readonly List<ChipInfo> _chips = new();
    private readonly Dictionary<int, int> _styleByN = new();
    private SplitNode _tree;
    private int _treeCount = -1;
    private int _chipN = 0;
    private int _gapG = 5;
    private List<GutterInfo> _gutters = new();
    private readonly List<GutterForm> _gutterForms = new();
    private int _dragGutter = -1;

    // virtual-screen (scaled) tiles
    private sealed class TileExpect
    {
        public IntPtr H;
        public Rectangle Rect;   // expected outer window rect on screen
        public bool Scaled;
        public int VirtW, VirtH;
        // 1.1: 自由格（程序本身不大 → 不被强制铺满，按自己大小放在格子里，可格内拖动/拉边改大小）
        public bool Free;
        public Rectangle Cell;   // 该格边界（自由格夹取范围）
    }
    private readonly List<TileExpect> _expect = new();
    private readonly List<TileFrame> _frames = new();
    private readonly Dictionary<IntPtr, Size> _minSize = new();

    // 1.2: 格内自定义（"自由格"）—— 默认所有并排窗口都铺满格子；只有用户亲手拖过 / 拉过大小（Touched）才记录：
    //     WantW/H = 用户最后一次在格内调整出的尺寸，OffX/OffY = 相对格子左上角的偏移。
    private sealed class FreeState { public int WantW, WantH; public int? OffX, OffY; public bool Touched; }
    private readonly Dictionary<IntPtr, FreeState> _free = new();
    private IntPtr _freeDragH = IntPtr.Zero;
    private System.Windows.Forms.Timer? _dragClampTimer;

    // 1.1: 显示放大（缩放档位 / 100% 原始像素 / 拖动平移 / Ctrl+滚轮 / 双击切换）已整体移除 ——
    //     只是强制放大显示，没意义。TileFrame 现在只用于「虚拟屏适配」（窗口最小尺寸大于格子时的等比缩小）。

    // 0.8: 取消 0.5 的「deck 独占显示 / 强制最小化其它程序」—— deck 只是一个单独的停靠 app，不干预用户自己打开/切换/摆放的窗口。
    //     这里记下每个被并排窗口加入前的原位置与最大化状态，移出并排 / 被顶替 / 退出时还原回去。
    private readonly Dictionary<IntPtr, (Rectangle Rect, bool Zoomed)> _origState = new();
    // 0.8: 前台激活是异步的（跨线程 WM_ACTIVATE 完成后系统可能又把虚拟屏窗抬回上面）→ 排版结束后隔一小会儿再压一次 z 序
    private System.Windows.Forms.Timer? _zFixTimer;

    // 0.6: 固定排序用的进程名缓存 + 平铺窗口拖动拦截（WinEvent hook）
    private readonly Dictionary<IntPtr, string> _procNames = new();
    // 0.9: 固定排序用的类型缓存（进程名 → 类型）
    private readonly Dictionary<IntPtr, string> _types = new();
    private IntPtr _moveHook;
    private Native.WinEventProcDelegate _moveHookProc;

    // 1.2: 右下角系统托盘图标（程序菜单）：左键把侧栏激活到前台，右键菜单 = 简单设置（浅色/深色主题、窗口显示方式、重置窗口比例、清空并排）+ 退出
    private NotifyIcon? _tray;
    private ContextMenuStrip? _trayMenu;
    private Icon? _trayIcon;
    private ToolStripMenuItem? _trayThemeLight, _trayThemeDark, _trayReset, _trayClear;
    // 1.7: 虚拟屏显示方式（铺满 / 宽度适配 / 高度适配 / 等比完整）—— 托盘右键子菜单；默认铺满
    private FrameFit _frameFit = FrameFit.Fill;
    private ToolStripMenuItem? _trayFitMenu;
    private ToolStripMenuItem?[] _trayFitItems = new ToolStripMenuItem?[4];
    // 1.9: 接管任务栏 = deck 独占控制所有程序的显示（不隐藏 Windows 任务栏）：不在当前显示集合里的窗口全部 SW_HIDE 收进 deck，
    //      只能通过点 deck 槽位显示（左键单窗 / 右键并排）；新窗口自动收进 deck；切回不接管或退出把收起的窗口全部恢复。默认不接管
    private bool _takeTaskbar;
    private bool _startTakeTaskbar;
    private ToolStripMenuItem? _trayTaskbarOn, _trayTaskbarOff;
    private sealed class StowedInfo { public bool Iconic, Zoomed; }
    private readonly Dictionary<IntPtr, StowedInfo> _stowed = new();       // 被 deck 收起（SW_HIDE）的窗口 → 收起前的状态
    private readonly HashSet<IntPtr> _stowFailed = new();                  // 无法隐藏的窗口（管理员权限 UIPI），避免每 tick 重试刷日志

    // 0.7: 悬停大预览（鼠标停在九宫格格子上 → 侧栏左侧弹出实时大缩略图）
    private PreviewPopup? _preview;
    private System.Windows.Forms.Timer? _hoverTimer;
    private int _hoverIdx = -1;
    private IntPtr _hoverH = IntPtr.Zero;

    public SidebarForm(bool reserveWorkArea)
    {
        _reserveWorkArea = reserveWorkArea;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = BgColor;
        Text = "TileDeck";
        KeyPreview = true;
        // Opaque：背景不自动铺色 —— 毛玻璃模式下没画到的像素要透出 DWM 亚克力
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Opaque, true);

        _timer = new System.Windows.Forms.Timer { Interval = 800 };
        _timer.Tick += (_, _) => { TryRefresh(); TickDesktop(); };
        // 1.7: 启动时的虚拟屏显示方式（默认铺满；调试变量 TILEDECK_FIT=fill|width|height|contain，平时用托盘右键菜单切）
        _frameFit = FrameFits.TryParse(Environment.GetEnvironmentVariable("TILEDECK_FIT"), out var ff0) ? ff0 : FrameFit.Fill;
        // 1.9: 启动时是否接管任务栏 = deck 独占控制所有程序的显示（默认不接管；调试变量 TILEDECK_TAKE_TASKBAR=1，平时用托盘右键菜单切）
        _startTakeTaskbar = Environment.GetEnvironmentVariable("TILEDECK_TAKE_TASKBAR") == "1";
        _hoverTimer = new System.Windows.Forms.Timer { Interval = 140 };
        _hoverTimer.Tick += (_, _) => { _hoverTimer!.Stop(); ShowHoverPreview(); };
        _zFixTimer = new System.Windows.Forms.Timer { Interval = 150 };
        _zFixTimer.Tick += (_, _) =>
        {
            _zFixTimer!.Stop();
            try { PushScaledBelowBackdrop(); PlaceBackdrop(); } catch { }
        };
        // 1.1: 自由格拖动/拉边时每 tick 把窗口夹回格子边界内（Windows 不提供中途拦截 resize/move 的钩子）
        _dragClampTimer = new System.Windows.Forms.Timer { Interval = 12 };
        _dragClampTimer.Tick += (_, _) => FreeDragTick();
    }

    /// <summary>1.1: 自由格拖动中 → 每次 tick 把窗口夹回它所属的格子（超出部分立刻拉回来）。</summary>
    private void FreeDragTick()
    {
        if (_freeDragH == IntPtr.Zero) { _dragClampTimer?.Stop(); return; }
        var e = _expect.FirstOrDefault(x => x.H == _freeDragH);
        if (e == null || e.Scaled || !Native.IsWindow(_freeDragH)) return;
        ClampFreeWindow(_freeDragH, e, false);
    }

    // ------------------------------------------------------------------ 0.7 悬停大预览

    private void ClearHover()
    {
        if (_hoverTimer != null) _hoverTimer.Stop();
        _hoverIdx = -1;
        _hoverH = IntPtr.Zero;
        HidePreview();
        LogStateQuiet();
    }

    private void HidePreview()
    {
        if (_preview == null || _preview.IsDisposed) return;
        if (_preview.Thumb != IntPtr.Zero) { Native.DwmUnregisterThumbnail(_preview.Thumb); _preview.Thumb = IntPtr.Zero; }
        _preview.Target = IntPtr.Zero;
        if (_preview.Visible) _preview.Hide();
    }

    private void ShowHoverPreview()
    {
        if (_hoverIdx < 0 || _hoverIdx >= _deck.Count) return;
        IntPtr h = _deck[_hoverIdx];
        if (h == IntPtr.Zero || !Native.IsWindow(h)) return;
        ShowPreviewFor(h);
    }

    private void ShowPreviewFor(IntPtr h)
    {
        if (_preview == null || _preview.IsDisposed) _preview = new PreviewPopup();
        int S(int v) => (int)Math.Round(v * _s);
        int W = S(640), H = S(400);
        _preview.TitleH = 0;                 // 1.0: 预览窗不显示名字
        _preview.Pad = S(8);
        _preview.BackColor = Th.Cell;

        // 位置：侧栏左边 12px，垂直对准（当前）鼠标所在格子的中线；夹在屏幕内
        int anchorY = Bounds.Top + ClientSize.Height / 2;
        if (_hoverIdx >= 0) anchorY = Bounds.Top + _cellRects[_hoverIdx].Top + _cellRects[_hoverIdx].Height / 2;
        var scr = Screen.FromRectangle(Bounds).Bounds;
        int x = Bounds.Left - W - S(12);
        if (x < scr.Left + 8) x = scr.Left + 8;
        int y = Math.Clamp(anchorY - H / 2, scr.Top + 8, scr.Bottom - H - 8);
        var want = new Rectangle(x, y, W, H);

        bool sameTarget = _preview.Visible && _preview.Target == h;
        if (_preview.Bounds != want) _preview.Bounds = want;
        if (!sameTarget)
        {
            if (_preview.Thumb != IntPtr.Zero) { Native.DwmUnregisterThumbnail(_preview.Thumb); _preview.Thumb = IntPtr.Zero; }
            _preview.Target = h;
            _preview.TitleText = "";
            if (!_preview.Visible) _preview.Show();
            if (Native.DwmRegisterThumbnail(_preview.Handle, h, out IntPtr th) == 0) _preview.Thumb = th;
        }
        else
        {
            _preview.TitleText = "";
        }
        if (_preview.Thumb != IntPtr.Zero)
        {
            Rectangle dest = FitThumb(_preview.ContentRect(), h);
            var props = new Native.DWM_THUMBNAIL_PROPERTIES
            {
                dwFlags = Native.DWM_TNP_RECTDESTINATION | Native.DWM_TNP_VISIBLE | Native.DWM_TNP_OPACITY,
                rcDestination = new Native.RECT { Left = dest.Left, Top = dest.Top, Right = dest.Right, Bottom = dest.Bottom },
                opacity = 255,
                fVisible = true,
                fSourceClientAreaOnly = false,
            };
            Native.DwmUpdateThumbnailProperties(_preview.Thumb, ref props);
        }
        _preview.Invalidate();
        LogLine($"preview show target=[{TitleOf(h)}] idx={_hoverIdx} rect={want.X},{want.Y},{want.Width},{want.Height}");
        LogStateQuiet();
    }

    /// <summary>看门狗/刷新时调用：预览中的窗口若已不在当前页或已销毁就收起，否则跟着更新尺寸/标题。</summary>
    private void RefreshPreview()
    {
        if (_preview == null || _preview.IsDisposed) return;
        if (!_preview.Visible && _hoverIdx < 0) return;
        IntPtr target = _preview.Visible ? _preview.Target : IntPtr.Zero;
        if (target == IntPtr.Zero) return;
        bool stillThere = false;
        foreach (var x in _deck) if (x == target && Native.IsWindow(target)) { stillThere = true; break; }
        if (!stillThere) { ClearHover(); return; }
        ShowPreviewFor(target);
    }

    private void LogStateQuiet()
    {
        try { if (!string.IsNullOrEmpty(_logPath)) LogState(); } catch { }
    }

    // ------------------------------------------------------------------ lifecycle

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // 1.0: 浅色主题下侧栏用不透明纯色铺底（白色窗口质感，文字更锐利）；深色主题沿用亚克力毛玻璃
        _glassOn = !Th.IsLight && Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Th.AcrylicTint);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // 毛玻璃模式：背景交给 DWM 亚克力（没画到的像素 = 透明 → 透出模糊后的桌面）；
        // 纯色回退时由 OnPaint 开头的 Clear 铺底
        if (_glassOn) return;
        base.OnPaintBackground(e);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _s = DeviceDpi / 96f;
        _fontHeader = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        _fontLabel = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        _fontSmall = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);

        PositionSidebar();
        LayoutRects();
        _chipN = _tiled.Count;

        // 1.3: 真实桌面网格分类排序（TILEDECK_NO_DESKTOP=1 时只记录状态 desksort=0|disabled、不碰真实桌面）
        _deskArranger = new DesktopArranger(LogLine) { Disabled = _noDesktop };
        if (!_noDesktop) TickDesktop();

        // 0.6: 监听系统「窗口要开始移动/缩放」事件 → 平铺窗口的拖动被取消（只保留分隔条拖动）
        _moveHookProc = OnMoveSizeEvent;
        _moveHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_MOVESIZESTART, Native.EVENT_SYSTEM_MOVESIZEEND,
            IntPtr.Zero, _moveHookProc, 0, 0, Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
        LogLine($"movehook=0x{_moveHook.ToInt64():X}");

        TryRefresh();
        // 1.9: 启动时按调试变量接管任务栏（必须在 TryRefresh 拿到候选窗口之后，才能把非显示窗口收进 deck）
        if (_startTakeTaskbar) SetTaskbarTakeover(true);
        LogState();
        _timer.Start();
        SetupTray();
    }

    // ------------------------------------------------------------------ 1.3 真实桌面图标网格分类排序

    /// <summary>1.3: 每 800ms / 工作区变化时驱动真实桌面重排；状态变化时刷新 state.txt。</summary>
    private void TickDesktop()
    {
        if (_deskArranger == null || _deskArranger.Disabled) return;
        if (_workspace.Width < 200) return;
        bool wasOk = _deskArranger.Ok;
        int before = _deskArranger.Targets.Count;
        _deskArranger.Tick(_workspace);
        if (_deskArranger.Ok != wasOk || _deskArranger.Targets.Count != before) LogStateQuiet();
    }

    // ------------------------------------------------------------------ 1.2 托盘图标（右下角程序菜单）

    private void SetupTray()
    {
        try
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Opening += (_, _) => UpdateTrayMenu();
            _trayThemeLight = new ToolStripMenuItem("浅色主题", null, (_, _) => SetTheme(true));
            _trayThemeDark = new ToolStripMenuItem("深色主题", null, (_, _) => SetTheme(false));
            // 1.8: 接管任务栏 / 不接管任务栏（默认不接管）
            _trayTaskbarOn = new ToolStripMenuItem("接管任务栏", null, (_, _) => SetTaskbarTakeover(true));
            _trayTaskbarOff = new ToolStripMenuItem("不接管任务栏（默认）", null, (_, _) => SetTaskbarTakeover(false));
            _trayReset = new ToolStripMenuItem("重置窗口比例", null, (_, _) => ResetProportions());
            _trayClear = new ToolStripMenuItem("清空并排（还原窗口）", null, (_, _) => ClearAllTiled());
            // 1.7: 虚拟屏程序在格子里的显示方式子菜单（默认铺满；切换后立即重算所有虚拟屏帧）
            _trayFitMenu = new ToolStripMenuItem("窗口显示方式");
            for (int fi0 = 0; fi0 < FrameFits.Names.Length; fi0++)
            {
                var fv = (FrameFit)fi0;
                var item = new ToolStripMenuItem(FrameFits.Names[fi0] + (fi0 == 0 ? "（默认）" : ""), null, (_, _) => SetFrameFit(fv));
                _trayFitItems[fi0] = item;
                _trayFitMenu.DropDownItems.Add(item);
            }
            var exit = new ToolStripMenuItem("退出 TileDeck", null, (_, _) => Close());
            _trayMenu.Items.Add(new ToolStripMenuItem("TileDeck 1.9.0") { Enabled = false });
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayThemeLight);
            _trayMenu.Items.Add(_trayThemeDark);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayTaskbarOn);
            _trayMenu.Items.Add(_trayTaskbarOff);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayFitMenu);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayReset);
            _trayMenu.Items.Add(_trayClear);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(exit);
            LogLine("tray fit items=" + string.Join(",", FrameFits.Names));
            LogLine("tray taskbar items=接管任务栏,不接管任务栏（默认）");
            SyncTaskbarChecks();
            _trayIcon = MakeTrayIcon();
            _tray = new NotifyIcon
            {
                Icon = _trayIcon,
                Text = "TileDeck — 窗口坞（右键：设置 / 退出）",
                ContextMenuStrip = _trayMenu,
                Visible = true,
            };
            _tray.MouseClick += (_, me) => { if (me.Button == MouseButtons.Left) ActivateSidebar(); };
            LogLine("tray ready");
            LogState();
        }
        catch (Exception ex) { LogLine("tray EX: " + ex.Message); }
    }

    private void UpdateTrayMenu()
    {
        if (_trayThemeLight != null) _trayThemeLight.Checked = Th.IsLight;
        if (_trayThemeDark != null) _trayThemeDark.Checked = !Th.IsLight;
        if (_trayFitMenu != null) _trayFitMenu.Enabled = true;
        for (int fi1 = 0; fi1 < _trayFitItems.Length; fi1++)
            if (_trayFitItems[fi1] != null) _trayFitItems[fi1]!.Checked = (int)_frameFit == fi1;
        if (_trayReset != null) _trayReset.Enabled = _tiled.Count >= 2;
        if (_trayClear != null) _trayClear.Enabled = _tiled.Count > 0;
        SyncTaskbarChecks();
        LogLine($"traymenu open tiled={_tiled.Count} light={(Th.IsLight ? 1 : 0)} fit={FrameFits.Key(_frameFit)} taskbar={(_takeTaskbar ? 1 : 0)}");
    }

    /// <summary>1.2: 托盘左键 → 把侧栏（deck）带到前台。</summary>
    private void ActivateSidebar()
    {
        try
        {
            if (!Visible) Show();
            Native.SetForegroundWindow(Handle);
            LogLine("tray activate");
        }
        catch { }
    }

    /// <summary>1.2: 托盘菜单「清空并排」—— 所有并排窗口还原回加入前的位置，回到 n=0（虚拟桌面重新出现）。
    /// 1.9: 接管任务栏时，还原后的窗口再收进 deck（不留在桌面上）。</summary>
    private void ClearAllTiled()
    {
        var olds = _tiled.ToList();
        _tiled.Clear();
        foreach (var h in olds) { ClearTileDecor(h); RestoreOriginal(h); if (_takeTaskbar) StowWindow(h); }
        _free.Clear();
        ApplyLayout(false, IntPtr.Zero);
        LogLine("tray clear tiled");
    }

    private static Icon MakeTrayIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var bg = new SolidBrush(Color.FromArgb(37, 99, 235));
            using var path = RoundRect(new Rectangle(1, 1, 30, 30), 7f);
            g.FillPath(bg, path);
            using var wb = new SolidBrush(Color.White);
            // 左大格 + 右侧上下两小格（左1右2 布局的缩略图标）
            g.FillRectangle(wb, 6, 7, 12, 18);
            g.FillRectangle(wb, 20, 7, 6, 8);
            g.FillRectangle(wb, 20, 17, 6, 8);
        }
        IntPtr hIcon = bmp.GetHicon();
        try { return (Icon)Icon.FromHandle(hIcon).Clone(); }
        finally { Native.DestroyIcon(hIcon); }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        if (_tray != null) { try { _tray.Visible = false; _tray.Dispose(); } catch { } _tray = null; }
        if (_trayMenu != null) { try { _trayMenu.Dispose(); } catch { } _trayMenu = null; }
        if (_trayIcon != null) { try { _trayIcon.Dispose(); } catch { } _trayIcon = null; }
        if (_moveHook != IntPtr.Zero) { Native.UnhookWinEvent(_moveHook); _moveHook = IntPtr.Zero; }
        foreach (var f in _frames)
        {
            try
            {
                if (f.Thumb != IntPtr.Zero) Native.DwmUnregisterThumbnail(f.Thumb);
                f.Close();
            }
            catch { }
        }
        _frames.Clear();
        foreach (var f in _gutterForms)
        {
            try { f.Close(); } catch { }
        }
        _gutterForms.Clear();
        foreach (var t in _thumbs.Values) Native.DwmUnregisterThumbnail(t.Thumb);
        _thumbs.Clear();
        if (_hoverTimer != null) { _hoverTimer.Stop(); _hoverTimer.Dispose(); _hoverTimer = null; }
        if (_zFixTimer != null) { _zFixTimer.Stop(); _zFixTimer.Dispose(); _zFixTimer = null; }
        if (_dragClampTimer != null) { _dragClampTimer.Stop(); _dragClampTimer.Dispose(); _dragClampTimer = null; }
        _freeDragH = IntPtr.Zero;
        if (_preview != null)
        {
            try
            {
                if (_preview.Thumb != IntPtr.Zero) Native.DwmUnregisterThumbnail(_preview.Thumb);
                _preview.Close(); _preview.Dispose();
            }
            catch { }
            _preview = null;
        }
        if (_backdrop != null)
        {
            try { _backdrop.Close(); _backdrop.Dispose(); } catch { }
            _backdrop = null;
        }
        // 1.3: 退出时把真实桌面图标还原到启动前的位置
        if (_deskArranger != null)
        {
            try { _deskArranger.Restore(); } catch { }
            _deskArranger = null;
        }
        // 0.8: 退出时把还留在并排里的窗口还原到加入前的原位置
        foreach (var h in _origState.Keys.ToList()) RestoreOriginal(h);
        // 1.9: 退出时把接管期间收进 deck 的窗口全部恢复显示（并排窗口已在上一步还原原位置；Windows 任务栏本来就没动）
        if (_stowed.Count > 0) UnstowAll(true);
        _stowFailed.Clear();
        _takeTaskbar = false;
        RemoveAppBar();
        base.OnFormClosed(e);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (_appBarRegistered && m.Msg == (int)AppBarCallbackMsg && m.WParam.ToInt64() == Native.ABN_POSCHANGED)
        {
            if (!_placingAppBar) PlaceAppBar();
        }
    }

    private void PositionSidebar()
    {
        var scr = Screen.PrimaryScreen;
        var wa = scr.WorkingArea;
        _baseWork = new Native.RECT { Left = wa.Left, Top = wa.Top, Right = wa.Right, Bottom = wa.Bottom };
        _appBarWidth = Math.Clamp(DefaultDeckWidth, MinDeckWidth, MaxDeckWidth);

        if (_reserveWorkArea)
        {
            RegisterAppBar();
        }
        else
        {
            Bounds = new Rectangle(wa.Right - _appBarWidth, wa.Top, _appBarWidth, wa.Height);
            _workspace = new Rectangle(wa.Left, wa.Top, wa.Width - _appBarWidth, wa.Height);
        }
    }

    // ------------------------------------------------------------------ 1.9 接管任务栏（deck 独占控制窗口显示，不隐藏 Windows 任务栏）

    /// <summary>1.9: 把一个窗口收进 deck（SW_HIDE：屏幕 / 任务栏 / Alt-Tab 都看不到，DWM 缩略图仍保留最后画面）。</summary>
    private bool StowWindow(IntPtr h, bool log = true)
    {
        if (h == IntPtr.Zero || !Native.IsWindow(h) || _tiled.Contains(h)) return false;
        if (!Native.IsWindowVisible(h)) return false;
        if (_stowed.ContainsKey(h) || _stowFailed.Contains(h)) return false;
        var info = new StowedInfo { Iconic = Native.IsIconic(h), Zoomed = Native.IsZoomed(h) };
        Native.ShowWindow(h, Native.SW_HIDE);
        if (Native.IsWindowVisible(h))
        {
            // 管理员权限窗口：UIPI 拒绝 SW_HIDE，无法接管
            _stowFailed.Add(h);
            if (log) LogLine($"takeover stow fail hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
            return false;
        }
        _stowed[h] = info;
        if (log) LogLine($"takeover stow hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
        return true;
    }

    /// <summary>1.9: 把收进 deck 的窗口恢复显示（恢复成收起前的普通/最大化/最小化状态，不抢焦点）。</summary>
    private bool UnstowWindow(IntPtr h, bool log = true)
    {
        if (!_stowed.TryGetValue(h, out var info)) return false;
        _stowed.Remove(h);
        if (!Native.IsWindow(h)) return false;
        if (info.Iconic) Native.ShowWindow(h, Native.SW_SHOWMINNOACTIVE);
        else
        {
            Native.ShowWindow(h, Native.SW_SHOWNA);
            if (info.Zoomed && !Native.IsZoomed(h)) Native.ShowWindow(h, Native.SW_SHOWMAXIMIZED);
        }
        if (log) LogLine($"takeover unstow hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
        return true;
    }

    /// <summary>1.9: 从 deck 点选一个被收起的窗口去显示：只移除收起记录（随后的 ApplyLayout / ActivateWindow 会把它显示出来）。</summary>
    private void MarkTakenFromDeck(IntPtr h)
    {
        if (_stowed.Remove(h))
            LogLine($"takeover unstow hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
    }

    private int UnstowAll(bool log)
    {
        int cnt = 0;
        foreach (var h in _stowed.Keys.ToList()) if (UnstowWindow(h, log)) cnt++;
        _stowed.Clear();
        _stowFailed.Clear();
        if (log && cnt > 0) LogLine($"takeover restored count={cnt}");
        return cnt;
    }

    /// <summary>1.9: 接管状态下：把任何可见但不在当前显示集合（_tiled）里的候选窗口收进 deck；被外部重新显示出来的再藏回去。</summary>
    private bool EnforceTakeoverStow()
    {
        if (!_takeTaskbar) return false;
        bool any = false;
        foreach (var dead in _stowed.Keys.Where(k => !Native.IsWindow(k)).ToList()) { _stowed.Remove(dead); any = true; }
        foreach (var dead in _stowFailed.Where(k => !Native.IsWindow(k)).ToList()) _stowFailed.Remove(dead);
        var tiled = new HashSet<IntPtr>(_tiled);
        foreach (var h in _deck.ToList())
        {
            if (h == IntPtr.Zero || tiled.Contains(h) || !Native.IsWindow(h) || _stowFailed.Contains(h)) continue;
            if (!Native.IsWindowVisible(h)) continue;
            if (_stowed.ContainsKey(h))
            {
                Native.ShowWindow(h, Native.SW_HIDE);
                if (Native.IsWindowVisible(h))
                {
                    _stowed.Remove(h);
                    _stowFailed.Add(h);
                    LogLine($"takeover stow fail hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
                }
                else
                {
                    LogLine($"takeover restow hwnd=0x{h.ToInt64():X} title=[{TitleOf(h)}]");
                }
                any = true;
            }
            else if (StowWindow(h)) any = true;
        }
        return any;
    }

    private void SyncTaskbarChecks()
    {
        if (_trayTaskbarOn != null) _trayTaskbarOn.Checked = _takeTaskbar;
        if (_trayTaskbarOff != null) _trayTaskbarOff.Checked = !_takeTaskbar;
    }

    /// <summary>1.9: 切换「接管任务栏」（deck 独占控制所有程序的显示）：不隐藏 Windows 任务栏、工作区/侧栏尺寸不变。
    /// 开启 = 所有不在 deck 当前显示集合里的窗口隐藏收进 deck；关闭 = 把被收起的窗口全部恢复显示。</summary>
    private void SetTaskbarTakeover(bool on)
    {
        if (_takeTaskbar == on) { SyncTaskbarChecks(); return; }
        _takeTaskbar = on;
        if (on)
        {
            TryRefresh();   // RefreshWindows 末尾 EnforceTakeoverStow：把所有非显示窗口收进 deck
            LogLine($"taskbar takeover=1 mode=deck-only stowed={_stowed.Count} tiled={_tiled.Count}");
        }
        else
        {
            int restored = UnstowAll(true);
            LogLine($"taskbar takeover=0 mode=free restored={restored}");
        }
        SyncTaskbarChecks();
        Invalidate();
        LogState();
    }

    private void RegisterAppBar()
    {
        var abd = new Native.APPBARDATA
        {
            cbSize = Marshal.SizeOf<Native.APPBARDATA>(),
            hWnd = Handle,
            uCallbackMessage = AppBarCallbackMsg,
            uEdge = Native.ABE_RIGHT,
        };
        Native.SHAppBarMessage(Native.ABM_NEW, ref abd);
        _appBarRegistered = true;
        PlaceAppBar();
    }

    private void PlaceAppBar()
    {
        if (!_appBarRegistered) return;
        _placingAppBar = true;
        try
        {
            var abd = new Native.APPBARDATA
            {
                cbSize = Marshal.SizeOf<Native.APPBARDATA>(),
                hWnd = Handle,
                uEdge = Native.ABE_RIGHT,
                rc = _baseWork,
            };
            Native.SHAppBarMessage(Native.ABM_QUERYPOS, ref abd);
            abd.rc.Left = abd.rc.Right - _appBarWidth;
            Native.SHAppBarMessage(Native.ABM_SETPOS, ref abd);

            int w = abd.rc.Right - abd.rc.Left;
            int h = abd.rc.Bottom - abd.rc.Top;
            if (w > 0 && h > 0)
                Bounds = new Rectangle(abd.rc.Left, abd.rc.Top, w, h);

            _workspace = new Rectangle(_baseWork.Left, _baseWork.Top, abd.rc.Left - _baseWork.Left, _baseWork.Bottom - _baseWork.Top);
        }
        finally
        {
            _placingAppBar = false;
        }
    }

    private void RemoveAppBar()
    {
        if (!_appBarRegistered) return;
        _appBarRegistered = false;
        var abd = new Native.APPBARDATA { cbSize = Marshal.SizeOf<Native.APPBARDATA>(), hWnd = Handle };
        Native.SHAppBarMessage(Native.ABM_REMOVE, ref abd);
    }

    /// <summary>1.0: deck 固定单列 —— 所有候选窗口自上而下排一列缩略图；放不下时整体等比缩小（_deckScale），不翻页。
    /// chips 固定贴底（状态栏上方）；先量 chips 高度，再把它上面的剩余空间全给缩略图列。</summary>
    private void LayoutRects()
    {
        int w = ClientSize.Width, h = ClientSize.Height;
        int S(int v) => (int)Math.Round(v * _s);

        _headerRect = new Rectangle(0, 0, w, S(42));
        int btn = S(26);
        _closeRect = new Rectangle(w - S(8) - btn, (_headerRect.Height - btn) / 2, btn, btn);
        _themeBtn = new Rectangle(_closeRect.X - S(4) - btn, _closeRect.Y, btn, btn);

        _pad = S(12);
        _labelH = 0;
        int top = _headerRect.Bottom;
        int statusTop = h - S(34);

        _chips.Clear();
        _styleLabelRect = Rectangle.Empty;
        _styleSub1Rect = Rectangle.Empty;
        _styleDirRect = Rectangle.Empty;
        _styleSub2Rect = Rectangle.Empty;
        int chipsH = BuildChips(0, w, S);
        int chipsTop = statusTop - S(8) - chipsH;
        if (chipsH > 0) BuildChips(chipsTop, w, S);

        _cellRects.Clear();
        _thumbRects.Clear();
        _deckScale = 1f;
        int n = _deck.Count;
        int gridTop = top;
        int gridBottomMax = Math.Max(gridTop + S(16), (chipsH > 0 ? chipsTop : statusTop) - S(8));
        if (n > 0)
        {
            int cellW = w;                                   // 1.0: 贴边铺满整列，不再留外边距
            int gap = S(4);
            int idealCellH = (int)Math.Round(cellW * 9.0 / 16.0) + S(8);
            int avail = gridBottomMax - gridTop;
            int need = idealCellH * n + gap * (n - 1);
            int cellH = idealCellH;
            if (need > avail)
            {
                // 窗口太多放不下 → 整列缩略图整体等比缩小，全部塞进这一列
                cellH = Math.Max(S(12), (avail - gap * (n - 1)) / n);
                _deckScale = (float)cellH / idealCellH;
            }
            int y = gridTop;
            for (int i = 0; i < n; i++)
            {
                var cell = new Rectangle(0, y, cellW, cellH);
                _cellRects.Add(cell);
                _thumbRects.Add(new Rectangle(S(3), y + S(3), cellW - S(6), Math.Max(4, cellH - S(6))));
                y += cellH + gap;
            }
        }
        _hintRect = Rectangle.Empty;   // 1.0: 去掉长段提示文字，侧栏保持简洁
    }

    /// <summary>1.4/1.5: 快速排版 chips 一直显示（0/1 个窗口也显示），不可用的灰掉（Enabled=false）而不是隐藏。
    /// 第一组「1 主窗 + N 小窗」= 只有一个 chip「1-N」：1 号主窗 + 其余并排窗全部做小窗（N = 并排数 − 1），方向用该窗数记住的（默认主左），需要 ≥2 个并排窗口；
    /// 第二行「主窗位置」= 主左/主右/主上/主下 四个方向变体（Kind=2，Index=方向号，需要 ≥2 个并排窗口）；
    /// 第三组「其他布局」= 当前并排数剩下的非主窗风格（2 窗已没有其他布局 → 该组连同小标题一起不出现；并排 &lt; 2 时展示 3 窗的「三列」灰着），外加「↺ 重置比例」。
    /// 按宽度流式排，返回排完后的底部 y；yStart 传 0 可用来量高度。</summary>
    private int BuildChips(int yStart, int w, Func<int, int> S)
    {
        _chips.Clear();
        _styleLabelRect = Rectangle.Empty;
        _styleSub1Rect = Rectangle.Empty;
        _styleDirRect = Rectangle.Empty;
        _styleSub2Rect = Rectangle.Empty;
        int n = _tiled.Count;
        int chipH = S(28);
        int cx = _pad, cy = yStart, right = w - _pad;

        void AddChip(int kind, int index, string text, bool enabled, int need, bool compact = false)
        {
            int padX = compact ? S(10) : S(20);
            int minW = compact ? S(36) : S(44);
            int gapX = compact ? S(4) : S(6);
            int cw = TextRenderer.MeasureText(text, _fontLabel).Width + padX;
            cw = Math.Max(minW, Math.Min(cw, w - 2 * _pad));
            if (cx > _pad && cx + cw > right) { cx = _pad; cy += chipH + S(6); }
            _chips.Add(new ChipInfo { Rect = new Rectangle(cx, cy, cw, chipH), Kind = kind, Index = index, Text = text, Enabled = enabled, Need = need });
            cx += cw + gapX;
        }

        _styleLabelRect = new Rectangle(_pad, cy, w - 2 * _pad, S(22));
        cy = _styleLabelRect.Bottom + S(1);

        // 第一组：1-N（1.6：合并成一个 chip「1-N」= 1 号主窗 + 其余所有并排窗做小窗，方向由「主窗位置」决定；并排 ≥ 2 才可用）
        _styleSub1Rect = new Rectangle(_pad, cy, w - 2 * _pad, S(20));
        cy = _styleSub1Rect.Bottom + S(2);
        cx = _pad;
        AddChip(0, Styles.MasterIndex(Math.Max(2, n), MasterDirFor(n)), "1-N", n >= 2, 2, compact: true);
        cy += chipH + S(6);

        // 第二行：主窗位置（1-N 的 4 个方向变体，Kind=2）
        _styleDirRect = new Rectangle(_pad, cy, w - 2 * _pad, S(20));
        cy = _styleDirRect.Bottom + S(2);
        cx = _pad;
        for (int dir = 0; dir < Styles.MasterDirNames.Length; dir++)
            AddChip(2, dir, Styles.MasterDirNames[dir], n >= 2, 2, compact: true);
        cy += chipH + S(8);
        cx = _pad;

        // 第三组：其他布局（当前并排数的非主窗风格；并排 < 2 时展示 3 窗的「三列」灰着）
        int m = n >= 2 ? n : 3;
        var styles = Styles.For(m);
        var others = new List<(int Idx, string Name)>();
        for (int i = 0; i < styles.Count; i++)
            if (styles[i].MasterDir < 0) others.Add((i, styles[i].Name));
        if (others.Count > 0)
        {
            _styleSub2Rect = new Rectangle(_pad, cy, w - 2 * _pad, S(20));
            cy = _styleSub2Rect.Bottom + S(2);
            cx = _pad;
            foreach (var o in others) AddChip(0, o.Idx, o.Name, n >= m, m);
            cy += chipH + S(6);
            cx = _pad;
        }
        AddChip(1, 0, "↺ 重置比例", n >= 2, 2);
        cy += chipH + S(10);
        return Math.Max(0, cy - yStart);
    }

    // ------------------------------------------------------------------ 毛玻璃背景层 / 侧栏宽度

    private void SyncBackdrop()
    {
        bool want = _tiled.Count > 0 && _workspace.Width > 16 && _workspace.Height > 16;
        if (!want)
        {
            if (_backdrop != null && _backdrop.Visible) _backdrop.Hide();
            return;
        }
        if (_backdrop == null) _backdrop = new GlassBackdrop();
        if (_backdrop.Bounds != _workspace) _backdrop.Bounds = _workspace;
        if (!_backdrop.Visible) _backdrop.Show();
        PlaceBackdrop();
    }

    // 把毛玻璃背景层插进 z 序：“平铺窗口栈的正下方、其它所有普通窗口之上”。
    // 这样窗口之间的缝隙看到的是玻璃（不再是背后露出来的桌面图标 / 别的程序），
    // 有弹窗等在前景的窗口依然在平铺窗口栈之上；虚拟屏窗口被压在玻璃下面。
    private void PlaceBackdrop()
    {
        if (_backdrop == null || !_backdrop.IsHandleCreated || !_backdrop.Visible) return;
        var scaled = new HashSet<IntPtr>();
        foreach (var e in _expect) if (e.Scaled) scaled.Add(e.H);

        // 枚举顺序 = z 序（上 → 下）。找：最靠下的非缩放平铺窗；没有的话找最靠上的缩放窗上面那个窗口
        IntPtr lastNonScaled = IntPtr.Zero;
        IntPtr scaledTopPre = IntPtr.Zero;
        bool sawScaled = false;
        IntPtr prev = IntPtr.Zero;
        Native.EnumWindows((h, _) =>
        {
            if (!sawScaled && scaled.Contains(h)) { sawScaled = true; scaledTopPre = prev; }
            if (!scaled.Contains(h) && _tiled.Contains(h)) lastNonScaled = h;
            prev = h;
            return true;
        }, IntPtr.Zero);

        IntPtr insertAfter;
        if (lastNonScaled != IntPtr.Zero) insertAfter = lastNonScaled;
        else if (sawScaled) insertAfter = scaledTopPre;   // 可能是 0 → HWND_TOP（插到最顶）
        else return;
        Native.SetWindowPos(_backdrop.Handle, insertAfter, 0, 0, 0, 0,
            Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
    }

    private void PushScaledBelowBackdrop()
    {
        foreach (var e in _expect)
        {
            if (!e.Scaled) continue;
            if (!Native.IsWindow(e.H) || Native.IsIconic(e.H)) continue;
            Native.SetWindowPos(e.H, Native.HWND_BOTTOM, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        }
    }

    private void SetDeckGlass(bool on)
    {
        if (Th.IsLight)
        {
            // 1.0: 浅色主题下侧栏不用亚克力（拖动时也不用来回切）
            if (_glassOn) { Acrylic.Set(Handle, Acrylic.ACCENT_DISABLED, 0); _glassOn = false; Invalidate(); }
            return;
        }
        if (on == _glassOn) return;
        if (on) _glassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Th.AcrylicTint);
        else { Acrylic.Set(Handle, Acrylic.ACCENT_DISABLED, 0); _glassOn = false; }
        Invalidate();
    }

    private void ApplyDeckWidth(int w)
    {
        if (w == _appBarWidth) return;
        _appBarWidth = w;
        if (_reserveWorkArea)
        {
            PlaceAppBar();   // ABM_SETPOS + Bounds + _workspace 一并更新
        }
        else
        {
            int bw = _baseWork.Right - _baseWork.Left;
            int bh = _baseWork.Bottom - _baseWork.Top;
            Bounds = new Rectangle(_baseWork.Right - w, _baseWork.Top, w, bh);
            _workspace = new Rectangle(_baseWork.Left, _baseWork.Top, bw - w, bh);
        }
        LayoutRects();
        ApplyLayout(false, IntPtr.Zero, false);
        TickDesktop();   // 1.3: 工作区宽度变了 → 真实桌面网格分类重排（按新可用网格重算）
        Invalidate();
    }

    // ------------------------------------------------------------------ window discovery / deck

    private void TryRefresh()
    {
        try { RefreshWindows(); }
        catch (Exception ex) { LogLine("refresh ex: " + ex.GetType().Name + ": " + ex.Message); }
    }

    private void RefreshWindows()
    {
        if (!IsHandleCreated) return;

        var visible = new List<IntPtr>();
        Native.EnumWindows((h, _) =>
        {
            if (IsCandidate(h)) visible.Add(h);
            return true;
        }, IntPtr.Zero);
        var set = new HashSet<IntPtr>(visible);
        // 0.6: 只要程序没退出（窗口句柄还在）——已知窗口一律留在候选列表里：
        //      最小化、点 X 隐藏到托盘（不可见 / 被 cloaked）都不移除，只有窗口真被销毁（IsWindow=false）才移除
        foreach (var h in _deck)
            if (h != IntPtr.Zero && Native.IsWindow(h)) set.Add(h);
        if (Environment.GetEnvironmentVariable("TILEDECK_DEBUG") == "1") LogLine($"scan visible={visible.Count} total={set.Count}");

        bool changed = false;

        _titles.Clear();
        foreach (var h in set) _titles[h] = ReadTitle(h);

        // 0.9: 每个窗口归到一种类型（按进程名判定），供排序与分组条使用
        foreach (var h in set) _types[h] = ClassifyType(ProcNameOf(h));

        // 0.6/0.9: 固定排序 —— 类型倒序 → 程序名降序 → 窗口标题降序 → 句柄升序。
        //      槽位 = 排序位置：不管窗口按什么顺序打开 / 重开，显示位置都固定
        var ordered = new List<IntPtr>(set);
        ordered.Sort(CompareDeckOrder);
        if (!SameDeckOrder(ordered))
        {
            RebuildDeck(ordered);
            LayoutRects();   // 1.0: 候选列表变了 → 单列缩略图（含缩小比例）重排
            changed = true;
        }
        foreach (var dead in _procNames.Keys.Where(k => !set.Contains(k)).ToList()) _procNames.Remove(dead);
        foreach (var dead in _types.Keys.Where(k => !set.Contains(k)).ToList()) _types.Remove(dead);
        foreach (var dead in _origState.Keys.Where(k => !Native.IsWindow(k)).ToList()) { _origState.Remove(dead); _free.Remove(dead); }

        // 0.8: 被用户自己最小化 / 隐藏的平铺窗口 → 自动移出并排（不抢着还原，用户想最小化就最小化），其余重新排版
        var dropTiled = _tiled.Where(h => !set.Contains(h) || Native.IsIconic(h) || !Native.IsWindowVisible(h)).ToList();
        if (dropTiled.Count > 0)
        {
            foreach (var h in dropTiled) { _origState.Remove(h); _free.Remove(h); }
            _tiled.RemoveAll(h => dropTiled.Contains(h));
            changed = true;
            ApplyLayout(false, IntPtr.Zero, false);
        }

        // watchdog: a tiled window must stay exactly in its box (apps may resize themselves / maximize / DPI change)
        if (_expect.Count == _tiled.Count && _tiled.Count > 0 && !_draggingNow())
        {
            bool dev = false;
            for (int i = 0; i < _tiled.Count && !dev; i++)
            {
                IntPtr h = _tiled[i];
                var e = _expect[i];
                if (e.H != h || Native.IsIconic(h) || Native.IsZoomed(h)) { dev = true; break; }
                if (Native.GetWindowRect(h, out var r))
                {
                    if (Math.Abs(r.Left - e.Rect.X) > 2 || Math.Abs(r.Top - e.Rect.Y) > 2 ||
                        Math.Abs((r.Right - r.Left) - e.Rect.Width) > 2 || Math.Abs((r.Bottom - r.Top) - e.Rect.Height) > 2)
                        dev = true;
                }
            }
            if (dev) { ApplyLayout(false, IntPtr.Zero, false); changed = true; }
        }

        // 虚拟屏窗口始终待在 z 序最底部：溢出部分永远不会盖住邻居（即使 App 自己把自己抬了起来）
        foreach (var e in _expect)
        {
            if (!e.Scaled) continue;
            if (!Native.IsWindow(e.H) || Native.IsIconic(e.H)) continue;
            Native.SetWindowPos(e.H, Native.HWND_BOTTOM, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        }
        PlaceBackdrop();

        SyncThumbs();
        // 1.9: 接管任务栏：任何可见但不在当前显示集合里的窗口（含新开的程序、被外部重新显示的窗口）立即收进 deck
        if (_takeTaskbar && EnforceTakeoverStow()) changed = true;
        EnsureFramesZ();
        SyncGutters();
        RefreshPreview();
        Invalidate();
        if (changed) LogState();
    }

    private bool _draggingNow() => _dragGutter >= 0 || _deckDrag || _freeDragH != IntPtr.Zero;

    /// <summary>0.6: 铺满格子的平铺窗口曾经禁止拖动 / 边框改大小（只保留分隔条拖动调整）；Windows 一进移动/缩放循环就发 WM_CANCELMODE 取消。
    /// 1.1: 自由格小窗口不拦截。
    /// 1.2: 默认铺满格子的窗口也允许在格子内自由拖动 / 拉边改大小（拖动期间每 tick 夹回格子边界，最大不超过格子；松手记住尺寸偏移）。
    ///      只有「虚拟屏」窗口（最小尺寸大于格子、真实窗口保持虚拟分辨率在地板下）仍拦截。</summary>
    private void OnMoveSizeEvent(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
    {
        if (hwnd == IntPtr.Zero || !_tiled.Contains(hwnd)) return;
        var ex = _expect.FirstOrDefault(e => e.H == hwnd);
        bool free = ex != null && !ex.Scaled;
        if (eventType == Native.EVENT_SYSTEM_MOVESIZESTART)
        {
            if (free)
            {
                _freeDragH = hwnd;
                _dragClampTimer?.Stop();
                _dragClampTimer?.Start();
                LogLine($"freedrag start hwnd=0x{hwnd.ToInt64():X} cell={ex!.Cell.X},{ex.Cell.Y},{ex.Cell.Width},{ex.Cell.Height} title=[{TitleOf(hwnd)}]");
                return;
            }
            Native.PostMessageW(hwnd, 0x001F /* WM_CANCELMODE */, IntPtr.Zero, IntPtr.Zero);
            LogLine($"moveblock start hwnd=0x{hwnd.ToInt64():X} title=[{TitleOf(hwnd)}]");
        }
        else if (eventType == Native.EVENT_SYSTEM_MOVESIZEEND)
        {
            if (_freeDragH == hwnd)
            {
                _dragClampTimer?.Stop();
                _freeDragH = IntPtr.Zero;
                var e2 = _expect.FirstOrDefault(e => e.H == hwnd);
                if (e2 != null && !e2.Scaled && Native.IsWindow(hwnd))
                {
                    ClampFreeWindow(hwnd, e2, true);
                    PersistFreeRect(hwnd, e2);
                    LogLine($"freedrag end hwnd=0x{hwnd.ToInt64():X} rect={e2.Rect.X},{e2.Rect.Y},{e2.Rect.Width},{e2.Rect.Height} cell={e2.Cell.X},{e2.Cell.Y},{e2.Cell.Width},{e2.Cell.Height}");
                    LogState();
                }
                return;
            }
            LogLine($"moveblock end hwnd=0x{hwnd.ToInt64():X}");
        }
        else return;
        try
        {
            BeginInvoke(new Action(() =>
            {
                if (Native.IsWindow(hwnd) && _tiled.Contains(hwnd) && !_draggingNow())
                    ApplyLayout(false, IntPtr.Zero);
            }));
        }
        catch { }
    }

    /// <summary>0.8: 记下窗口加入并排前的原位置 / 最大化状态（最小化的窗口取 WINDOWPLACEMENT 的正常位置）。</summary>
    private void SaveOriginal(IntPtr h)
    {
        if (_origState.ContainsKey(h)) return;
        bool zoomed = Native.IsZoomed(h);
        Rectangle r = Rectangle.Empty;
        var wp = new Native.WINDOWPLACEMENT { length = Marshal.SizeOf<Native.WINDOWPLACEMENT>() };
        if (Native.GetWindowPlacement(h, ref wp) && wp.rcNormalPosition.Right > wp.rcNormalPosition.Left)
            r = Rectangle.FromLTRB(wp.rcNormalPosition.Left, wp.rcNormalPosition.Top, wp.rcNormalPosition.Right, wp.rcNormalPosition.Bottom);
        else if (Native.GetWindowRect(h, out var wr))
            r = Rectangle.FromLTRB(wr.Left, wr.Top, wr.Right, wr.Bottom);
        _origState[h] = (r, zoomed);
        LogLine($"saveorig hwnd=0x{h.ToInt64():X} rect={r.X},{r.Y},{r.Width}x{r.Height} zoomed={(zoomed ? 1 : 0)} title=[{TitleOf(h)}]");
    }

    /// <summary>0.8: 把窗口还原回加入并排前的原位置（原来是最大化的重新最大化）。</summary>
    private void RestoreOriginal(IntPtr h)
    {
        _free.Remove(h);
        if (_freeDragH == h) { _freeDragH = IntPtr.Zero; _dragClampTimer?.Stop(); }
        if (!_origState.TryGetValue(h, out var o)) return;
        _origState.Remove(h);
        if (!Native.IsWindow(h)) return;
        if (o.Zoomed)
        {
            // 1.3.1: 不响应 ShowWindow 的 App 用 SC_MAXIMIZE 兜底
            Native.EnsureRestored(h);
            Native.ShowWindow(h, 3 /* SW_MAXIMIZE */);
            if (!Native.IsZoomed(h))
            {
                Native.PostMessageW(h, Native.WM_SYSCOMMAND, (IntPtr)Native.SC_MAXIMIZE, IntPtr.Zero);
                for (int i = 0; i < 40 && !Native.IsZoomed(h); i++) Thread.Sleep(10);
            }
        }
        else
        {
            if (Native.IsZoomed(h) || Native.IsIconic(h)) Native.EnsureRestored(h);
            if (o.Rect.Width > 0 && o.Rect.Height > 0)
                Native.SetWindowPos(h, IntPtr.Zero, o.Rect.X, o.Rect.Y, o.Rect.Width, o.Rect.Height,
                    Native.SWP_NOZORDER | Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
        }
        LogLine($"restoreorig hwnd=0x{h.ToInt64():X}");
    }

    private bool IsCandidate(IntPtr h)
    {
        if (h == Handle) return false;
        if (_backdrop != null && h == _backdrop.Handle) return false;
        if (!Native.IsWindowVisible(h)) return false;
        // 0.5: 不再因最小化排除窗口 —— 被 deck 最小化的窗口仍然要留在九宫格里（缩略图由 DWM 照常渲染）
        bool iconic = Native.IsIconic(h);
        if (Native.GetWindow(h, Native.GW_OWNER) != IntPtr.Zero) return false;

        long ex = Native.GetWindowLongPtr(h, Native.GWL_EXSTYLE).ToInt64();
        if ((ex & Native.WS_EX_TOOLWINDOW) != 0) return false;

        if (Native.DwmGetWindowAttribute(h, Native.DWMWA_CLOAKED, out int cloaked, sizeof(int)) == 0 && cloaked != 0)
            return false;

        if (Native.GetWindowTextLength(h) == 0) return false;

        if (!string.IsNullOrEmpty(_filter))
        {
            var tb = new StringBuilder(256);
            Native.GetWindowText(h, tb, tb.Capacity);
            if (!tb.ToString().StartsWith(_filter, StringComparison.Ordinal)) return false;
        }

        if (!iconic)
        {
            if (!Native.GetWindowRect(h, out var r)) return false;
            if (r.Right - r.Left < 160 || r.Bottom - r.Top < 90) return false;
        }

        var sb = new StringBuilder(64);
        Native.GetClassName(h, sb, sb.Capacity);
        string cls = sb.ToString();
        if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" ||
            cls == "Shell_SecondaryTrayWnd" || cls == "Windows.UI.Core.CoreWindow" ||
            cls == "ApplicationManager_DesktopShellWindow")
            return false;

        return true;
    }

    // ---- 0.9: 窗口类型表（按进程名判定，越靠前 rank 越高，按 rank 倒序分组显示）

    internal const string TypeOther = "其他";
    private static readonly (string Name, int Rank, string[] Procs)[] TypeTable =
    {
        ("浏览器", 11, new[] { "chrome", "msedge", "firefox", "brave", "opera", "vivaldi", "chromium", "arc", "zen",
                               "360se", "360chrome", "360chromex", "qqbrowser", "sogouexplorer", "2345explorer", "ucbrowser", "iexplore" }),
        ("电商工作台", 10, new[] { "aliworkbench", "pddworkbench", "qianniu", "jinritemai", "doudian", "dianxiaomi", "miaoshou",
                                   "kwaishop", "xiaodian", "weimob", "fxg", "pddhelper", "pinduoduo" }),
        ("聊天通讯", 9, new[] { "wechat", "weixin", "wechatappex", "qq", "tim", "wxwork", "feishu", "lark", "dingtalk", "telegram",
                                "discord", "slack", "whatsapp", "zoom", "teams", "ms-teams", "skype", "line" }),
        ("办公文档", 8, new[] { "winword", "excel", "powerpnt", "wps", "et", "wpp", "wpspdf", "onenote", "outlook", "acrobat", "acrord32",
                                "foxitreader", "foxitphantompdf", "obsidian", "notion", "typora", "xmind", "processon", "notepad", "wordpad", "yuque" }),
        ("开发工具", 7, new[] { "code", "cursor", "windsurf", "trae", "devenv", "idea", "idea64", "pycharm", "pycharm64", "webstorm",
                                "webstorm64", "goland", "goland64", "rider", "rider64", "clion", "clion64", "studio64", "sublime_text",
                                "notepad++", "zed", "hbuilderx", "dbeaver", "navicat", "postman", "fiddler", "sourcetree",
                                "githubdesktop", "eclipse" }),
        ("终端", 6, new[] { "windowsterminal", "wt", "pwsh", "powershell", "cmd", "conhost", "mintty", "alacritty", "wezterm", "hyper",
                            "tabby", "warp", "putty", "xshell", "mobaxterm", "finalshell", "electerm", "kitty" }),
        ("文件管理", 5, new[] { "explorer", "everything", "totalcmd", "totalcmd64", "winscp", "filezilla", "7zfm", "winrar", "bandizip",
                                "teracopy", "bcompare", "doublecmd" }),
        ("设计图形", 4, new[] { "photoshop", "illustrator", "figma", "sketch", "coreldrw", "gimp", "inkscape", "krita", "blender",
                                "mspaint", "paintdotnet", "canva", "affinityphoto", "affinitydesigner" }),
        ("影音播放", 3, new[] { "potplayer", "potplayermini", "potplayermini64", "vlc", "mpv", "wmplayer", "cloudmusic", "qqmusic", "kugou",
                                "spotify", "bilibili", "douyin", "obs64", "obs32", "kmplayer", "mpc-hc", "mpc-be", "itunes" }),
        ("游戏", 2, new[] { "steam", "epicgameslauncher", "wegame", "battlenet", "uplay", "origin", "eadesktop", "minecraft", "javaw",
                            "leagueclient", "leagueclientux" }),
        ("系统工具", 1, new[] { "win32calc", "calc", "taskmgr", "snipaste", "pixpin", "ditto", "quicklook", "control", "systemsettings",
                                "settings", "regedit", "mstsc", "todesk", "sunloginclient", "rustdesk", "anydesk", "vmware", "vmplayer", "virtualboxvm" }),
    };

    internal static string ClassifyType(string procName)
    {
        string p = (procName ?? "").ToLowerInvariant();
        if (p.Length == 0) return TypeOther;
        foreach (var row in TypeTable)
            foreach (var x in row.Procs)
                if (p == x) return row.Name;
        return TypeOther;
    }

    internal static int TypeRankOf(string type)
    {
        foreach (var row in TypeTable)
            if (row.Name == type) return row.Rank;
        return 0;   // 其他
    }

    private string TypeOf(IntPtr h)
    {
        if (_types.TryGetValue(h, out var t)) return t;
        t = ClassifyType(ProcNameOf(h));
        _types[h] = t;
        return t;
    }

    private int TotalOfType(string ty)
    {
        int c = 0;
        foreach (var h in _deck)
            if (h != IntPtr.Zero && TypeOf(h) == ty) c++;
        return c;
    }

    // ---- 0.6/0.9/1.0: 固定排序（类型倒序 → 程序名降序 → 标题降序 → 句柄升序）
    //      类型倒序：浏览器 → 电商工作台 → 聊天通讯 → 办公文档 → 开发工具 → 终端 → 文件管理 → 设计图形 → 影音播放 → 游戏 → 系统工具 → 其他

    private int CompareDeckOrder(IntPtr a, IntPtr b)
    {
        int c = TypeRankOf(TypeOf(b)).CompareTo(TypeRankOf(TypeOf(a)));   // 0.9: 类型倒序（rank 高的在前）
        if (c != 0) return c;
        c = string.CompareOrdinal(ProcNameOf(b), ProcNameOf(a));          // 同类型：程序名降序
        if (c != 0) return c;
        c = string.CompareOrdinal(TitleOf(b), TitleOf(a));                // 同程序：窗口标题降序
        if (c != 0) return c;
        return a.ToInt64().CompareTo(b.ToInt64());                        // 再同：句柄升序，保证确定
    }

    private bool SameDeckOrder(List<IntPtr> ordered)
    {
        if (_deck.Count != ordered.Count) return false;
        for (int i = 0; i < ordered.Count; i++)
            if (_deck[i] != ordered[i]) return false;
        return true;
    }

    /// <summary>1.0: deck 不再分页 —— 把排序后的全部候选窗口放进单列列表（位置 = 排序位次，固定不变）。</summary>
    private void RebuildDeck(List<IntPtr> ordered)
    {
        ClearHover();
        _deck.Clear();
        _deck.AddRange(ordered);
    }

    private string ProcNameOf(IntPtr h)
    {
        if (_procNames.TryGetValue(h, out var n)) return n;
        n = "";
        try
        {
            Native.GetWindowThreadProcessId(h, out uint pid);
            if (pid != 0) n = System.Diagnostics.Process.GetProcessById((int)pid).ProcessName;
        }
        catch { }
        _procNames[h] = n;
        return n;
    }

    private string ReadTitle(IntPtr h)
    {
        var sb = new StringBuilder(256);
        Native.GetWindowText(h, sb, sb.Capacity);
        string t = sb.ToString();
        return t.Replace('\r', ' ').Replace('\n', ' ').Trim();
    }

    private string TitleOf(IntPtr h)
    {
        if (_titles.TryGetValue(h, out var t)) return t;
        t = ReadTitle(h);
        _titles[h] = t;
        return t;
    }

    // ------------------------------------------------------------------ DWM thumbnails (sidebar)

    private void SyncThumbs()
    {
        var cur = _deck;
        var wanted = new HashSet<IntPtr>();
        for (int i = 0; i < cur.Count; i++) if (cur[i] != IntPtr.Zero) wanted.Add(cur[i]);

        foreach (var src in _thumbs.Keys.Where(k => !wanted.Contains(k)).ToList())
        {
            Native.DwmUnregisterThumbnail(_thumbs[src].Thumb);
            _thumbs.Remove(src);
        }

        for (int i = 0; i < cur.Count && i < _thumbRects.Count; i++)
        {
            IntPtr src = cur[i];
            if (src == IntPtr.Zero) continue;

            if (!_thumbs.TryGetValue(src, out var entry))
            {
                int hr = Native.DwmRegisterThumbnail(Handle, src, out IntPtr th);
                if (hr != 0)
                {
                    LogLine($"register fail slot={i} hr=0x{hr:X8}");
                    continue;
                }
                entry = new ThumbEntry { Source = src, Thumb = th };
                _thumbs[src] = entry;
            }

            Rectangle dest = FitThumb(_thumbRects[i], src);
            var props = new Native.DWM_THUMBNAIL_PROPERTIES
            {
                dwFlags = Native.DWM_TNP_RECTDESTINATION | Native.DWM_TNP_VISIBLE |
                          Native.DWM_TNP_OPACITY | Native.DWM_TNP_SOURCECLIENTAREAONLY,
                rcDestination = new Native.RECT { Left = dest.Left, Top = dest.Top, Right = dest.Right, Bottom = dest.Bottom },
                opacity = 255,
                fVisible = true,
                fSourceClientAreaOnly = true,
            };
            Native.DwmUpdateThumbnailProperties(entry.Thumb, ref props);
        }
    }

    /// <summary>0.5: 最小化窗口的 GetWindowRect 是 (-32000,-32000,160,24) 这种壳子，宽高比要从 GetWindowPlacement 的正常位置取。</summary>
    private bool GetNormalRect(IntPtr h, out Native.RECT r)
    {
        if (Native.IsIconic(h))
        {
            var wp = new Native.WINDOWPLACEMENT { length = Marshal.SizeOf<Native.WINDOWPLACEMENT>() };
            if (Native.GetWindowPlacement(h, ref wp) &&
                wp.rcNormalPosition.Right - wp.rcNormalPosition.Left > 0 &&
                wp.rcNormalPosition.Bottom - wp.rcNormalPosition.Top > 0)
            {
                r = wp.rcNormalPosition;
                return true;
            }
        }
        return Native.GetWindowRect(h, out r);
    }

    private Rectangle FitThumb(Rectangle box, IntPtr src)
    {
        int sw = 16, sh = 9;
        if (GetNormalRect(src, out var r))
        {
            int w = r.Right - r.Left, h = r.Bottom - r.Top;
            if (w > 0 && h > 0) { sw = w; sh = h; }
        }
        double k = Math.Min((double)box.Width / sw, (double)box.Height / sh);
        int dw = Math.Max(1, (int)Math.Round(sw * k));
        int dh = Math.Max(1, (int)Math.Round(sh * k));
        return new Rectangle(box.X + (box.Width - dw) / 2, box.Y + (box.Height - dh) / 2, dw, dh);
    }

    // ------------------------------------------------------------------ virtual-screen frames

    private TileFrame? FrameOf(IntPtr h) => _frames.FirstOrDefault(f => f.Target == h);

    /// <summary>1.1: 帧只做「虚拟屏适配」——窗口最小尺寸大于格子时，把真实窗口（虚拟分辨率 vw×vh）等比缩小塞进格子显示。
    /// 显示放大（缩放档位 / 100% 原始像素 / 平移）已移除。</summary>
    /// <summary>1.7: 给定格子、虚拟分辨率与显示方式，算出 DWM 缩略图在帧里的目标矩形 Fit（相对格子左上角；可能超出格子 = 被格子裁掉）、
    /// 像素映射比例 ScaleX/ScaleY 与左上角角标 HUD 文本。
    ///   Fill 铺满（默认）：拉伸到整个格子（sx≠sy，不留黑边）；HUD「铺满」
    ///   Width 宽度适配：等比缩放到宽度 = 格子宽，垂直居中（高度多出来 → 上下对称裁掉；不够高 → 上下留边）；HUD「宽适配 NN%」
    ///   Height 高度适配：等比缩放到高度 = 格子高，水平居中（宽度多出来 → 左右对称裁掉；不够宽 → 左右留边）；HUD「高适配 NN%」
    ///   Contain 等比完整：整幅画面放进格子并居中（1.1~1.6 的行为，四边可能留黑边）；HUD「等比 NN%」</summary>
    internal static void ComputeFit(Rectangle cell, int vw, int vh, FrameFit mode, out Rectangle fit, out double sx, out double sy, out string hud)
    {
        int cw = Math.Max(1, cell.Width), ch = Math.Max(1, cell.Height);
        vw = Math.Max(1, vw); vh = Math.Max(1, vh);
        switch (mode)
        {
            case FrameFit.Width:
            {
                double sc = (double)cw / vw;
                int dh = Math.Max(1, (int)Math.Round(vh * sc));
                fit = new Rectangle(0, (ch - dh) / 2, cw, dh);
                sx = sy = sc;
                hud = $"宽适配 {Math.Round(sc * 100)}%";
                break;
            }
            case FrameFit.Height:
            {
                double sc = (double)ch / vh;
                int dw = Math.Max(1, (int)Math.Round(vw * sc));
                fit = new Rectangle((cw - dw) / 2, 0, dw, ch);
                sx = sy = sc;
                hud = $"高适配 {Math.Round(sc * 100)}%";
                break;
            }
            case FrameFit.Contain:
            {
                double sc = Math.Min((double)cw / vw, (double)ch / vh);
                int dw = Math.Max(1, (int)Math.Round(vw * sc));
                int dh = Math.Max(1, (int)Math.Round(vh * sc));
                fit = new Rectangle((cw - dw) / 2, (ch - dh) / 2, dw, dh);
                sx = sy = sc;
                hud = sc < 0.985 ? $"等比 {Math.Round(sc * 100)}%" : "";
                break;
            }
            default: // FrameFit.Fill
                fit = new Rectangle(0, 0, cw, ch);
                sx = (double)cw / vw;
                sy = (double)ch / vh;
                hud = "铺满";
                break;
        }
    }

    private void UpdateFrame(Rectangle cell, IntPtr h, int vw, int vh)
    {
        var f = FrameOf(h);
        if (f == null)
        {
            f = new TileFrame(this);
            _frames.Add(f);
        }
        bool retarget = f.Target != h;
        ComputeFit(cell, vw, vh, _frameFit, out var fit, out double sx, out double sy, out string hud);
        f.Hud = hud;

        if (retarget && f.Thumb != IntPtr.Zero)
        {
            Native.DwmUnregisterThumbnail(f.Thumb);
            f.Thumb = IntPtr.Zero;
        }
        f.Target = h;
        f.VirtW = vw;
        f.VirtH = vh;
        f.Fit = fit;
        f.ScaleX = sx;
        f.ScaleY = sy;
        if (f.Bounds != cell) f.Bounds = cell;
        if (!f.Visible) f.Show();
        if (f.Thumb == IntPtr.Zero)
        {
            if (Native.DwmRegisterThumbnail(f.Handle, h, out IntPtr th) == 0) f.Thumb = th;
        }
        if (f.Thumb != IntPtr.Zero)
        {
            // 1.7: 目的矩形裁到帧的客户区（宽度/高度适配时 Fit 可能超出格子）
            var dst = Rectangle.Intersect(fit, new Rectangle(0, 0, cell.Width, cell.Height));
            if (dst.Width < 1) dst.Width = 1;
            if (dst.Height < 1) dst.Height = 1;
            var props = new Native.DWM_THUMBNAIL_PROPERTIES
            {
                dwFlags = Native.DWM_TNP_RECTDESTINATION | Native.DWM_TNP_VISIBLE | Native.DWM_TNP_OPACITY,
                rcDestination = new Native.RECT { Left = dst.Left, Top = dst.Top, Right = dst.Right, Bottom = dst.Bottom },
                opacity = 255,
                fVisible = true,
                fSourceClientAreaOnly = false,
            };
            Native.DwmUpdateThumbnailProperties(f.Thumb, ref props);
        }
        f.Invalidate();
    }

    /// <summary>1.7: 托盘菜单切换虚拟屏显示方式 → 立刻重算所有虚拟屏帧的 Fit / HUD / 缩略图目的矩形。</summary>
    private void SetFrameFit(FrameFit mode)
    {
        _frameFit = mode;
        int cnt = 0;
        foreach (var e in _expect)
        {
            if (!e.Scaled) continue;
            UpdateFrame(e.Cell, e.H, e.VirtW, e.VirtH);
            cnt++;
        }
        if (cnt > 0)
        {
            PushScaledBelowBackdrop();
            PromoteFrames();
        }
        LogLine($"frame fit set mode={FrameFits.Key(mode)} name={FrameFits.Names[(int)mode]} frames={cnt}");
        LogState();
    }

    // raise every visible frame to the top of the normal z-band (frames never overlap each other's cells)
    private void PromoteFrames()
    {
        foreach (var f in _frames)
        {
            if (f.Target == IntPtr.Zero || !f.Visible || !f.IsHandleCreated) continue;
            // 本进程不是前台进程时，SetWindowPos(HWND_TOP) 会被系统忽略（返回 True 但不生效，
            // 实测帧原地不动）。改用 TOPMOST→NOTOPMOST：不受此前台限制，落点 = 普通层最顶，
            // TopMost 的侧栏仍压在帧之上。两步之间不泵消息，无闪烁。
            Native.SetWindowPos(f.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            Native.SetWindowPos(f.Handle, Native.HWND_NOTOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        }
    }

    private void EnsureFramesZ()
    {
        bool any = false;
        foreach (var f in _frames)
            if (f.Target != IntPtr.Zero && f.Visible && f.IsHandleCreated) { any = true; break; }
        if (!any) return;
        // 只有前台还是我们管理的窗口时才维护帧的 z 序；用户切到别的 App 时不去抢
        IntPtr fg = Native.GetForegroundWindow();
        if (fg != Handle && !_tiled.Contains(fg)) return;
        PromoteFrames();
    }

    private void ReleaseFrame(IntPtr h)
    {
        var f = FrameOf(h);
        if (f == null) return;
        if (f.Thumb != IntPtr.Zero) { Native.DwmUnregisterThumbnail(f.Thumb); f.Thumb = IntPtr.Zero; }
        f.Target = IntPtr.Zero;
        f.Fit = Rectangle.Empty;
        if (f.Visible) f.Hide();
    }

    private void ReleaseAllFrames()
    {
        foreach (var f in _frames)
        {
            if (f.Target != IntPtr.Zero) ReleaseFrame(f.Target);
        }
    }

    private void ClearTileDecor(IntPtr h)
    {
        ReleaseFrame(h);
        _expect.RemoveAll(e => e.H == h);
        _free.Remove(h);
        if (_freeDragH == h) { _freeDragH = IntPtr.Zero; _dragClampTimer?.Stop(); }
    }

    // ---- frame input forwarding (mapped coordinates)

    internal void FrameMouseDown(TileFrame f, MouseEventArgs e)
    {
        IntPtr h = f.Target;
        if (h == IntPtr.Zero || f.Fit.Width <= 0 || f.Fit.Height <= 0) return;
        if (!f.Fit.Contains(e.Location)) return;
        if (Native.GetForegroundWindow() != h) ActivateWindow(h);
        if (!Native.GetWindowRect(h, out var wr)) return;
        var cp = new Native.POINT { X = 0, Y = 0 };
        Native.ClientToScreen(h, ref cp);
        // 1.7: 铺满 = 非等比（ScaleX ≠ ScaleY）；其它模式 = 等比
        double sx = f.ScaleX > 0 ? f.ScaleX : (double)f.Fit.Width / Math.Max(1, f.VirtW);
        double sy = f.ScaleY > 0 ? f.ScaleY : (double)f.Fit.Height / Math.Max(1, f.VirtH);
        double wx = (e.Location.X - f.Fit.X) / sx;
        double wy = (e.Location.Y - f.Fit.Y) / sy;
        int cx = (int)Math.Round(wr.Left + wx - cp.X);
        int cy = (int)Math.Round(wr.Top + wy - cp.Y);
        if (Native.GetClientRect(h, out var cr))
        {
            cx = Math.Clamp(cx, 0, Math.Max(0, cr.Right - 1));
            cy = Math.Clamp(cy, 0, Math.Max(0, cr.Bottom - 1));
        }
        IntPtr lp = (IntPtr)(((cy & 0xFFFF) << 16) | (cx & 0xFFFF));
        uint down, up;
        IntPtr wp;
        if (e.Button == MouseButtons.Left) { down = 0x0201; up = 0x0202; wp = (IntPtr)1; }
        else if (e.Button == MouseButtons.Right) { down = 0x0204; up = 0x0205; wp = (IntPtr)2; }
        else return;
        bool dbl = e.Button == MouseButtons.Left && e.Clicks >= 2;
        Native.PostMessageW(h, dbl ? 0x0203u : down, wp, lp);
        Native.PostMessageW(h, up, IntPtr.Zero, lp);
        LogLine($"frameclick target=[{TitleOf(h)}] btn={e.Button} clicks={e.Clicks} local={e.Location.X},{e.Location.Y} client={cx},{cy}");
    }

    internal void FrameMouseWheel(TileFrame f, MouseEventArgs e)
    {
        IntPtr h = f.Target;
        if (h == IntPtr.Zero) return;
        // 1.1: 只转发滚轮给窗口（放大/平移已移除）
        var sp = f.PointToScreen(e.Location);
        long w = ((long)(short)e.Delta << 16);
        long l = ((long)(sp.Y & 0xFFFF) << 16) | (long)(sp.X & 0xFFFF);
        Native.PostMessageW(h, 0x020A, (IntPtr)w, (IntPtr)l);
    }

    // ------------------------------------------------------------------ layout tree / split geometry

    private void EnsureTree(int n)
    {
        if (_tree != null && _treeCount == n) return;
        var styles = Styles.For(n);
        int si = _styleByN.TryGetValue(n, out var v) ? Math.Clamp(v, 0, styles.Count - 1) : Styles.DefaultIndex(n);
        si = Math.Clamp(si, 0, styles.Count - 1);
        _styleByN[n] = si;
        if (styles[si].MasterDir >= 0 && !_masterDir.ContainsKey(n)) _masterDir[n] = styles[si].MasterDir;
        _tree = styles[si].Build();
        _treeCount = n;
    }

    private void ComputeRects(object node, Rectangle r, int gutter, Rectangle[] rects, List<GutterInfo> gutters)
    {
        if (node is Leaf leaf) { rects[leaf.Index] = r; return; }
        var sn = (SplitNode)node;
        int k = sn.Kids.Length;
        double tw = 0;
        for (int i = 0; i < k; i++) tw += sn.W[i];
        if (tw <= 0) { tw = 1; }
        bool row = sn.Dir == SplitDir.Row;
        int origin = row ? r.Left : r.Top;
        int span = row ? r.Width : r.Height;
        double avail = Math.Max(1, span - gutter * (k + 1));
        double acc = 0;
        for (int i = 0; i < k; i++)
        {
            double size = Math.Max(0, avail * sn.W[i] / tw);
            int start = origin + (i + 1) * gutter + (int)Math.Round(acc);
            int end = origin + (i + 1) * gutter + (int)Math.Round(acc + size);
            var cr = row
                ? new Rectangle(start, r.Top, Math.Max(1, end - start), r.Height)
                : new Rectangle(r.Left, start, r.Width, Math.Max(1, end - start));
            ComputeRects(sn.Kids[i], cr, gutter, rects, gutters);
            acc += size;
            if (i < k - 1)
            {
                int gapStart = origin + (i + 1) * gutter + (int)Math.Round(acc);
                int hpad = (int)Math.Round(3 * _s);
                int thick = gutter + 2 * hpad;
                var seg = row
                    ? new Rectangle(gapStart - hpad, r.Top, thick, r.Height)
                    : new Rectangle(r.Left, gapStart - hpad, r.Width, thick);
                gutters.Add(new GutterInfo { Node = sn, Boundary = i, Vertical = row, NodeRect = r, Seg = seg });
            }
        }
    }

    internal void BeginGutterDrag(int index)
    {
        _dragGutter = index;
        LogLine($"dragbegin gutter={index}");
    }

    internal void DragGutterTo(int index, Point screenPt)
    {
        if (index < 0 || index >= _gutters.Count) return;
        var g = _gutters[index];
        var sn = g.Node;
        int k = sn.Kids.Length;
        double tw = 0;
        for (int i = 0; i < k; i++) tw += sn.W[i];
        if (tw <= 0) return;
        bool row = g.Vertical;
        int origin = row ? g.NodeRect.Left : g.NodeRect.Top;
        int span = row ? g.NodeRect.Width : g.NodeRect.Height;
        double avail = span - _gapG * (k + 1);
        if (avail < 1) return;

        double accBefore = 0, si = 0, sp = 0;
        for (int i = 0; i < k; i++)
        {
            double size = Math.Max(0, avail * sn.W[i] / tw);
            if (i == g.Boundary)
            {
                si = size;
                sp = size + Math.Max(0, avail * sn.W[i + 1] / tw);
                break;
            }
            accBefore += size;
        }
        if (sp <= 0) return;

        double curCenter = origin + (g.Boundary + 1) * _gapG + accBefore + si + _gapG / 2.0;
        double pos = row ? screenPt.X : screenPt.Y;
        double delta = pos - curCenter;
        double min = 120 * _s;
        double newSi;
        if (sp <= 2 * min) newSi = sp / 2;
        else newSi = Math.Clamp(si + delta, min, sp - min);
        double unit = tw / avail;
        sn.W[g.Boundary] = newSi * unit;
        sn.W[g.Boundary + 1] = (sp - newSi) * unit;
        ApplyLayout(false, IntPtr.Zero, false);
    }

    internal void EndGutterDrag(int index)
    {
        _dragGutter = -1;
        SyncGutters();
        LogLine($"dragend gutter={index}");
        LogState();
    }

    private bool ShouldShowGutters()
    {
        if (_tiled.Count < 2 || _gutters.Count == 0) return false;
        IntPtr fg = Native.GetForegroundWindow();
        if (fg == IntPtr.Zero || fg == Handle || _tiled.Contains(fg)) return true;
        var fgFrame = FrameOf(fg);
        if (fgFrame != null) return true;
        // don't paint handles over a foreign full-screen app (video / game / slideshow)
        if (Native.GetWindowRect(fg, out var r))
        {
            var scr = Screen.PrimaryScreen.Bounds;
            if (r.Left <= scr.Left + 1 && r.Top <= scr.Top + 1 && r.Right >= scr.Right - 1 && r.Bottom >= scr.Bottom - 1)
                return false;
        }
        return true;
    }

    private void SyncGutters()
    {
        while (_gutterForms.Count < _gutters.Count)
            _gutterForms.Add(new GutterForm(this, _gutterForms.Count));

        bool show = ShouldShowGutters();
        for (int i = 0; i < _gutterForms.Count; i++)
        {
            var f = _gutterForms[i];
            if (i >= _gutters.Count || !show)
            {
                if (f.Visible) f.Hide();
                continue;
            }
            var gi = _gutters[i];
            if (i != _dragGutter)
            {
                if (f.Bounds != gi.Seg) f.Bounds = gi.Seg;
                f.Cursor = gi.Vertical ? Cursors.SizeWE : Cursors.SizeNS;
            }
            if (!f.Visible) f.Show();
        }
    }

    // ------------------------------------------------------------------ layout / activation

    private void SelectStyle(int index)
    {
        int n = _tiled.Count;
        if (n < 2) return;
        var styles = Styles.For(n);
        index = Math.Clamp(index, 0, styles.Count - 1);
        _styleByN[n] = index;
        int newDir = styles[index].MasterDir;
        bool dirChanged = newDir >= 0 && (!_masterDir.TryGetValue(n, out var oldDir) || oldDir != newDir);
        if (newDir >= 0) _masterDir[n] = newDir;   // 1.5: 记住该窗数上次用的主窗方向
        _tree = styles[index].Build();
        _treeCount = n;
        // 1.5: 1-x chip 的 Index 跟着记住的方向走（点 1-N 沿用上次方向）→ 方向变了要在 ApplyLayout（写 state）之前重建 chips
        if (dirChanged) LayoutRects();
        ApplyLayout(false, IntPtr.Zero);
        if (dirChanged) Invalidate();
    }

    /// <summary>1.5: 点「主左/主右/主上/主下」方向 chip → 切到当前并排数的 1-(n-1) 对应方向变体。</summary>
    private void SelectMasterDir(int dir)
    {
        int n = _tiled.Count;
        if (n < 2) return;
        int idx = Styles.MasterIndex(n, dir);
        if (idx < 0) return;
        SelectStyle(idx);
    }

    private void ResetProportions()
    {
        int n = _tiled.Count;
        if (n < 2) return;
        int si = _styleByN.TryGetValue(n, out var v) ? v : Styles.DefaultIndex(n);
        SelectStyle(si);
    }

    /// <summary>1.1: 自由格（小窗口）拖动/拉边中 → 把窗口夹回格子边界内：宽高最多 = 格子大小，位置不越界。夹完同步 _expect.Rect（看门狗不会误判）。</summary>
    private void ClampFreeWindow(IntPtr h, TileExpect e, bool final)
    {
        if (!Native.GetWindowRect(h, out var r)) return;
        var cell = e.Cell;
        int w = r.Right - r.Left, ht = r.Bottom - r.Top;
        int nw = Math.Min(w, cell.Width), nh = Math.Min(ht, cell.Height);
        int nx = Math.Clamp(r.Left, cell.Left, cell.Right - nw);
        int ny = Math.Clamp(r.Top, cell.Top, cell.Bottom - nh);
        if (nw != w || nh != ht || nx != r.Left || ny != r.Top)
        {
            Native.SetWindowPos(h, IntPtr.Zero, nx, ny, nw, nh, Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
            LogLine($"freedrag clamp hwnd=0x{h.ToInt64():X} from={r.Left},{r.Top},{w}x{ht} to={nx},{ny},{nw}x{nh} cell={cell.X},{cell.Y},{cell.Width}x{cell.Height}");
        }
        if (Native.GetWindowRect(h, out var rr))
            e.Rect = Rectangle.FromLTRB(rr.Left, rr.Top, rr.Right, rr.Bottom);
    }

    /// <summary>1.1: 自由格拖动结束 → 记住用户这次调出来的尺寸与在格子里的偏移（下次排版 / 切换布局 / 重排都保持）。</summary>
    private void PersistFreeRect(IntPtr h, TileExpect e)
    {
        if (!_free.TryGetValue(h, out var fs)) { fs = new FreeState { WantW = e.Rect.Width, WantH = e.Rect.Height }; _free[h] = fs; }
        fs.Touched = true;
        var cell = e.Cell;
        int w = Math.Clamp(e.Rect.Width, 1, cell.Width);
        int ht = Math.Clamp(e.Rect.Height, 1, cell.Height);
        int x = Math.Clamp(e.Rect.X, cell.Left, cell.Right - w);
        int y = Math.Clamp(e.Rect.Y, cell.Top, cell.Bottom - ht);
        fs.WantW = w; fs.WantH = ht;
        fs.OffX = x - cell.X; fs.OffY = y - cell.Y;
        e.Rect = new Rectangle(x, y, w, ht);
        e.Free = true;
    }

    private void ApplyLayout(bool activate, IntPtr focusHwnd, bool log = true)
    {
        _tiled.RemoveAll(h => !Native.IsWindow(h));
        foreach (var k in _free.Keys.Where(k => !_tiled.Contains(k)).ToList()) _free.Remove(k);
        int n = _tiled.Count;
        if (n == 0)
        {
            ReleaseAllFrames();
            _expect.Clear();
            _free.Clear();
            _tree = null;
            _treeCount = 0;
            _gutters = new List<GutterInfo>();
            if (log) _dragGutter = -1;
            if (_chipN != 0) { _chipN = 0; LayoutRects(); }
            SyncGutters();
            SyncBackdrop();
            Invalidate();
            if (log) LogState();
            return;
        }

        // 0.5: 格子之间 + 工作区边缘都不留缝（以前是 5px 的 gutter，现在通铺）
        int gutter = 0;
        _gapG = gutter;
        var ws = _workspace;
        var rects = new Rectangle[n];
        var gutters = new List<GutterInfo>();

        if (n == 1)
        {
            rects[0] = ws;
        }
        else
        {
            EnsureTree(n);
            ComputeRects(_tree, ws, gutter, rects, gutters);
        }
        _gutters = gutters;

        bool anyFail = false;
        string failTitle = null;
        _expect.Clear();
        var framed = new HashSet<IntPtr>();

        for (int i = 0; i < n; i++)
        {
            IntPtr h = _tiled[i];
            var cell = rects[i];
            Native.EnsureRestored(h);   // 1.3.1: ShowWindow 无效的 App（拼多多工作台）用 SC_RESTORE 兜底

            // 1.2: 默认「充满网格」—— 所有并排窗口默认都铺满自己的格子（不再自动给小窗口做自由格居中）。
            //      只有用户亲手拖过 / 拉过大小的窗口（_free 里有记录，PersistFreeRect 写入）才按自定义尺寸与偏移放进格子
            //      （夹在格子内，最大不超过格子）；拖一次之后一直保持（换布局按新格子夹取套用），移出并排 / 退出即清空。
            if (_free.TryGetValue(h, out var fs) && fs.Touched)
            {
                int fw = Math.Clamp(fs.WantW, 1, cell.Width);
                int fh = Math.Clamp(fs.WantH, 1, cell.Height);
                int ox = Math.Clamp(fs.OffX ?? (cell.Width - fw) / 2, 0, Math.Max(0, cell.Width - fw));
                int oy = Math.Clamp(fs.OffY ?? (cell.Height - fh) / 2, 0, Math.Max(0, cell.Height - fh));
                var place = new Rectangle(cell.X + ox, cell.Y + oy, fw, fh);
                bool okF = Native.SetWindowPos(h, Native.HWND_TOP, place.X, place.Y, fw, fh, Native.SWP_SHOWWINDOW | Native.SWP_NOACTIVATE);
                if (!okF) { anyFail = true; failTitle = TitleOf(h); continue; }
                Native.GetWindowRect(h, out var arF);
                int awF = arF.Right - arF.Left, ahF = arF.Bottom - arF.Top;
                if (awF <= cell.Width + 1 && ahF <= cell.Height + 1)
                {
                    // 窗口接受了这个大小（可能按自己的最小尺寸微调）→ 自由格
                    ReleaseFrame(h);
                    _expect.Add(new TileExpect { H = h, Rect = Rectangle.FromLTRB(arF.Left, arF.Top, arF.Right, arF.Bottom), Scaled = false, Free = true, Cell = cell });
                    continue;
                }
                // 应用最小尺寸比格子还大 → 落到下面的虚拟屏逻辑（格子当虚拟屏、等比缩小显示）
            }

            bool ok = Native.SetWindowPos(h, Native.HWND_TOP, cell.X, cell.Y, cell.Width, cell.Height,
                Native.SWP_SHOWWINDOW | Native.SWP_NOACTIVATE);
            if (!ok) { anyFail = true; failTitle = TitleOf(h); continue; }

            // read back: did the app refuse to go below its own minimum size?
            Native.GetWindowRect(h, out var ar);
            int aw = ar.Right - ar.Left, ah = ar.Bottom - ar.Top;
            bool overflow = aw > cell.Width + 1 || ah > cell.Height + 1;

            if (!overflow)
            {
                // 1.1: 显示放大已移除 —— 原生贴合格的窗口不再套帧
                ReleaseFrame(h);
                _expect.Add(new TileExpect { H = h, Rect = cell, Scaled = false, Cell = cell });
            }
            else
            {
                // The cell is smaller than the window's minimum size: turn the cell into a virtual screen.
                // The window keeps its "virtual resolution" vw×vh (at the cell's top-left corner, clamped into
                // the monitor so the DWM thumbnail is complete) and is pushed to the BOTTOM of the z-order, so
                // its overflowing part is hidden behind neighbours / sidebar / screen edge (no SetWindowRgn
                // clipping: that clipped the DWM thumbnail as well).
                var ms = _minSize.TryGetValue(h, out var old) ? old : Size.Empty;
                int mw = Math.Max(ms.Width, aw > cell.Width ? aw : 0);
                int mh = Math.Max(ms.Height, ah > cell.Height ? ah : 0);
                _minSize[h] = new Size(mw, mh);
                int vw = Math.Max(cell.Width, mw), vh = Math.Max(cell.Height, mh);

                // DWM 的跨进程缩略图只包含源窗口“落在屏幕内”的部分（实测：窗口超出屏幕底/右边时，
                // 缩略图对应条带是黑的）。所以把虚拟屏窗口夹回屏幕内：能放下就整窗都在屏内，
                // 溢出自然改到被邻居 / 侧栏 / 分隔条挡住的一侧，缩略图拿到的是完整窗口。
                var scr = Screen.FromRectangle(cell).Bounds;
                int vx = vw <= scr.Width ? Math.Clamp(cell.X, scr.Left, scr.Right - vw) : cell.X;
                int vy = vh <= scr.Height ? Math.Clamp(cell.Y, scr.Top, scr.Bottom - vh) : cell.Y;

                ok = Native.SetWindowPos(h, Native.HWND_BOTTOM, vx, vy, vw, vh,
                    Native.SWP_SHOWWINDOW | Native.SWP_NOACTIVATE);
                if (!ok) { anyFail = true; failTitle = TitleOf(h); continue; }
                UpdateFrame(cell, h, vw, vh);
                framed.Add(h);
                _expect.Add(new TileExpect { H = h, Rect = new Rectangle(vx, vy, vw, vh), Scaled = true, VirtW = vw, VirtH = vh, Cell = cell });
            }
        }

        // release frames of tiles that are no longer framed (0.6: 帧 = 虚拟屏格子 ∪ 放大档位下的原生格子)
        foreach (var f in _frames)
        {
            if (f.Target != IntPtr.Zero && !framed.Contains(f.Target)) ReleaseFrame(f.Target);
        }

        if (n != _chipN) { _chipN = n; LayoutRects(); }
        SyncGutters();
        SyncBackdrop();
        PushScaledBelowBackdrop();   // 虚拟屏窗口压到玻璃层下面（毛玻璃之上只应有平铺窗口和帧）
        PromoteFrames();             // 0.6: 帧永远在玻璃层之上（否则新建原生帧后 PlaceBackdrop 会把玻璃插到旧帧上面）

        if (anyFail) SetStatus($"无法移动「{failTitle}」：它可能以管理员身份运行");
        if (activate && focusHwnd != IntPtr.Zero) ActivateWindow(focusHwnd);
        if (_expect.Any(e => e.Scaled)) { _zFixTimer?.Stop(); _zFixTimer?.Start(); }
        if (log)
        {
            string geo = string.Join(" ", Enumerable.Range(0, n).Select(i => $"{rects[i].X},{rects[i].Y},{rects[i].Width}x{rects[i].Height}"));
            string sc = string.Join(",", _expect.Where(e => e.Scaled).Select(e => $"{TitleOf(e.H)}:{e.VirtW}x{e.VirtH}"));
            LogLine($"applylayout n={n} style={(n >= 2 ? _styleByN[n] : -1)} ws={ws.Left},{ws.Top},{ws.Right},{ws.Bottom} rects=[{geo}] scaled=[{sc}] tiled=[{string.Join(",", _tiled.Select(TitleOf))}]");
        }
        Invalidate();
        if (log) LogState();
    }

    private void ActivateWindow(IntPtr h)
    {
        Native.ShowWindow(h, Native.SW_SHOW);
        Native.SetForegroundWindow(h);
        bool scaled = false;
        foreach (var e in _expect) if (e.H == h && e.Scaled) { scaled = true; break; }
        if (scaled)
        {
            // 虚拟屏窗口：SetForegroundWindow 会把它抬到最顶，这里立刻压回底部——
            // 实测（fgtest）压回 HWND_BOTTOM 之后仍保持前台，可以正常接收键盘；
            // 溢出部分始终藏在邻居/侧栏后面，格子内由 TileFrame 显示缩放画面。
            Native.SetWindowPos(h, Native.HWND_BOTTOM, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        }
        else
        {
            Native.BringWindowToTop(h);
        }
        PromoteFrames();
    }

    private void SetStatus(string text)
    {
        _status = text;
        _statusUntil = DateTime.Now.AddSeconds(5);
    }

    // ------------------------------------------------------------------ input

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_hoverIdx >= 0 || (_preview != null && _preview.Visible)) ClearHover();

        // 侧栏左边缘：按住往左拖 = 加宽，往右拖 = 减宽（工作区随之伸缩）
        if (e.Button == MouseButtons.Left && e.X <= DeckEdge)
        {
            _deckDrag = true;
            _deckDragStartX = PointToScreen(e.Location).X;
            _deckDragStartW = _appBarWidth;
            Capture = true;
            SetDeckGlass(false);   // 拖动期间先关亚克力：Win10 亚克力跟着改尺寸重算会很卡
            LogLine($"deckdrag begin x={_deckDragStartX} w={_deckDragStartW}");
            return;
        }

        if (e.Button == MouseButtons.Left)
        {
            if (_closeRect.Contains(e.Location)) { Close(); return; }
            if (_themeBtn.Contains(e.Location)) { ToggleTheme(); return; }

            foreach (var c in _chips)
            {
                if (!c.Rect.Contains(e.Location)) continue;
                if (!c.Enabled)
                {
                    // 1.4: 灰掉的 quick-layout chip：不切换布局，只在状态栏提示还差几个窗口
                    int cur = _tiled.Count;
                    LogLine($"chip disabled kind={c.Kind} idx={c.Index} text=[{c.Text}] n={cur} need={c.Need}");
                    SetStatus($"「{c.Text}」需要并排 {c.Need} 个窗口（当前 {cur} 个）");
                    LogStateQuiet();
                    Invalidate();
                    return;
                }
                if (c.Kind == 1) ResetProportions();
                else if (c.Kind == 2) SelectMasterDir(c.Index);   // 1.5: 主窗方向 chip
                else SelectStyle(c.Index);
                return;
            }
        }

        int idx = HitCell(e.Location);
        if (idx < 0)
        {
            // 1.9: 侧栏空白处右键 = 打开设置菜单（与托盘右键同一个菜单）
            if (e.Button == MouseButtons.Right && _trayMenu != null)
            {
                LogLine($"sidebar menu at {e.X},{e.Y}");
                _trayMenu.Show(this, e.Location);
            }
            return;
        }
        IntPtr h = _deck[idx];
        if (h == IntPtr.Zero) return;
        LogLine($"mousedown btn={e.Button} loc={e.Location} idx={idx}");

        // 1.3.1: 以管理员身份运行的窗口（如拼多多工作台 PddWorkbench）：Windows 的 UIPI 会拒绝普通权限进程对它
        // SetWindowPos / ShowWindow（返回 ERROR_ACCESS_DENIED=5），硬把它并进网格只会「点了没反应、窗口停在最小化、
        // 缩略图只剩白壳」。这里不再假装并排：SC_RESTORE 走 PostMessage 可跨权限，能把它从最小化唤醒到原位置，
        // 同时底部状态栏说明原因（要真正并排需以管理员身份运行 TileDeck）。
        if (!Native.CanManageWindow(h))
        {
            int err = Native.LastError();
            LogLine($"unmanageable hwnd=0x{h.ToInt64():X} err={err} title=[{TitleOf(h)}] iconic={(Native.IsIconic(h) ? 1 : 0)}");
            Native.EnsureRestored(h);
            ActivateWindow(h);
            if (_takeTaskbar) MarkTakenFromDeck(h);
            SetStatus($"「{TitleOf(h)}」以管理员身份运行，无法并入网格（请以管理员身份运行 TileDeck）");
            LogStateQuiet();
            return;
        }

        if (e.Button == MouseButtons.Left)
        {
            // 0.8: 左键 = 切换成这个单窗（主窗）；之前并排里的其它窗口还原回各自原位置
            // 1.9: 接管任务栏时，顶替下去的旧窗口还原后立即收进 deck（桌面只保留当前显示集合）
            var olds = _tiled.Where(x => x != h).ToList();
            _tiled.Clear();
            foreach (var old in olds) { ClearTileDecor(old); RestoreOriginal(old); if (_takeTaskbar) StowWindow(old); }
            SaveOriginal(h);
            _tiled.Add(h);
            if (_takeTaskbar) MarkTakenFromDeck(h);
            ApplyLayout(true, h);
        }
        else if (e.Button == MouseButtons.Right)
        {
            bool wasIn = _tiled.Remove(h);
            if (!wasIn)
            {
                // 0.8: 第一个选中的窗口一直是主窗（1 号）；之后右键加入的都是 2/3/4… 号小窗，不会顶替主窗
                SaveOriginal(h);
                _tiled.Add(h);
                if (_takeTaskbar) MarkTakenFromDeck(h);
                try { ApplyLayout(true, h); } catch (Exception ex) { LogLine("applylayout EX: " + ex); throw; }
            }
            else
            {
                ClearTileDecor(h);
                RestoreOriginal(h);   // 0.8: 移出并排 → 回到加入前的原位置
                if (_takeTaskbar) StowWindow(h);   // 1.9: 接管时移出并排 = 收进 deck（不在桌面显示）
                ApplyLayout(false, IntPtr.Zero);
            }
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_deckDrag)
        {
            int sx = PointToScreen(e.Location).X;
            int nw = Math.Clamp(_deckDragStartW - (sx - _deckDragStartX), MinDeckWidth, MaxDeckWidth);
            if (nw != _appBarWidth) ApplyDeckWidth(nw);
            return;
        }
        // 0.7: 悬停九宫格格子 → 140ms 后弹出大预览
        {
            int hi = HitCell(e.Location);
            IntPtr hh = hi >= 0 && hi < _deck.Count ? _deck[hi] : IntPtr.Zero;
            if (hi >= 0 && hh != IntPtr.Zero)
            {
                if (hi != _hoverIdx || hh != _hoverH)
                {
                    _hoverIdx = hi;
                    _hoverH = hh;
                    if (_preview != null && _preview.Visible && _preview.Target != hh) HidePreview();
                    if (_hoverTimer != null) { _hoverTimer.Stop(); _hoverTimer.Start(); }
                }
            }
            else if (_hoverIdx >= 0 || (_preview != null && _preview.Visible))
            {
                ClearHover();
            }
        }
        Cursor = e.X <= DeckEdge ? Cursors.SizeWE : Cursors.Default;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_deckDrag && e.Button == MouseButtons.Left)
        {
            _deckDrag = false;
            Capture = false;
            SetDeckGlass(true);
            Cursor = e.X <= DeckEdge ? Cursors.SizeWE : Cursors.Default;
            LogLine($"deckdrag end w={_appBarWidth} ws={_workspace.Left},{_workspace.Top},{_workspace.Right},{_workspace.Bottom}");
            LogState();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!_deckDrag)
        {
            Cursor = Cursors.Default;
            if (_hoverIdx >= 0 || (_preview != null && _preview.Visible)) ClearHover();
        }
    }

    private int HitCell(Point p)
    {
        for (int i = 0; i < _cellRects.Count; i++)
            if (_cellRects[i].Contains(p)) return i;
        return -1;
    }

    /// <summary>1.0: 浅色 ↔ 深色主题切换（整个 TileDeck：侧栏、格子、chips、毛玻璃、背景层、预览、虚拟桌面都跟着变）。
    /// 1.2: 托盘菜单里也能直接选浅色 / 深色（SetTheme）。</summary>
    private void ToggleTheme() => SetTheme(!Th.IsLight);

    private void SetTheme(bool light)
    {
        if (Th.IsLight == light) return;
        Th.Apply(light);
        BackColor = BgColor;
        if (Th.IsLight) { Acrylic.Set(Handle, Acrylic.ACCENT_DISABLED, 0); _glassOn = false; }
        else _glassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Th.AcrylicTint);
        if (_backdrop != null) { _backdrop.ReapplyGlass(); _backdrop.Invalidate(); }
        foreach (var f in _frames) f.Invalidate();
        if (_preview != null) { _preview.BackColor = Th.Cell; _preview.Invalidate(); }
        foreach (var gf in _gutterForms) { gf.BackColor = Th.Accent; gf.Invalidate(); }
        LogLine($"theme={(_glassOn ? "glass" : "solid")} light={(Th.IsLight ? 1 : 0)}");
        if (_trayThemeLight != null) _trayThemeLight.Checked = Th.IsLight;
        if (_trayThemeDark != null) _trayThemeDark.Checked = !Th.IsLight;
        Invalidate();
        LogState();
    }

    // ------------------------------------------------------------------ painting

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (_glassOn) g.Clear(Color.Transparent);   // 透明像素 → 透出 DWM 亚克力（毛玻璃）
        else g.Clear(BgColor);

        if (_fontHeader == null) return;

        int S(int v) => (int)Math.Round(v * _s);

        // header
        TextRenderer.DrawText(g, "TileDeck", _fontHeader,
            new Rectangle(_pad, 0, _themeBtn.Left - _pad - 4, _headerRect.Height),
            TextColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        // 1.0: 主题切换按钮（浅色时显示月亮=切深色；深色时显示太阳=切浅色）+ 关闭按钮，都是矢量画的，不依赖字体字形
        DrawButtonBox(g, _themeBtn);
        DrawThemeGlyph(g, _themeBtn);
        DrawButtonBox(g, _closeRect);
        DrawCloseGlyph(g, _closeRect);

        using (var pen = new Pen(SepColor))
            g.DrawLine(pen, 0, _headerRect.Bottom - 1, ClientSize.Width, _headerRect.Bottom - 1);

        // 1.0: deck = 单列缩略图，只画画面不显示名字（窗口越多缩略图越小，贴边利用整列宽度）
        for (int i = 0; i < _deck.Count && i < _cellRects.Count; i++)
        {
            var cell = _cellRects[i];
            IntPtr h = _deck[i];
            if (cell.IsEmpty || h == IntPtr.Zero) continue;
            bool inTiled = _tiled.Contains(h);

            using (var path = RoundRect(cell, 6 * _s))
            {
                using (var fill = new SolidBrush(GC(CellColor, 150))) g.FillPath(fill, path);
                using var border = new Pen(inTiled ? Accent : CellBorder, inTiled ? Math.Max(1.5f, 2 * _s) : 1f);
                g.DrawPath(border, path);
            }
        }

        // 1.4/1.5: 快速排版 chips 一直显示（不可用的灰掉）：并排布局标题 + 分组小标题 + chips
        if (_chips.Count > 0)
        {
            int tiledN = _tiled.Count;
            int active = tiledN >= 2 && _styleByN.TryGetValue(tiledN, out var ai) ? ai : -1;
            int activeDir = active >= 0 ? Styles.MasterDirOf(tiledN, active) : -1;
            if (!_styleLabelRect.IsEmpty)
                TextRenderer.DrawText(g, $"并排布局 · {tiledN} 个窗口", _fontSmall, _styleLabelRect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (!_styleSub1Rect.IsEmpty)
                TextRenderer.DrawText(g, "1 主窗 + N 小窗", _fontSmall, _styleSub1Rect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (!_styleDirRect.IsEmpty)
                TextRenderer.DrawText(g, "主窗位置", _fontSmall, _styleDirRect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (!_styleSub2Rect.IsEmpty)
                TextRenderer.DrawText(g, "其他布局", _fontSmall, _styleSub2Rect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            foreach (var c in _chips)
            {
                bool on = c.Enabled && ((c.Kind == 0 && c.Index == active) || (c.Kind == 2 && c.Index == activeDir));
                Color fillC, borderC, textC;
                if (!c.Enabled)
                {
                    fillC = Th.ChipOffBg; borderC = Th.ChipOffBorder; textC = Th.ChipOffText;
                }
                else if (on)
                {
                    fillC = Th.ChipOnBg; borderC = Th.ChipOnBorder; textC = Th.ChipOnText;
                }
                else
                {
                    fillC = GC(Th.ChipBg, 150);
                    borderC = Th.IsLight ? Th.ChipBorder : Color.FromArgb(60, 63, 75);
                    textC = c.Kind != 1 ? TextColor : SubText;
                }
                using (var path = RoundRect(c.Rect, 6 * _s))
                {
                    using (var fill = new SolidBrush(fillC))
                        g.FillPath(fill, path);
                    using var pen = new Pen(borderC, on ? 1.6f : 1f);
                    g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, c.Text, _fontLabel, c.Rect, textC,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        // 1.0: 底部状态栏（去掉长提示，保持简洁）：左侧窗口数 + 并排数；右侧临时状态（如警告）
        int count = _deck.Count;
        using (var pen = new Pen(SepColor))
            g.DrawLine(pen, _pad, ClientSize.Height - S(34), ClientSize.Width - _pad, ClientSize.Height - S(34));
        TextRenderer.DrawText(g, $"窗口 {count}  ·  已并排 {_tiled.Count}", _fontSmall,
            new Rectangle(_pad, ClientSize.Height - S(32), ClientSize.Width - 2 * _pad, S(24)), SubText,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        if (DateTime.Now < _statusUntil && _status.Length > 0)
        {
            TextRenderer.DrawText(g, _status, _fontSmall,
                new Rectangle(_pad, ClientSize.Height - S(32), ClientSize.Width - 2 * _pad, S(24)), WarnColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    // 毛玻璃模式下颜色按半透明叠在亚克力上；纯色回退 / 浅色主题时保持不透明
    private Color GC(Color c, int glassAlpha) => _glassOn && !Th.IsLight ? Color.FromArgb(glassAlpha, c) : c;
    private Color SepColor => _glassOn && !Th.IsLight ? Color.FromArgb(40, 255, 255, 255) : Th.Sep;

    private void DrawButtonBox(Graphics g, Rectangle r)
    {
        using (var path = RoundRect(r, 5 * _s))
        using (var fill = new SolidBrush(GC(Th.BtnBg, 150)))
        using (var pen = new Pen(Th.BtnBorder))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }

    private void DrawCloseGlyph(Graphics g, Rectangle r)
    {
        float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, d = r.Width * 0.17f;
        using var pen = new Pen(TextColor, Math.Max(1.3f, 1.4f * _s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(pen, cx - d, cy - d, cx + d, cy + d);
        g.DrawLine(pen, cx + d, cy - d, cx - d, cy + d);
    }

    private void DrawThemeGlyph(Graphics g, Rectangle r)
    {
        float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, rad = r.Width * 0.19f;
        if (Th.IsLight)
        {
            // 浅色 → 画月亮（点一下切深色）
            using (var b = new SolidBrush(TextColor)) g.FillEllipse(b, cx - rad, cy - rad, rad * 2, rad * 2);
            using (var b = new SolidBrush(Th.BtnBg)) g.FillEllipse(b, cx - rad + rad * 0.8f, cy - rad - rad * 0.4f, rad * 1.95f, rad * 1.95f);
        }
        else
        {
            // 深色 → 画太阳（点一下切浅色）
            using (var b = new SolidBrush(TextColor)) g.FillEllipse(b, cx - rad * 0.65f, cy - rad * 0.65f, rad * 1.3f, rad * 1.3f);
            using var pen = new Pen(TextColor, Math.Max(1.2f, 1.3f * _s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            for (int i = 0; i < 8; i++)
            {
                double a = Math.PI * i / 4;
                float r1 = rad * 1.15f, r2 = rad * 1.65f;
                g.DrawLine(pen, cx + (float)Math.Cos(a) * r1, cy + (float)Math.Sin(a) * r1,
                    cx + (float)Math.Cos(a) * r2, cy + (float)Math.Sin(a) * r2);
            }
        }
    }

    private static GraphicsPath RoundRect(Rectangle r, float radius)
    {
        var path = new GraphicsPath();
        float d = radius * 2;
        if (d <= 1) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ------------------------------------------------------------------ diagnostics

    internal void LogLine(string s)
    {
        if (string.IsNullOrEmpty(_logPath)) return;
        try { File.AppendAllText(_logPath + ".lines", DateTime.Now.ToString("HH:mm:ss.fff") + " " + s + "\n"); }
        catch { }
    }

    private void LogState()
    {
        if (string.IsNullOrEmpty(_logPath)) return;
        try
        {
            var sb = new StringBuilder();
            int n = _tiled.Count;
            int styleIdx = -1;
            if (n >= 2 && _treeCount == n && _styleByN.TryGetValue(n, out var si)) styleIdx = si;
            sb.AppendLine($"hwnd=0x{Handle.ToInt64():X}");
            sb.AppendLine($"page=0 pages=1 tiled={n} thumbs={_thumbs.Count} workspace={_workspace.Left},{_workspace.Top},{_workspace.Right},{_workspace.Bottom}");
            sb.AppendLine($"sbw={_appBarWidth}");
            sb.AppendLine($"glass={(_glassOn ? 1 : 0)}");
            sb.AppendLine($"theme={(Th.IsLight ? "light" : "dark")}");
            sb.AppendLine($"tray={(_tray != null ? 1 : 0)}");
            sb.AppendLine($"scale={_deckScale.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}");
            sb.AppendLine($"themeBtn={Center(_themeBtn)}");
            if (_preview != null && _preview.Visible && _preview.Target != IntPtr.Zero)
            {
                var pr = _preview.Bounds;
                sb.AppendLine($"preview=1|{TitleOf(_preview.Target)}|{pr.X},{pr.Y},{pr.Width},{pr.Height}");
            }
            else sb.AppendLine("preview=0");
            if (_backdrop != null && _backdrop.IsHandleCreated)
            {
                var br = _backdrop.Bounds;
                sb.AppendLine($"backdrop=0x{_backdrop.Handle.ToInt64():X}|{br.X},{br.Y},{br.Width},{br.Height}|{(_backdrop.Visible ? 1 : 0)}|{(_backdrop.GlassOn ? 1 : 0)}");
            }
            else sb.AppendLine("backdrop=");
            sb.AppendLine($"layout=n={n} style={styleIdx}");
            sb.AppendLine("mdir=" + string.Join(",", _masterDir.OrderBy(k => k.Key).Select(k => k.Key + ":" + k.Value)));   // 1.5: 每个窗数记住的主窗方向
            sb.AppendLine("frameFit=" + FrameFits.Key(_frameFit));   // 1.7: 虚拟屏显示方式 fill|width|height|contain（默认 fill 铺满）
            sb.AppendLine($"taskbar={(_takeTaskbar ? 1 : 0)}");   // 1.9: 接管任务栏 1=接管（deck 独占控制所有程序显示），0=不接管（默认）
            sb.AppendLine($"stowed={_stowed.Count}");   // 1.9: 被接管模式收进 deck（SW_HIDE）的窗口数
            sb.AppendLine("nav=" + Center(Rectangle.Empty) + "|" + Center(Rectangle.Empty) + "|" + Center(_closeRect));
            sb.AppendLine("tiledList=" + string.Join(" || ", _tiled.Select(TitleOf)));
            for (int i = 0; i < _deck.Count; i++)
            {
                var h = _deck[i];
                int cx = i < _cellRects.Count ? _cellRects[i].X + _cellRects[i].Width / 2 : 0;
                int cy = i < _cellRects.Count ? _cellRects[i].Y + _cellRects[i].Height / 2 : 0;
                sb.AppendLine($"slot{i}={(h == IntPtr.Zero ? "" : TitleOf(h))}|{cx}|{cy}|{(_thumbs.ContainsKey(h) ? 1 : 0)}");
            }
            foreach (var c in _chips)
                sb.AppendLine($"chip={c.Kind}:{c.Index}:{c.Rect.X + c.Rect.Width / 2},{c.Rect.Y + c.Rect.Height / 2}:{c.Text}");
            // 1.4: 灰掉的（不可用）chips：chipoff=Kind:Index:Text（与 chip= 一一对应，chip= 行保持旧格式不变）
            foreach (var c in _chips)
                if (!c.Enabled) sb.AppendLine($"chipoff={c.Kind}:{c.Index}:{c.Text}");
            // 1.3: 真实桌面网格分类排序状态（1.3 起按系统图标网格排、两阶段搬运）
            //   desksort=1|总数|可用网格列x行|格宽x格高|网格起点X,起点Y|autoWasOn|gridSnap|fits   或   desksort=0|disabled  或  desksort=-1|错误
            //   deskgroupK=类型|数量|块列x块行|块起列,块起行
            //   deskitemK=类型|名称|视图x,视图y|同名出现序   （视图坐标 = 真实桌面 ListView 坐标；按排版顺序列出）
            var da = _deskArranger;
            if (da == null) sb.AppendLine("desksort=0|off");
            else if (da.Disabled) sb.AppendLine("desksort=0|disabled");
            else if (da.Ok)
            {
                sb.AppendLine($"desksort=1|{da.TotalItems}|{da.Cols}x{da.Rows}|{da.CellW}x{da.CellH}|{da.StartX},{da.StartY}|{(da.AutoWasOn ? 1 : 0)}|{(da.GridSnap ? 1 : 0)}|{(da.Fits ? 1 : 0)}");
                for (int k = 0; k < da.Groups.Count; k++)
                {
                    var g = da.Groups[k];
                    sb.AppendLine($"deskgroup{k}={g.Type}|{g.Count}|{g.BlockCols}x{g.BlockRows}|{g.Col},{g.Row}");
                }
                for (int k = 0; k < da.Targets.Count; k++)
                {
                    var it = da.Targets[k];
                    sb.AppendLine($"deskitem{k}={it.Type}|{it.Name}|{it.X},{it.Y}|{it.Occ}");
                }
            }
            else sb.AppendLine($"desksort=-1|{da.Err}");
            for (int i = 0; i < _gutters.Count; i++)
            {
                var gf = i < _gutterForms.Count ? _gutterForms[i] : null;
                IntPtr gh = gf != null && gf.IsHandleCreated ? gf.Handle : IntPtr.Zero;
                var r = _gutters[i].Seg;
                sb.AppendLine($"gutter{i}=0x{gh.ToInt64():X}|{r.Left},{r.Top},{r.Width},{r.Height}|{(_gutters[i].Vertical ? "V" : "H")}");
            }
            // scaled (virtual-screen) tiles
            int sx = 0;
            foreach (var f in _frames)
            {
                if (f.Target == IntPtr.Zero || !f.Visible) continue;
                var fr = f.Bounds;
                IntPtr fh = f.IsHandleCreated ? f.Handle : IntPtr.Zero;
                sb.AppendLine($"scaled{sx}={TitleOf(f.Target)}|{f.VirtW},{f.VirtH}|{f.Fit.X},{f.Fit.Y},{f.Fit.Width},{f.Fit.Height}|0x{fh.ToInt64():X}|{fr.X},{fr.Y},{fr.Width},{fr.Height}");
                sx++;
            }
            // expected outer rects of every tiled window (native = cell; scaled = virtual size; free = 1 用户亲手拖/拉过的格内自定义尺寸)
            for (int i = 0; i < _expect.Count; i++)
            {
                var e = _expect[i];
                sb.AppendLine($"expect{i}={TitleOf(e.H)}|{e.Rect.X},{e.Rect.Y},{e.Rect.Width},{e.Rect.Height}|{(e.Scaled ? 1 : 0)}|{(e.Free ? 1 : 0)}|{e.Cell.X},{e.Cell.Y},{e.Cell.Width},{e.Cell.Height}");
            }
            File.WriteAllText(_logPath, sb.ToString());
        }
        catch { }
    }

    private static string Center(Rectangle r) => $"{r.X + r.Width / 2},{r.Y + r.Height / 2}";
}

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        using var mutex = new Mutex(true, "TileDeck.SingleInstance", out bool created);
        if (!created)
        {
            MessageBox.Show("TileDeck 已经在运行。", "TileDeck");
            return;
        }

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        bool reserve = !args.Any(a => string.Equals(a, "--no-reserve", StringComparison.OrdinalIgnoreCase));

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, ex) =>
        {
            try
            {
                var lp2 = Environment.GetEnvironmentVariable("TILEDECK_LOG");
                if (!string.IsNullOrEmpty(lp2)) File.AppendAllText(lp2 + ".lines", DateTime.Now.ToString("HH:mm:ss.fff") + " UNHANDLED: " + ex.Exception + "\n");
            }
            catch { }
        };
        Application.Run(new SidebarForm(reserve));
    }
}
