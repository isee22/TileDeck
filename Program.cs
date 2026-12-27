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
    public const int SW_RESTORE = 9;
    public const int SW_SHOW = 5;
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

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool BringWindowToTop(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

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
    public static Color BarBg, BarText, ChipBg, ChipBorder, ChipOnBg, ChipOnText, ChipOnBorder, BtnBg, BtnBorder;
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

    public static List<(string Name, Func<SplitNode> Build)> For(int n)
    {
        var list = new List<(string, Func<SplitNode>)>();
        if (n == 2)
        {
            // 0.8: 左右 / 上下分割也按主次 —— 1 号（先选的主窗）占 70%，2 号（后加的）占 30%
            list.Add(("左右", () => Row(new[] { 0.7, 0.3 }, L(0), L(1))));
            list.Add(("上下", () => Col(new[] { 0.7, 0.3 }, L(0), L(1))));
        }
        else if (n == 3)
        {
            // 0.7: 3 窗不再平分 —— 主窗(1)占 70%，另外两格各占剩余 30% 的一半（各 15% 面积）
            list.Add(("左1右2", () => Row(new[] { 0.7, 0.3 }, L(0), Col(Eq(2), L(1), L(2)))));
            list.Add(("上1下2", () => Col(new[] { 0.7, 0.3 }, L(0), Row(Eq(2), L(1), L(2)))));
            list.Add(("左2右1", () => Row(new[] { 0.3, 0.7 }, Col(Eq(2), L(0), L(1)), L(2))));
            list.Add(("三列", () => Row(new[] { 0.7, 0.15, 0.15 }, L(0), L(1), L(2))));
            list.Add(("三行", () => Col(new[] { 0.7, 0.15, 0.15 }, L(0), L(1), L(2))));
        }
        else if (n == 4)
        {
            list.Add(("2×2", () => Col(Eq(2), Row(Eq(2), L(0), L(1)), Row(Eq(2), L(2), L(3)))));
            list.Add(("左1右3", () => Row(Eq(2), L(0), Col(Eq(3), L(1), L(2), L(3)))));
            list.Add(("左3右1", () => Row(Eq(2), Col(Eq(3), L(0), L(1), L(2)), L(3))));
            list.Add(("上1下3", () => Col(Eq(2), L(0), Row(Eq(3), L(1), L(2), L(3)))));
            list.Add(("上3下1", () => Col(Eq(2), Row(Eq(3), L(0), L(1), L(2)), L(3))));
            list.Add(("四列", () => Row(Eq(4), L(0), L(1), L(2), L(3))));
            list.Add(("四行", () => Col(Eq(4), L(0), L(1), L(2), L(3))));
        }
        else
        {
            // 1.1: 网格按屏幕比例自适应行列（15 窗 → 5×3 近方形格，不再固定 3 列把 15 窗压成 5 行细条）
            var gd = GridDim(n);
            list.Add(($"网格 {gd.Cols}×{gd.Rows}", () => Grid(n)));
            list.Add(("单行", () => Row(Eq(n), Leaves(n))));
            list.Add(("单列", () => Col(Eq(n), Leaves(n))));
        }
        return list;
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
    public Rectangle Fit = Rectangle.Empty;  // where the scaled image is drawn (client coords)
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

internal sealed class DeskItem
{
    public string Name = "", Path = "", Type = "其他";
    public int Rank;
    public Bitmap? Icon;
    public Rectangle Rect;
}

/// <summary>1.0: 读取真实桌面（用户桌面 + 公共桌面）的图标列表，按类型归类；只读，不改动真实桌面。</summary>
internal static class DesktopLoader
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

    public static List<DeskItem> Load()
    {
        var items = new List<DeskItem>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // 仅测试/截图用：TILEDECK_DESKTOP_DIR 指定后只读取该目录（不读真实桌面，避免暴露隐私图标）
        string? overrideDir = Environment.GetEnvironmentVariable("TILEDECK_DESKTOP_DIR");
        string[] dirs = !string.IsNullOrEmpty(overrideDir)
            ? new[] { overrideDir }
            : new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                      Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory) };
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
                    if (!seen.Add(p)) continue;
                    bool isDir = (fi.Attributes & FileAttributes.Directory) != 0;
                    string ext = fi.Extension.ToLowerInvariant();
                    string name = fi.Name;
                    if (!isDir && (ext == ".lnk" || ext == ".url")) name = Path.GetFileNameWithoutExtension(fi.Name);
                    string type = Classify(path: p, ext: ext, isDir: isDir);
                    items.Add(new DeskItem
                    {
                        Name = name,
                        Path = p,
                        Type = type,
                        Rank = type == TypeFolder ? 5 : SidebarForm.TypeRankOf(type),
                        Icon = LoadIcon(p),
                    });
                }
                catch { }
            }
        }
        return items;
    }

    public static string Classify(string path, string ext, bool isDir)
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

    private static string? TypeByExt(string ext)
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

    /// <summary>系统图像列表里的 48px 大图标（带 alpha）；取不到就退回 32px 图标。</summary>
    public static Bitmap? LoadIcon(string path)
    {
        try
        {
            var shfi = new Native.SHFILEINFO();
            IntPtr res = Native.SHGetFileInfo(path, 0, ref shfi, (uint)Marshal.SizeOf<Native.SHFILEINFO>(), Native.SHGFI_SYSICONINDEX);
            if (res != IntPtr.Zero && shfi.iIcon != 0)
            {
                Guid iid = typeof(IImageList).GUID;
                if (Native.SHGetImageList(Native.SHIL_EXTRALARGE, ref iid, out var il) == 0 && il != null)
                {
                    IntPtr hicon = IntPtr.Zero;
                    if (il.GetIcon(shfi.iIcon, Native.ILD_TRANSPARENT, ref hicon) == 0 && hicon != IntPtr.Zero)
                    {
                        using var tmp = Icon.FromHandle(hicon);
                        var bmp = (Bitmap)tmp.ToBitmap().Clone();
                        Native.DestroyIcon(hicon);
                        return bmp;
                    }
                }
            }
            shfi = new Native.SHFILEINFO();
            if (Native.SHGetFileInfo(path, 0, ref shfi, (uint)Marshal.SizeOf<Native.SHFILEINFO>(), Native.SHGFI_ICON | Native.SHGFI_LARGEICON) != IntPtr.Zero && shfi.hIcon != IntPtr.Zero)
            {
                using var tmp = Icon.FromHandle(shfi.hIcon);
                var bmp = (Bitmap)tmp.ToBitmap().Clone();
                Native.DestroyIcon(shfi.hIcon);
                return bmp;
            }
        }
        catch { }
        return null;
    }
}

