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
            list.Add(("网格", () => Grid(n)));
            list.Add(("单行", () => Row(Eq(n), Leaves(n))));
            list.Add(("单列", () => Col(Eq(n), Leaves(n))));
        }
        return list;
    }

    private static SplitNode Grid(int n)
    {
        int rows = (n + 2) / 3;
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
        BackColor = Color.FromArgb(77, 163, 255);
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
        using var pen = new Pen(_hot ? Color.White : Color.FromArgb(200, 220, 255), 1f);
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
    public int PanX, PanY;                   // 0.5: scroll offset when zoomed past the cell (source-space pixels)
    public string Hud = "";                  // 0.7: 左上角倍率角标（空 = 不画）
    // 0.7: 放大后支持左键拖动平移（拖 >3px 算拖动、否则当普通点击转发）
    private bool _press, _moved;
    private Point _downPt;
    private int _pan0X, _pan0Y;
    private Font? _font;
    private Font? _fontHud;

    public TileFrame(SidebarForm deck)
    {
        _deck = deck;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        BackColor = Color.FromArgb(15, 16, 20);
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

    private bool CanPan => Fit.Width > Width || Fit.Height > Height;

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && e.Clicks >= 2 && (CanPan || PanX != 0 || PanY != 0))
        {
            // 0.7: 放大/原像素查看时双击 = 在「适应」和「100%」之间切换
            _deck.ToggleFrameZoom(this);
            return;
        }
        if (e.Button == MouseButtons.Left && CanPan)
        {
            // 放大/溢出状态：左键先按「拖动平移」处理，松手时没拖动才算点击
            _press = true; _moved = false; _downPt = e.Location; _pan0X = PanX; _pan0Y = PanY;
            Capture = true;
            return;
        }
        _deck.FrameMouseDown(this, e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_press) return;
        int dx = e.X - _downPt.X, dy = e.Y - _downPt.Y;
        if (!_moved && (Math.Abs(dx) > 3 || Math.Abs(dy) > 3)) { _moved = true; Cursor = Cursors.SizeAll; }
        if (_moved) _deck.FramePanTo(this, _pan0X - dx, _pan0Y - dy);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_press && e.Button == MouseButtons.Left)
        {
            _press = false;
            Capture = false;
            Cursor = Cursors.Default;
            bool wasDrag = _moved;
            _moved = false;
            if (!wasDrag) _deck.FrameMouseDown(this, e);   // 没拖动 → 当普通左键点击转发给窗口
        }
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
        using (var pen = new Pen(Color.FromArgb(60, 63, 75), 1f))
            g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        if (Thumb == IntPtr.Zero)
        {
            _font ??= new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            TextRenderer.DrawText(g, "虚拟屏适配中…", _font, ClientRectangle, Color.FromArgb(138, 142, 155),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        if (!string.IsNullOrEmpty(Hud))
        {
            _fontHud ??= new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            var sz = TextRenderer.MeasureText(Hud, _fontHud);
            var r = new Rectangle(6, 6, sz.Width + 12, sz.Height + 4);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Rounded(r, 5))
            using (var br = new SolidBrush(Color.FromArgb(190, 16, 18, 24)))
            using (var pn = new Pen(Color.FromArgb(90, 110, 140), 1f))
            {
                g.FillPath(br, path);
                g.DrawPath(pn, path);
            }
            TextRenderer.DrawText(g, Hud, _fontHud, r, Color.FromArgb(225, 232, 245),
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
        BackColor = Color.FromArgb(20, 21, 25);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.Opaque, true);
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
        GlassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Acrylic.TINT);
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
    public Color AccentColor = Color.FromArgb(77, 163, 255);
    public int TitleH = 30;
    public int Pad = 8;

    public PreviewPopup()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TabStop = false;
        TopMost = true;
        Text = "";
        BackColor = Color.FromArgb(22, 23, 27);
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
            TextRenderer.DrawText(g, "预览不可用", f, ContentRect(), Color.FromArgb(138, 142, 155),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        if (!string.IsNullOrEmpty(TitleText))
        {
            using var f = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            var tr = new Rectangle(Pad + 2, ClientSize.Height - TitleH, ClientSize.Width - 2 * Pad - 4, TitleH - 2);
            TextRenderer.DrawText(g, TitleText, f, tr, Color.FromArgb(232, 233, 238),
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

public sealed class SidebarForm : Form
{
    // 0.8: 网格随宽度自适应 —— 宽 ≥ 220 时 2 列 × 5 行 = 10 格；更窄自动切成 1 列 × 6 行 = 6 格
    private const int MAX_SLOTS = 10;
    private int _cols = 2, _rows = 5, _slots = 10;
    private const uint AppBarCallbackMsg = 0x8000 + 0x42;

    private static readonly Color BgColor = Color.FromArgb(22, 23, 27);
    private static readonly Color CellColor = Color.FromArgb(33, 35, 42);
    private static readonly Color CellBorder = Color.FromArgb(54, 57, 68);
    private static readonly Color Accent = Color.FromArgb(77, 163, 255);
    private static readonly Color TextColor = Color.FromArgb(232, 233, 238);
    private static readonly Color SubText = Color.FromArgb(138, 142, 155);
    private static readonly Color WarnColor = Color.FromArgb(255, 176, 84);

    private readonly bool _reserveWorkArea;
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
    // 0.8: deck 进一步收窄 —— 默认 240，可拖 150~900；拖到 < 220 自动变成 1 列大格子
    private int DefaultDeckWidth => (int)Math.Round(240 * _s);
    private int MinDeckWidth => (int)Math.Round(150 * _s);
    private int TwoColMinWidth => (int)Math.Round(220 * _s);
    private int MaxDeckWidth
    {
        get
        {
            int bw = _baseWork.Right - _baseWork.Left;
            return Math.Max(MinDeckWidth + 40, Math.Min((int)Math.Round(900 * _s), bw - (int)Math.Round(900 * _s)));
        }
    }
    private Rectangle _headerRect;
    private Rectangle _closeRect, _prevRect, _nextRect;
    private Rectangle _styleLabelRect;
    private Rectangle _hintRect;
    private readonly Rectangle[] _cellRects = new Rectangle[MAX_SLOTS];
    private readonly Rectangle[] _thumbRects = new Rectangle[MAX_SLOTS];
    // 0.9: 九宫格按窗口类型分组显示 —— 每组一条分组条（类型名 + 该类型窗口总数）
    private readonly List<(Rectangle Rect, string Type, int Total)> _groupBars = new();
    private int _pad, _gap, _labelH;

    private Font _fontHeader, _fontLabel, _fontSmall;

    private readonly List<IntPtr[]> _pages = new() { new IntPtr[MAX_SLOTS] };
    private int _page;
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
    }
    private readonly List<TileExpect> _expect = new();
    private readonly List<TileFrame> _frames = new();
    private readonly Dictionary<IntPtr, Size> _minSize = new();

    // 0.7: 显示放大重做 —— 档位是「相对窗口真实像素」的绝对倍率：适应 = 整窗等比塞进格子；100% = 1:1 原始像素（虚拟屏最清晰）；
    //     125/150/200% = 像素放大。Ctrl+滚轮在格子上可以只调这一格（_zoomByH），chips 一次性应用到全部格子。
    // 0.8: 删掉 300%（放大过头纯糊，没意义）。
    private static readonly double[] ZoomLevels = { 0, 1.0, 1.25, 1.5, 2.0 };
    private static readonly string[] ZoomLabels = { "适应", "100%", "125%", "150%", "200%" };
    private int _zoomIdx = 0;
    private readonly Dictionary<IntPtr, int> _zoomByH = new();
    private int EffectiveZoom(IntPtr h) => _zoomByH.TryGetValue(h, out var z) ? z : _zoomIdx;
    private Rectangle _zoomLabelRect;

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
        if (_hoverIdx < 0 || _hoverIdx >= _slots) return;
        var cur = _pages[_page];
        IntPtr h = cur[_hoverIdx];
        if (h == IntPtr.Zero || !Native.IsWindow(h)) return;
        ShowPreviewFor(h);
    }

    private void ShowPreviewFor(IntPtr h)
    {
        if (_preview == null || _preview.IsDisposed) _preview = new PreviewPopup();
        int S(int v) => (int)Math.Round(v * _s);
        int W = S(640), H = S(400);
        _preview.TitleH = S(30);
        _preview.Pad = S(8);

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
            _preview.TitleText = TitleOf(h);
            if (!_preview.Visible) _preview.Show();
            if (Native.DwmRegisterThumbnail(_preview.Handle, h, out IntPtr th) == 0) _preview.Thumb = th;
        }
        else
        {
            _preview.TitleText = TitleOf(h);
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
        var cur = _pages[_page];
        IntPtr target = _preview.Visible ? _preview.Target : IntPtr.Zero;
        if (target == IntPtr.Zero) return;
        bool stillThere = false;
        foreach (var x in cur) if (x == target && Native.IsWindow(target)) { stillThere = true; break; }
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
        _glassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Acrylic.TINT);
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
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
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

    /// <summary>0.8: 网格随侧栏宽度自适应；跨过 2 列 ↔ 1 列阈值时把当前所有槽位拍平后按新每页格数重新分页。</summary>
    private void EnsureGrid(int width)
    {
        int cols = width >= TwoColMinWidth ? 2 : 1;
        int rows = cols == 2 ? MAX_SLOTS / 2 : 6;
        if (cols == _cols && rows == _rows) return;

        var flat = new List<IntPtr>();
        foreach (var pg in _pages)
            foreach (var h in pg)
                if (h != IntPtr.Zero) flat.Add(h);

        _cols = cols; _rows = rows; _slots = cols * rows;
        _pages.Clear();
        for (int i = 0; i < flat.Count; i++)
        {
            if (i % _slots == 0) _pages.Add(new IntPtr[_slots]);
            _pages[i / _slots][i % _slots] = flat[i];
        }
        if (_pages.Count == 0) _pages.Add(new IntPtr[_slots]);
        if (_page >= _pages.Count) _page = _pages.Count - 1;
        if (_hoverIdx >= 0 || (_preview != null && _preview.Visible)) ClearHover();
        LogLine($"grid cols={_cols} rows={_rows} slots={_slots} w={width}");
    }

    private void LayoutRects()
    {
        int w = ClientSize.Width, h = ClientSize.Height;
        int S(int v) => (int)Math.Round(v * _s);

        EnsureGrid(w);

        _headerRect = new Rectangle(0, 0, w, S(42));
        int btn = S(26);
        _closeRect = new Rectangle(w - S(8) - btn, (_headerRect.Height - btn) / 2, btn, btn);
        _nextRect = new Rectangle(_closeRect.X - S(4) - btn, _closeRect.Y, btn, btn);
        _prevRect = new Rectangle(_nextRect.X - btn, _nextRect.Y, btn, btn);

        _pad = S(12);
        _gap = 0;   // 0.8: 格子之间无间隔，格子紧贴屏幕/侧栏边缘（不再有 12px 外边距），把显示空间用满
        int cellW = w / _cols;
        int thumbH = (int)Math.Round(cellW * 9.0 / 16.0);
        _labelH = S(20);
        int cellH = thumbH + _labelH;
        int top = _headerRect.Bottom;

        // 0.9: 按类型分组排版 —— 每组先画一条分组条（类型名 + 数量），再按 2 列（或 1 列）排该组的格子；
        //      不同组各自起行、组间留 S(6) 间隙；本页只排到最后一个非空窗口，不再画空框
        _groupBars.Clear();
        for (int i = 0; i < MAX_SLOTS; i++) { _cellRects[i] = Rectangle.Empty; _thumbRects[i] = Rectangle.Empty; }
        int barH = S(24), grpGap = S(6);
        var cur = _pages[_page];
        int gy = top;
        int i0 = 0;
        while (i0 < _slots && cur[i0] != IntPtr.Zero)
        {
            string ty = TypeOf(cur[i0]);
            int k = i0;
            while (k < _slots && cur[k] != IntPtr.Zero && TypeOf(cur[k]) == ty) k++;
            int cnt = k - i0;
            if (i0 > 0) gy += grpGap;
            var bar = new Rectangle(0, gy, w, barH);
            _groupBars.Add((bar, ty, TotalOfType(ty)));
            gy = bar.Bottom;
            for (int j = 0; j < cnt; j++)
            {
                int r = j / _cols, c = j % _cols;
                var cell = new Rectangle(c * cellW, gy + r * cellH, cellW, cellH);
                _cellRects[i0 + j] = cell;
                _thumbRects[i0 + j] = new Rectangle(cell.X + S(3), cell.Y + S(3), cell.Width - S(6), thumbH - S(4));
            }
            gy += ((cnt + _cols - 1) / _cols) * cellH;
            i0 = k;
        }

        // style chips area (only while 2+ windows are tiled) + 显示放大 chips（0.6：只要有平铺窗口就常驻，所有排版都能选）
        int gridBottom = gy;
        int y = gridBottom + S(12);
        _chips.Clear();
        _styleLabelRect = Rectangle.Empty;
        _zoomLabelRect = Rectangle.Empty;
        int n = _tiled.Count;
        int chipH = S(28);
        int cx = _pad, cy = y, right = w - _pad;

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
            _styleLabelRect = new Rectangle(_pad, y, w - 2 * _pad, S(22));
            y = _styleLabelRect.Bottom + S(4);
            var styles = Styles.For(n);
            cx = _pad; cy = y;
            for (int i = 0; i < styles.Count; i++) AddChip(0, i, styles[i].Name);
            AddChip(1, 0, "↺ 重置比例");
            y = cy + chipH + S(10);
        }

        if (n >= 1)
        {
            _zoomLabelRect = new Rectangle(_pad, y, w - 2 * _pad, S(22));
            y = _zoomLabelRect.Bottom + S(4);
            cx = _pad; cy = y;
            for (int i = 0; i < ZoomLevels.Length; i++) AddChip(2, i, ZoomLabels[i]);
            y = cy + chipH + S(10);
        }

        _hintRect = new Rectangle(_pad, y, w - 2 * _pad, Math.Max(0, h - y - S(40)));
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
        if (on == _glassOn) return;
        if (on) _glassOn = Acrylic.Set(Handle, Acrylic.ACCENT_ENABLE_ACRYLICBLURBEHIND, Acrylic.TINT);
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
        foreach (var pg in _pages)
            foreach (var h in pg)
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
            RebuildPages(ordered);
            LayoutRects();   // 0.9: 页面内容变了 → 分组条 / 格子位置重排
            changed = true;
        }
        foreach (var dead in _procNames.Keys.Where(k => !set.Contains(k)).ToList()) _procNames.Remove(dead);
        foreach (var dead in _types.Keys.Where(k => !set.Contains(k)).ToList()) _types.Remove(dead);
        foreach (var dead in _zoomByH.Keys.Where(k => !set.Contains(k)).ToList()) _zoomByH.Remove(dead);
        foreach (var dead in _origState.Keys.Where(k => !Native.IsWindow(k)).ToList()) _origState.Remove(dead);

        // 0.8: 被用户自己最小化 / 隐藏的平铺窗口 → 自动移出并排（不抢着还原，用户想最小化就最小化），其余重新排版
        var dropTiled = _tiled.Where(h => !set.Contains(h) || Native.IsIconic(h) || !Native.IsWindowVisible(h)).ToList();
        if (dropTiled.Count > 0)
        {
            foreach (var h in dropTiled) { _origState.Remove(h); _zoomByH.Remove(h); }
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
        Invalidate();
        if (changed) LogState();
    }

    private bool _draggingNow() => _dragGutter >= 0 || _deckDrag;

    /// <summary>0.6: 平铺窗口禁止拖动 / 边框改大小（只保留分隔条拖动调整）；Windows 一进移动/缩放循环就发 WM_CANCELMODE 取消。</summary>
    private void OnMoveSizeEvent(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
    {
        if (hwnd == IntPtr.Zero || !_tiled.Contains(hwnd)) return;
        if (eventType == Native.EVENT_SYSTEM_MOVESIZESTART)
        {
            Native.PostMessageW(hwnd, 0x001F /* WM_CANCELMODE */, IntPtr.Zero, IntPtr.Zero);
            LogLine($"moveblock start hwnd=0x{hwnd.ToInt64():X} title=[{TitleOf(hwnd)}]");
        }
        else if (eventType == Native.EVENT_SYSTEM_MOVESIZEEND)
        {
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

    private const string TypeOther = "其他";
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

    private static string ClassifyType(string procName)
    {
        string p = (procName ?? "").ToLowerInvariant();
        if (p.Length == 0) return TypeOther;
        foreach (var row in TypeTable)
            foreach (var x in row.Procs)
                if (p == x) return row.Name;
        return TypeOther;
    }

    private static int TypeRankOf(string type)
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
        foreach (var pg in _pages)
            foreach (var h in pg)
                if (h != IntPtr.Zero && TypeOf(h) == ty) c++;
        return c;
    }

    // ---- 0.6/0.9: 固定排序（类型倒序 → 程序名降序 → 标题降序 → 句柄升序）+ 分页重建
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
        int k = 0;
        foreach (var pg in _pages)
        {
            for (int i = 0; i < _slots && i < pg.Length; i++)
            {
                if (pg[i] == IntPtr.Zero) continue;
                if (k >= ordered.Count || pg[i] != ordered[k]) return false;
                k++;
            }
        }
        return k == ordered.Count;
    }

    private void RebuildPages(List<IntPtr> ordered)
    {
        _pages.Clear();
        for (int i = 0; i < ordered.Count; i++)
        {
            if (i % _slots == 0) _pages.Add(new IntPtr[_slots]);
            _pages[i / _slots][i % _slots] = ordered[i];
        }
        if (_pages.Count == 0) _pages.Add(new IntPtr[_slots]);
        if (_page >= _pages.Count) _page = _pages.Count - 1;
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
        var cur = _pages[_page];
        var wanted = new HashSet<IntPtr>();
        for (int i = 0; i < cur.Length; i++) if (cur[i] != IntPtr.Zero) wanted.Add(cur[i]);

        foreach (var src in _thumbs.Keys.Where(k => !wanted.Contains(k)).ToList())
        {
            Native.DwmUnregisterThumbnail(_thumbs[src].Thumb);
            _thumbs.Remove(src);
        }

        for (int i = 0; i < cur.Length; i++)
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

    private void UpdateFrame(Rectangle cell, IntPtr h, int vw, int vh, int zoomIdx)
    {
        var f = FrameOf(h);
        if (f == null)
        {
            f = new TileFrame(this);
            _frames.Add(f);
        }
        bool retarget = f.Target != h;
        // 0.7: 档位语义改为「相对窗口真实像素的绝对倍率」：适应 = 整窗等比塞进格子；100% = 1:1；125/150/200% = 像素放大（0.8 删掉 300%）
        double fitSc = Math.Min((double)cell.Width / vw, (double)cell.Height / vh);
        double sc = zoomIdx <= 0 ? fitSc : ZoomLevels[zoomIdx];
        int dw = Math.Max(1, (int)Math.Round(vw * sc));
        int dh = Math.Max(1, (int)Math.Round(vh * sc));
        bool ovX = dw > cell.Width, ovY = dh > cell.Height;
        Rectangle fit;
        if (!ovX && !ovY)
        {
            // 整幅画面都能放进格子（含「适应」）→ 居中，不溢出
            f.PanX = 0;
            f.PanY = 0;
            fit = new Rectangle((cell.Width - dw) / 2, (cell.Height - dh) / 2, dw, dh);
        }
        else
        {
            // 溢出格子（100% 的虚拟屏 / 放大档）→ 从左上角开始看，超出部分靠 拖动 / 滚轮 平移，夹在 0..溢出量
            int maxX = Math.Max(0, dw - cell.Width);
            int maxY = Math.Max(0, dh - cell.Height);
            if (retarget) { f.PanX = 0; f.PanY = 0; }
            f.PanX = Math.Clamp(f.PanX, 0, maxX);
            f.PanY = Math.Clamp(f.PanY, 0, maxY);
            fit = new Rectangle(-f.PanX, -f.PanY, dw, dh);
        }
        // 角标：放大档显示倍率 + 操作提示；「适应」时若是缩小显示（虚拟屏）也标出实际比例
        if (zoomIdx > 0) f.Hud = $"{ZoomLabels[zoomIdx]} · 拖动 / 滚轮平移";
        else if (sc < 0.985) f.Hud = $"适应 · {Math.Round(sc * 100)}%";
        else f.Hud = "";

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

    /// <summary>0.7: 双击帧 → 该格在「适应」和「100% 原始像素」之间切换。</summary>
    internal void ToggleFrameZoom(TileFrame f)
    {
        IntPtr h = f.Target;
        if (h == IntPtr.Zero) return;
        int cur = EffectiveZoom(h);
        int next = cur == 0 ? 1 : 0;
        if (next == cur) return;
        _zoomByH[h] = next;
        f.PanX = 0; f.PanY = 0;
        LogLine($"cellzoom target=[{TitleOf(h)}] idx={next} ({ZoomLabels[next]}) dblclick");
        ApplyLayout(false, IntPtr.Zero);
    }

    /// <summary>0.7: 帧内左键拖动平移（拖 PanX/PanY，夹在溢出范围内）。</summary>
    internal void FramePanTo(TileFrame f, int panX, int panY)
    {
        IntPtr h = f.Target;
        if (h == IntPtr.Zero) return;
        int maxX = Math.Max(0, f.Fit.Width - f.Bounds.Width);
        int maxY = Math.Max(0, f.Fit.Height - f.Bounds.Height);
        int nx = Math.Clamp(panX, 0, maxX), ny = Math.Clamp(panY, 0, maxY);
        if (nx == f.PanX && ny == f.PanY) return;
        f.PanX = nx; f.PanY = ny;
        UpdateFrame(f.Bounds, h, f.VirtW, f.VirtH, EffectiveZoom(h));
        LogLine($"framepan drag target=[{TitleOf(h)}] pan={f.PanX},{f.PanY} fit={f.Fit.X},{f.Fit.Y},{f.Fit.Width},{f.Fit.Height}");
    }

    internal void FrameMouseWheel(TileFrame f, MouseEventArgs e)
    {
        IntPtr h = f.Target;
        if (h == IntPtr.Zero) return;
        // 0.7: Ctrl+滚轮 = 只调这一格的放大档位（适应↔100%↔125%↔150%↔200%，0.8 删掉 300%）
        if ((Control.ModifierKeys & Keys.Control) != 0)
        {
            int cur = EffectiveZoom(h);
            int next = Math.Clamp(cur + (e.Delta > 0 ? 1 : -1), 0, ZoomLabels.Length - 1);
            if (next == cur) return;
            _zoomByH[h] = next;
            f.PanX = 0; f.PanY = 0;
            LogLine($"cellzoom target=[{TitleOf(h)}] idx={next} ({ZoomLabels[next]})");
            ApplyLayout(false, IntPtr.Zero);
            return;
        }
        // 画面溢出格子（100% 的虚拟屏 / 放大档）：滚轮上下平移，Shift+滚轮 左右平移；没溢出就原样转发给窗口
        if (f.Fit.Width > f.Bounds.Width || f.Fit.Height > f.Bounds.Height)
        {
            int step = Math.Max(24, f.Bounds.Height / 8);
            bool shift = (Control.ModifierKeys & Keys.Shift) != 0;
            int dir = e.Delta > 0 ? -1 : 1;
            if (shift) f.PanX += dir * step; else f.PanY += dir * step;
            UpdateFrame(f.Bounds, h, f.VirtW, f.VirtH, EffectiveZoom(h));
            LogLine($"framepan target=[{TitleOf(h)}] pan={f.PanX},{f.PanY} fit={f.Fit.X},{f.Fit.Y},{f.Fit.Width},{f.Fit.Height}");
            LogState();
            return;
        }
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

    /// <summary>0.7: 显示放大档位（适应 / 100% / 125% / 150% / 200%，0.8 删掉 300%）—— chips 一次性套用到所有平铺格子并清掉单格覆盖。
    /// 100% = 窗口真实像素 1:1（虚拟屏格子最清晰）；放大档/100% 下原生格也会套缩略帧，适应档撤帧。</summary>
    private void SetZoom(int index)
    {
        index = Math.Clamp(index, 0, ZoomLevels.Length - 1);
        if (index == _zoomIdx && _zoomByH.Count == 0) return;
        _zoomIdx = index;
        _zoomByH.Clear();
        foreach (var f in _frames) { f.PanX = 0; f.PanY = 0; }
        LogLine($"zoom idx={_zoomIdx} ({ZoomLabels[_zoomIdx]})");
        ApplyLayout(false, IntPtr.Zero);
    }

    private void ApplyLayout(bool activate, IntPtr focusHwnd, bool log = true)
    {
        _tiled.RemoveAll(h => !Native.IsWindow(h));
        int n = _tiled.Count;
        if (n == 0)
        {
            ReleaseAllFrames();
            _expect.Clear();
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
            int zi = EffectiveZoom(h);
            if (Native.IsIconic(h)) Native.ShowWindow(h, Native.SW_RESTORE);
            if (Native.IsZoomed(h)) Native.ShowWindow(h, Native.SW_RESTORE);

            bool ok = Native.SetWindowPos(h, Native.HWND_TOP, cell.X, cell.Y, cell.Width, cell.Height,
                Native.SWP_SHOWWINDOW | Native.SWP_NOACTIVATE);
            if (!ok) { anyFail = true; failTitle = TitleOf(h); continue; }

            // read back: did the app refuse to go below its own minimum size?
            Native.GetWindowRect(h, out var ar);
            int aw = ar.Right - ar.Left, ah = ar.Bottom - ar.Top;
            bool overflow = aw > cell.Width + 1 || ah > cell.Height + 1;

            if (!overflow)
            {
                if (zi > 0)
                {
                    // 原生贴合格的窗口在 100%/放大档也套一层缩略帧：dest = 格子 × 倍率（100% 原样、放大档像素放大），窗口本身不动
                    UpdateFrame(cell, h, cell.Width, cell.Height, zi);
                    framed.Add(h);
                }
                else ReleaseFrame(h);
                _expect.Add(new TileExpect { H = h, Rect = cell, Scaled = false });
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
                UpdateFrame(cell, h, vw, vh, zi);
                framed.Add(h);
                _expect.Add(new TileExpect { H = h, Rect = new Rectangle(vx, vy, vw, vh), Scaled = true, VirtW = vw, VirtH = vh });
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
            if (_pages.Count > 1 && _prevRect.Contains(e.Location)) { TurnPage(-1); return; }
            if (_pages.Count > 1 && _nextRect.Contains(e.Location)) { TurnPage(1); return; }

            foreach (var c in _chips)
            {
                if (!c.Rect.Contains(e.Location)) continue;
                if (c.Kind == 1) ResetProportions();
                else if (c.Kind == 2) SetZoom(c.Index);
                else SelectStyle(c.Index);
                return;
            }
        }

        int idx = HitCell(e.Location);
        if (idx < 0) return;
        IntPtr h = _pages[_page][idx];
        if (h == IntPtr.Zero) return;
        LogLine($"mousedown btn={e.Button} loc={e.Location} idx={idx} page={_page}");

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

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (_pages.Count > 1) TurnPage(e.Delta > 0 ? -1 : 1);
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
            IntPtr hh = hi >= 0 ? _pages[_page][hi] : IntPtr.Zero;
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
        for (int i = 0; i < _slots; i++)
            if (_cellRects[i].Contains(p)) return i;
        return -1;
    }

    private void TurnPage(int delta)
    {
        if (_pages.Count <= 1) return;
        _page = (_page + delta + _pages.Count) % _pages.Count;
        LayoutRects();   // 0.9: 新一页的分组/格子位置不同，先重排再挂缩略图
        SyncThumbs();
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
            new Rectangle(_pad, 0, _prevRect.Left - _pad - 4, _headerRect.Height),
            TextColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        if (_pages.Count > 1)
        {
            DrawButton(g, _prevRect, "‹");
            DrawButton(g, _nextRect, "›");
            var pr = new Rectangle(_prevRect.Right, 0, _nextRect.Left - _prevRect.Right, _headerRect.Height);
            TextRenderer.DrawText(g, $"{_page + 1}/{_pages.Count}", _fontSmall, pr, SubText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        DrawButton(g, _closeRect, "✕");

        using (var pen = new Pen(SepColor))
            g.DrawLine(pen, 0, _headerRect.Bottom - 1, ClientSize.Width, _headerRect.Bottom - 1);

        // 0.9: 分组条 —— 每种窗口类型一条：左侧强调条 + 类型名 + 该类型窗口总数
        foreach (var gb in _groupBars)
        {
            using (var path = RoundRect(gb.Rect, 4 * _s))
            using (var fill = new SolidBrush(GC(Color.FromArgb(32, 46, 70), 200)))
                g.FillPath(fill, path);
            using (var acc = new SolidBrush(Accent))
                g.FillRectangle(acc, gb.Rect.X + S(2), gb.Rect.Y + S(6), S(3), gb.Rect.Height - S(12));
            var tr = new Rectangle(gb.Rect.X + S(10), gb.Rect.Y, gb.Rect.Width - S(44), gb.Rect.Height);
            TextRenderer.DrawText(g, gb.Type, _fontLabel, tr, TextColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            var nr = new Rectangle(gb.Rect.Right - S(38), gb.Rect.Y, S(32), gb.Rect.Height);
            TextRenderer.DrawText(g, gb.Total.ToString(), _fontSmall, nr, SubText,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        var cur = _pages[_page];
        for (int i = 0; i < _slots; i++)
        {
            var cell = _cellRects[i];
            IntPtr h = cur[i];
            if (cell.IsEmpty || h == IntPtr.Zero) continue;   // 0.9: 分组排版后只画有窗口的格子（不再画空框）
            bool inTiled = _tiled.Contains(h);

            using (var path = RoundRect(cell, 6 * _s))
            {
                using (var fill = new SolidBrush(GC(CellColor, 150))) g.FillPath(fill, path);
                using var border = new Pen(inTiled ? Accent : CellBorder, inTiled ? Math.Max(1.5f, 2 * _s) : 1f);
                g.DrawPath(border, path);
            }

            {
                var labelRect = new Rectangle(cell.X + S(5), cell.Bottom - _labelH, cell.Width - S(10), _labelH - S(1));
                string label = TitleOf(h);
                TextRenderer.DrawText(g, label, _fontLabel, labelRect, inTiled ? Accent : TextColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        // layout style chips + 显示放大 chips (0.5 虚拟屏缩放 → 0.6 全排版常驻)
        if (_chips.Count > 0)
        {
            int active = _styleByN.TryGetValue(_tiled.Count, out var ai) ? ai : 0;
            if (!_styleLabelRect.IsEmpty)
                TextRenderer.DrawText(g, $"并排布局 · {_tiled.Count} 个窗口", _fontSmall, _styleLabelRect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (!_zoomLabelRect.IsEmpty)
                TextRenderer.DrawText(g, "显示放大（100% = 原始像素）", _fontSmall, _zoomLabelRect, SubText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            foreach (var c in _chips)
            {
                bool on = (c.Kind == 0 && c.Index == active) || (c.Kind == 2 && c.Index == _zoomIdx);
                using (var path = RoundRect(c.Rect, 6 * _s))
                {
                    using (var fill = new SolidBrush(on ? GC(Color.FromArgb(30, 66, 110), 225) : GC(Color.FromArgb(38, 40, 48), 150)))
                        g.FillPath(fill, path);
                    using var pen = new Pen(on ? Accent : Color.FromArgb(60, 63, 75), on ? 1.6f : 1f);
                    g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, c.Text, _fontLabel, c.Rect,
                    on ? Color.White : (c.Kind == 0 ? TextColor : SubText),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        // hints
        int y = _hintRect.Y;
        int lineH = S(21);
        int hw = _hintRect.Width;
        DrawHint(g, "左键  切换为单窗显示", ref y, lineH, hw, SubText);
        DrawHint(g, "排序  按类型倒序分组显示", ref y, lineH, hw, SubText);
        DrawHint(g, "右键  加入 / 移出并排（依次 2、3、4… 个）", ref y, lineH, hw, SubText);
        DrawHint(g, "拖动分隔条  调整窗口大小", ref y, lineH, hw, SubText);
        DrawHint(g, "拖动侧栏左边缘  调整侧栏宽度", ref y, lineH, hw, SubText);
        DrawHint(g, "格子小于窗口最小尺寸时  自动等比缩放（虚拟屏）", ref y, lineH, hw, SubText);
        DrawHint(g, "放大后 拖动 / 滚轮 平移（Shift 横向）  Ctrl+滚轮 单格调档", ref y, lineH, hw, SubText);
        DrawHint(g, "滚轮  翻页（窗口超过一页时）", ref y, lineH, hw, SubText);

        if (DateTime.Now < _statusUntil && _status.Length > 0)
        {
            y += S(4);
            DrawHint(g, _status, ref y, lineH, hw, WarnColor);
        }

        int count = _pages.Sum(pg => pg.Count(x => x != IntPtr.Zero));
        using (var pen = new Pen(SepColor))
            g.DrawLine(pen, _pad, ClientSize.Height - S(34), ClientSize.Width - _pad, ClientSize.Height - S(34));
        TextRenderer.DrawText(g, $"窗口 {count}  ·  已并排 {_tiled.Count}", _fontSmall,
            new Rectangle(_pad, ClientSize.Height - S(32), hw, S(24)), SubText,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    private void DrawHint(Graphics g, string text, ref int y, int lineH, int width, Color color)
    {
        TextRenderer.DrawText(g, text, _fontSmall, new Rectangle(_pad, y, width, lineH), color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        y += lineH;
    }

    // 毛玻璃模式下颜色按半透明叠在亚克力上；纯色回退时保持原样不透明
    private Color GC(Color c, int glassAlpha) => _glassOn ? Color.FromArgb(glassAlpha, c) : c;
    private Color SepColor => _glassOn ? Color.FromArgb(40, 255, 255, 255) : Color.FromArgb(42, 44, 53);

    private void DrawButton(Graphics g, Rectangle r, string glyph)
    {
        using (var path = RoundRect(r, 5 * _s))
        using (var fill = new SolidBrush(GC(Color.FromArgb(38, 40, 48), 150)))
        using (var pen = new Pen(Color.FromArgb(60, 63, 75)))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
        TextRenderer.DrawText(g, glyph, _fontSmall, r, TextColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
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

    private void LogLine(string s)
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
            sb.AppendLine($"page={_page} pages={_pages.Count} tiled={n} thumbs={_thumbs.Count} workspace={_workspace.Left},{_workspace.Top},{_workspace.Right},{_workspace.Bottom}");
            sb.AppendLine($"sbw={_appBarWidth}");
            sb.AppendLine($"glass={(_glassOn ? 1 : 0)}");
            sb.AppendLine($"zoom={_zoomIdx}");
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
            sb.AppendLine("nav=" + Center(_prevRect) + "|" + Center(_nextRect) + "|" + Center(_closeRect));
            sb.AppendLine("tiledList=" + string.Join(" || ", _tiled.Select(TitleOf)));
            var cur = _pages[_page];
            for (int i = 0; i < _slots; i++)
            {
                var h = cur[i];
                int cx = _cellRects[i].X + _cellRects[i].Width / 2;
                int cy = _cellRects[i].Y + _cellRects[i].Height / 2;
                sb.AppendLine($"slot{i}={(h == IntPtr.Zero ? "" : TitleOf(h))}|{cx}|{cy}|{(_thumbs.ContainsKey(h) ? 1 : 0)}");
            }
            foreach (var c in _chips)
                sb.AppendLine($"chip={c.Kind}:{c.Index}:{c.Rect.X + c.Rect.Width / 2},{c.Rect.Y + c.Rect.Height / 2}:{c.Text}");
            // 0.9: 分组条（类型名|该类型总数|x,y,w,h）
            for (int k = 0; k < _groupBars.Count; k++)
            {
                var gb = _groupBars[k];
                sb.AppendLine($"group{k}={gb.Type}|{gb.Total}|{gb.Rect.X},{gb.Rect.Y},{gb.Rect.Width},{gb.Rect.Height}");
            }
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
            // expected outer rects of every tiled window (native = cell; scaled = virtual size)
            for (int i = 0; i < _expect.Count; i++)
            {
                var e = _expect[i];
                sb.AppendLine($"expect{i}={TitleOf(e.H)}|{e.Rect.X},{e.Rect.Y},{e.Rect.Width},{e.Rect.Height}|{(e.Scaled ? 1 : 0)}");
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