/// <summary>
/// 1.0: 虚拟桌面视图 —— 没有选任何程序时铺满左侧工作区，压在 z 序最底部（壁纸之上、所有普通窗口之下）。
/// 把真实桌面的快捷方式 / 文件夹 / 文件按「类型」分组倒序排成图标网格；只读取真实桌面目录，不改动真实桌面布局或设置，
/// 双击图标用系统默认方式打开对应程序 / 文件；TileDeck 退出即关闭，一切恢复原样。
/// </summary>
internal sealed class DesktopView : Form
{
    private readonly SidebarForm _deck;
    private readonly List<DeskItem> _items = new();
    private readonly List<(Rectangle Bar, string Type, int Count)> _groupRects = new();
    private readonly List<(Rectangle Cell, Rectangle Icon, DeskItem Item)> _cells = new();
    private int _hover = -1, _selected = -1;
    private int _lastClickIdx = -1;
    private long _lastClickAt;
    private float _s = 1f;
    private Font? _fontTitle, _fontGroup, _fontName, _fontCaption;
    private readonly System.Windows.Forms.Timer _reloadTimer;

    public DesktopView(SidebarForm deck)
    {
        _deck = deck;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        Text = "";
        BackColor = Th.Bg;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        ReloadItems();
        _reloadTimer = new System.Windows.Forms.Timer { Interval = 10000 };
        _reloadTimer.Tick += (_, _) => { if (Visible) ReloadItems(); };
        _reloadTimer.Start();
    }

    public int ItemCount => _items.Count;

    public List<(string Type, int Count)> Groups()
        => _groupRects.Select(g => (g.Type, g.Count)).ToList();

    public List<(string Type, string Name, Rectangle Rect)> ItemRects()
        => _cells.Select(c => (c.Item.Type, c.Item.Name, c.Cell)).ToList();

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

    public void ReloadItems()
    {
        var fresh = DesktopLoader.Load();
        _items.Clear();
        _items.AddRange(fresh);
        _hover = -1;
        _selected = -1;
        LayoutItems();
        Invalidate();
    }

    public void ApplyTheme()
    {
        BackColor = Th.Bg;
        Invalidate();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _reloadTimer.Stop();
        _reloadTimer.Dispose();
        foreach (var it in _items) { try { it.Icon?.Dispose(); } catch { } }
        base.OnFormClosed(e);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        LayoutItems();
    }

    private int S(int v) => (int)Math.Round(v * _s);

    private void LayoutItems()
    {
        _s = DeviceDpi / 96f;
        _groupRects.Clear();
        _cells.Clear();
        int w = ClientSize.Width, h = ClientSize.Height;
        if (w < 160 || h < 120) return;

        int headerH = S(46);
        int padX = S(28), padTop = S(18), padBottom = S(18);
        int contentX = padX, contentW = w - 2 * padX;
        int top = headerH + padTop, bottom = h - padBottom;

        // 排序：类型 rank 倒序 → 类型名 → 图标名（升序）
        var ordered = _items
            .OrderByDescending(i => i.Rank)
            .ThenBy(i => i.Type, StringComparer.Ordinal)
            .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(i => i.Name, StringComparer.Ordinal)
            .ToList();

        // 以基准尺寸试排；总高度超出可用高度就整体等比缩小（图标 / 格子 / 分组条一起缩）
        float k = 1f;
        int totalH = 0;
        for (int pass = 0; pass < 8; pass++)
        {
            _groupRects.Clear();
            _cells.Clear();
            int cellW = Math.Max(S(56), (int)Math.Round(S(112) * k));
            int iconSz = Math.Max(S(24), (int)Math.Round(S(56) * k));
            int lineH = Math.Max(S(12), (int)Math.Round(S(19) * k));
            int cellH = iconSz + S(8) + lineH * 2 + S(6);
            int barH = Math.Max(S(20), (int)Math.Round(S(34) * k));
            int cols = Math.Max(1, contentW / cellW);
            int x0 = contentX + Math.Max(0, (contentW - cols * cellW) / 2);
            int y = top;
            int i = 0;
            while (i < ordered.Count)
            {
                string ty = ordered[i].Type;
                int j = i;
                while (j < ordered.Count && ordered[j].Type == ty) j++;
                var bar = new Rectangle(contentX, y, contentW, barH);
                _groupRects.Add((bar, ty, j - i));
                y += barH + S(8);
                for (int q = i; q < j; q++)
                {
                    int m = q - i;
                    int r = m / cols, c = m % cols;
                    var cell = new Rectangle(x0 + c * cellW, y + r * cellH, cellW, cellH);
                    var icon = new Rectangle(cell.X + (cellW - iconSz) / 2, cell.Y + S(2), iconSz, iconSz);
                    _cells.Add((cell, icon, ordered[q]));
                    ordered[q].Rect = cell;
                }
                int rows = (j - i + cols - 1) / cols;
                y += rows * cellH + S(14);
                i = j;
            }
            totalH = y - S(14) - top;
            if (totalH <= bottom - top || k <= 0.42f) break;
            float ratio = (float)(bottom - top) / Math.Max(1, totalH);
            k = Math.Max(0.42f, k * ratio * 0.97f);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int w = ClientSize.Width, h = ClientSize.Height;
        if (w <= 0 || h <= 0) return;
        using (var lg = new LinearGradientBrush(new Rectangle(0, 0, w, h),
            Th.IsLight ? Color.FromArgb(251, 252, 254) : Color.FromArgb(24, 26, 31),
            Th.IsLight ? Color.FromArgb(236, 240, 246) : Color.FromArgb(16, 17, 21), 90f))
            g.FillRectangle(lg, 0, 0, w, h);

        _fontTitle ??= new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Point);
        _fontGroup ??= new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _fontName ??= new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        _fontCaption ??= new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);

        // 顶栏
        TextRenderer.DrawText(g, "桌面", _fontTitle, new Rectangle(S(28), S(10), S(120), S(34)), Th.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, $"按类型分组 · 共 {_items.Count} 项 · 双击打开", _fontCaption,
            new Rectangle(S(28) + S(66), S(10), Math.Max(10, w - S(28) * 2 - S(66)), S(34)), Th.Sub,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        using (var pen = new Pen(Th.Sep))
            g.DrawLine(pen, 0, S(46), w, S(46));

        if (_items.Count == 0)
        {
            TextRenderer.DrawText(g, "桌面上没有可显示的图标", _fontGroup, new Rectangle(0, 0, w, h), Th.Sub,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }

        // 分组条
        foreach (var grp in _groupRects)
        {
            using (var path = RoundRect(grp.Bar, S(6)))
            using (var fill = new SolidBrush(Th.BarBg))
                g.FillPath(fill, path);
            using (var acc = new SolidBrush(Th.Accent))
                g.FillRectangle(acc, grp.Bar.X + S(2), grp.Bar.Y + S(8), S(4), Math.Max(2, grp.Bar.Height - S(16)));
            var tr = new Rectangle(grp.Bar.X + S(14), grp.Bar.Y, grp.Bar.Width - S(76), grp.Bar.Height);
            TextRenderer.DrawText(g, grp.Type, _fontGroup, tr, Th.BarText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            var cr = new Rectangle(grp.Bar.Right - S(66), grp.Bar.Y, S(54), grp.Bar.Height);
            TextRenderer.DrawText(g, grp.Count.ToString(), _fontName, cr, Th.Sub,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        // 图标格
        for (int i = 0; i < _cells.Count; i++)
        {
            var c = _cells[i];
            if (i == _hover || i == _selected)
            {
                using var path = RoundRect(c.Cell, S(8));
                using var fill = new SolidBrush(i == _selected
                    ? (Th.IsLight ? Color.FromArgb(36, 37, 99, 235) : Color.FromArgb(60, 77, 163, 255))
                    : (Th.IsLight ? Color.FromArgb(20, 37, 99, 235) : Color.FromArgb(34, 77, 163, 255)));
                using var pen = new Pen(i == _selected ? Th.Accent : Color.FromArgb(110, Th.Accent), i == _selected ? 1.6f : 1f);
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            if (c.Item.Icon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(c.Item.Icon, c.Icon);
            }
            var nr = new Rectangle(c.Cell.X + S(4), c.Icon.Bottom + S(4), c.Cell.Width - S(8), Math.Max(8, c.Cell.Bottom - c.Icon.Bottom - S(6)));
            TextRenderer.DrawText(g, c.Item.Name, _fontName, nr, Th.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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

    private int HitItem(Point p)
    {
        for (int i = 0; i < _cells.Count; i++)
            if (_cells[i].Cell.Contains(p)) return i;
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int hi = HitItem(e.Location);
        if (hi != _hover)
        {
            _hover = hi;
            Cursor = hi >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover >= 0) { _hover = -1; Invalidate(); }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = HitItem(e.Location);
        _selected = idx;
        Invalidate();
        if (idx < 0) return;
        long now = Environment.TickCount64;
        if (_lastClickIdx == idx && now - _lastClickAt <= 550)
        {
            _lastClickIdx = -1;
            Launch(_cells[idx].Item);
        }
        else
        {
            _lastClickIdx = idx;
            _lastClickAt = now;
        }
    }

    private void Launch(DeskItem it)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(it.Path) { UseShellExecute = true });
            _deck.LogLine($"desktop launch [{it.Name}] type={it.Type}");
        }
        catch (Exception ex)
        {
            _deck.LogLine($"desktop launch FAIL [{it.Name}]: {ex.GetType().Name}: {ex.Message}");
        }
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
    // 1.0: 虚拟桌面视图（没有并排窗口时显示在左侧工作区；退出 TileDeck 即关闭）
    private DesktopView? _deskView;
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
    private sealed class ChipInfo { public Rectangle Rect; public int Kind; public int Index; public string Text = ""; }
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

    // 1.2: 右下角系统托盘图标（程序菜单）：左键把侧栏激活到前台，右键菜单 = 简单设置（浅色/深色主题、重置窗口比例、清空并排）+ 退出
    private NotifyIcon? _tray;
    private ContextMenuStrip? _trayMenu;
    private Icon? _trayIcon;
    private ToolStripMenuItem? _trayThemeLight, _trayThemeDark, _trayReset, _trayClear;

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
        _timer.Tick += (_, _) => { TryRefresh(); };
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

        // 0.6: 监听系统「窗口要开始移动/缩放」事件 → 平铺窗口的拖动被取消（只保留分隔条拖动）
        _moveHookProc = OnMoveSizeEvent;
        _moveHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_MOVESIZESTART, Native.EVENT_SYSTEM_MOVESIZEEND,
            IntPtr.Zero, _moveHookProc, 0, 0, Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
        LogLine($"movehook=0x{_moveHook.ToInt64():X}");

        TryRefresh();
        LogState();
        _timer.Start();
        SetupTray();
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
            _trayReset = new ToolStripMenuItem("重置窗口比例", null, (_, _) => ResetProportions());
            _trayClear = new ToolStripMenuItem("清空并排（还原窗口）", null, (_, _) => ClearAllTiled());
            var exit = new ToolStripMenuItem("退出 TileDeck", null, (_, _) => Close());
            _trayMenu.Items.Add(new ToolStripMenuItem("TileDeck 1.2") { Enabled = false });
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayThemeLight);
            _trayMenu.Items.Add(_trayThemeDark);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayReset);
            _trayMenu.Items.Add(_trayClear);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(exit);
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
        if (_trayReset != null) _trayReset.Enabled = _tiled.Count >= 2;
        if (_trayClear != null) _trayClear.Enabled = _tiled.Count > 0;
        LogLine($"traymenu open tiled={_tiled.Count} light={(Th.IsLight ? 1 : 0)}");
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

    /// <summary>1.2: 托盘菜单「清空并排」—— 所有并排窗口还原回加入前的位置，回到 n=0（虚拟桌面重新出现）。</summary>
    private void ClearAllTiled()
    {
        foreach (var h in _tiled.ToList()) { ClearTileDecor(h); RestoreOriginal(h); }
        _tiled.Clear();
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
        // 1.0: 退出时关掉虚拟桌面视图（只是关我们自己的普通窗口，真实桌面/用户窗口一律不动）
        if (_deskView != null)
        {
            try { _deskView.Close(); _deskView.Dispose(); } catch { }
            _deskView = null;
        }
        // 0.8: 退出时把还留在并排里的窗口还原到加入前的原位置（不再有「被 deck 最小化」的窗口要恢复）
        foreach (var h in _origState.Keys.ToList()) RestoreOriginal(h);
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
        var wa = Screen.PrimaryScreen.WorkingArea;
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

    /// <summary>按宽度流式排 chips（布局风格 + 重置比例），返回排完后的底部 y。yStart 传 0 可用来量高度。
    /// 1.1: 「显示放大」档位 chips 已移除。</summary>
    private int BuildChips(int yStart, int w, Func<int, int> S)
    {
        _chips.Clear();
        _styleLabelRect = Rectangle.Empty;
        int n = _tiled.Count;
        int chipH = S(28);
        int cx = _pad, cy = yStart, right = w - _pad;

        void AddChip(int kind, int index, string text)
        {
            int cw = TextRenderer.MeasureText(text, _fontLabel).Width + S(20);
            cw = Math.Max(S(44), Math.Min(cw, w - 2 * _pad));
            if (cx > _pad && cx + cw > right) { cx = _pad; cy += chipH + S(6); }
            _chips.Add(new ChipInfo { Rect = new Rectangle(cx, cy, cw, chipH), Kind = kind, Index = index, Text = text });
            cx += cw + S(6);
        }

        if (n >= 2)
        {
            _styleLabelRect = new Rectangle(_pad, cy, w - 2 * _pad, S(22));
            cy = _styleLabelRect.Bottom + S(4);
            var styles = Styles.For(n);
            cx = _pad;
            for (int i = 0; i < styles.Count; i++) AddChip(0, i, styles[i].Name);
            AddChip(1, 0, "↺ 重置比例");
            cy += chipH + S(10);
        }
        return Math.Max(0, cy - yStart);
    }

    /// <summary>1.0: 工作区「虚拟桌面」视图的显隐 / 位置 / z 序维护。没有任何并排窗口时显示，有并排时隐藏。</summary>
    private void SyncDesktopView()
    {
        if (_noDesktop || !IsHandleCreated) return;
        bool vis = _deskView != null && _deskView.Visible;
        bool want = _tiled.Count == 0 && _workspace.Width > 200 && _workspace.Height > 120;
        if (!want)
        {
            if (vis) { _deskView.Hide(); LogStateQuiet(); }
            return;
        }
        if (_deskView == null) _deskView = new DesktopView(this);
        if (_deskView.Bounds != _workspace) _deskView.Bounds = _workspace;
        if (!vis) { _deskView.Show(); LogStateQuiet(); }
        // 始终压在 z 序最底：壁纸之上、所有普通窗口之下（不抢焦点，不挡用户自己打开的窗口）
        Native.SetWindowPos(_deskView.Handle, Native.HWND_BOTTOM, 0, 0, 0, 0,
            Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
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
        SyncDesktopView();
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

        // 0.8: 不再「deck 独占显示」—— 用户自己打开的窗口一律不干预（不最小化、不管 z 序），只在九宫格里出现
        SyncThumbs();
        EnsureFramesZ();
        SyncGutters();
        RefreshPreview();
        SyncDesktopView();   // 1.0: 没有任何并排窗口时，工作区显示「虚拟桌面」（按类型分组的桌面图标网格）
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
            Native.ShowWindow(h, 3 /* SW_MAXIMIZE */);
        }
        else
        {
            if (Native.IsZoomed(h) || Native.IsIconic(h)) Native.ShowWindow(h, Native.SW_RESTORE);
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
        if (_deskView != null && h == _deskView.Handle) return false;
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
    private void UpdateFrame(Rectangle cell, IntPtr h, int vw, int vh)
    {
        var f = FrameOf(h);
        if (f == null)
        {
            f = new TileFrame(this);
            _frames.Add(f);
        }
        bool retarget = f.Target != h;
        double sc = Math.Min((double)cell.Width / vw, (double)cell.Height / vh);
        int dw = Math.Max(1, (int)Math.Round(vw * sc));
        int dh = Math.Max(1, (int)Math.Round(vh * sc));
        // 整幅画面都能放进格子 → 居中，不溢出
        var fit = new Rectangle((cell.Width - dw) / 2, (cell.Height - dh) / 2, dw, dh);
        // 角标：等比缩小显示（虚拟屏）时标出实际比例
        f.Hud = sc < 0.985 ? $"适配 {Math.Round(sc * 100)}%" : "";

        if (retarget && f.Thumb != IntPtr.Zero)
        {
            Native.DwmUnregisterThumbnail(f.Thumb);
            f.Thumb = IntPtr.Zero;
        }
        f.Target = h;
        f.VirtW = vw;
        f.VirtH = vh;
        f.Fit = fit;
        if (f.Bounds != cell) f.Bounds = cell;
        if (!f.Visible) f.Show();
        if (f.Thumb == IntPtr.Zero)
        {
            if (Native.DwmRegisterThumbnail(f.Handle, h, out IntPtr th) == 0) f.Thumb = th;
        }
        if (f.Thumb != IntPtr.Zero)
        {
            var props = new Native.DWM_THUMBNAIL_PROPERTIES
            {
                dwFlags = Native.DWM_TNP_RECTDESTINATION | Native.DWM_TNP_VISIBLE | Native.DWM_TNP_OPACITY,
                rcDestination = new Native.RECT { Left = fit.Left, Top = fit.Top, Right = fit.Right, Bottom = fit.Bottom },
                opacity = 255,
                fVisible = true,
                fSourceClientAreaOnly = false,
            };
            Native.DwmUpdateThumbnailProperties(f.Thumb, ref props);
        }
        f.Invalidate();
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
        double sc = (double)f.Fit.Width / f.VirtW;
        double wx = (e.Location.X - f.Fit.X) / sc;
        double wy = (e.Location.Y - f.Fit.Y) / sc;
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
        int si = _styleByN.TryGetValue(n, out var v) ? Math.Clamp(v, 0, styles.Count - 1) : 0;
        _styleByN[n] = si;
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
        _tree = styles[index].Build();
        _treeCount = n;
        ApplyLayout(false, IntPtr.Zero);
    }

    private void ResetProportions()
    {
        int n = _tiled.Count;
        if (n < 2) return;
        int si = _styleByN.TryGetValue(n, out var v) ? v : 0;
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
            if (Native.IsIconic(h)) Native.ShowWindow(h, Native.SW_RESTORE);
            if (Native.IsZoomed(h)) Native.ShowWindow(h, Native.SW_RESTORE);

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
                if (c.Kind == 1) ResetProportions();
                else SelectStyle(c.Index);
                return;
            }
        }

        int idx = HitCell(e.Location);
        if (idx < 0) return;
        IntPtr h = _deck[idx];
        if (h == IntPtr.Zero) return;
        LogLine($"mousedown btn={e.Button} loc={e.Location} idx={idx}");

        if (e.Button == MouseButtons.Left)
        {
            // 0.8: 左键 = 切换成这个单窗（主窗）；之前并排里的其它窗口还原回各自原位置
            foreach (var old in _tiled) if (old != h) { ClearTileDecor(old); RestoreOriginal(old); }
            _tiled.Clear();
            SaveOriginal(h);
            _tiled.Add(h);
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
                try { ApplyLayout(true, h); } catch (Exception ex) { LogLine("applylayout EX: " + ex); throw; }
            }
            else
            {
                ClearTileDecor(h);
                RestoreOriginal(h);   // 0.8: 移出并排 → 回到加入前的原位置（不再最小化隐藏）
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
        if (_deskView != null) _deskView.ApplyTheme();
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

        // layout style chips（1.1: 显示放大 chips 已移除）
        if (_chips.Count > 0)
        {
            int active = _styleByN.TryGetValue(_tiled.Count, out var ai) ? ai : 0;
            if (!_styleLabelRect.IsEmpty)
                TextRenderer.DrawText(g, $"并排布局 · {_tiled.Count} 个窗口", _fontSmall, _styleLabelRect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            foreach (var c in _chips)
            {
                bool on = c.Kind == 0 && c.Index == active;
                using (var path = RoundRect(c.Rect, 6 * _s))
                {
                    using (var fill = new SolidBrush(on ? Th.ChipOnBg : GC(Th.ChipBg, 150)))
                        g.FillPath(fill, path);
                    using var pen = new Pen(on ? Th.ChipOnBorder : (Th.IsLight ? Th.ChipBorder : Color.FromArgb(60, 63, 75)), on ? 1.6f : 1f);
                    g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, c.Text, _fontLabel, c.Rect,
                    on ? Th.ChipOnText : (c.Kind == 0 ? TextColor : SubText),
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
            // 1.0: 虚拟桌面视图状态（deskwin=hwnd|x,y,w,h|visible|items；deskgroupK=类型|数量；deskitemK=类型|名称|x,y,w,h）
            if (_deskView != null && _deskView.IsHandleCreated)
            {
                var dr = _deskView.Bounds;
                sb.AppendLine($"deskwin=0x{_deskView.Handle.ToInt64():X}|{dr.X},{dr.Y},{dr.Width},{dr.Height}|{(_deskView.Visible ? 1 : 0)}|{_deskView.ItemCount}");
                var dg = _deskView.Groups();
                for (int k = 0; k < dg.Count; k++)
                    sb.AppendLine($"deskgroup{k}={dg[k].Type}|{dg[k].Count}");
                var di = _deskView.ItemRects();
                for (int k = 0; k < di.Count; k++)
                {
                    var it = di[k];
                    sb.AppendLine($"deskitem{k}={it.Type}|{it.Name}|{it.Rect.X},{it.Rect.Y},{it.Rect.Width},{it.Rect.Height}");
                }
            }
            else sb.AppendLine("deskwin=");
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