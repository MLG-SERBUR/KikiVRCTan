using System.Runtime.InteropServices;

namespace KikitanTranslator.Overlay;

public partial class Form1 : Form
{
    private Image img;
    private int time;
    private Bitmap _backBuffer;
    // FORK (feed-overlay): feed frames persist until replaced (no clear timer).
    private bool _feedMode;
    // FORK: overlay-to-host command channel (the X button turns the
    // desktop overlay off in the host); null when it could not be created.
    private OverlayCommandWriter? _commands;

    public Form1(Rectangle bounds)
    {
        InitializeComponent();
        // FORK: the desktop overlay is a normal window now — movable via
        // its title bar, minimizable to the taskbar, closeable with X.
        // (Was borderless fullscreen click-through; nothing could move,
        // minimize, or close it.)
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.Text = "KikiVRCTan Overlay";
        this.MaximizeBox = false;
        this.TopMost = true;
        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;
        this.ShowInTaskbar = true;
        this.Bounds = bounds;

        try { _commands = new OverlayCommandWriter(); }
        catch (Exception e) { Console.WriteLine($"Overlay command channel unavailable: {e.GetType().Name}"); }
        
        this.DoubleBuffered = true;
        this.SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);
        this.UpdateStyles();

        SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, TOPMOST_FLAGS);

        // FORK: layered only (for the lime transparency key), not
        // click-through — the window must take mouse input to be moved.
        int initialStyle = (int)GetWindowLong(this.Handle, GWL_EXSTYLE);
        SetWindowLong(this.Handle, GWL_EXSTYLE, initialStyle | WS_EX_LAYERED);
    }

    // FORK: resizing re-renders the back buffer at the new size.
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (IsHandleCreated && !IsDisposed) RebuildBackBuffer();
    }

    // FORK: closing hides the window instead of killing the overlay
    // process (the VR overlay lives in the same process) and tells the
    // host to turn the desktop overlay off.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            try { _commands?.WriteDesktopOverlayEnabled(false); } catch { }
            Console.WriteLine("Desktop overlay closed; host notified.");
        }
        base.OnFormClosing(e);
    }
    
    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_backBuffer != null)
        {
            e.Graphics.DrawImageUnscaled(_backBuffer, 0, 0);
        }
        else
        {
            e.Graphics.Clear(BackColor);
        }
    }
    
    private void RebuildBackBuffer()
    {
        var newBuffer = new Bitmap(this.Width, this.Height);

        using (var g = Graphics.FromImage(newBuffer))
        {
            g.Clear(BackColor);

            if (img != null)
            {
                int w = this.Width / (_feedMode ? 4 : 5);
                int h = img.Height / (img.Width / (this.Width / (_feedMode ? 4 : 5)));
                int x = (this.Width - w) / 2;
                int y = this.Height - h - 50;

                Console.WriteLine($"Rendering to back buffer: {w}x{h}");
                g.DrawImage(img, x, y, w, h);
            }
        }
        
        var old = Interlocked.Exchange(ref _backBuffer, newBuffer);
        old?.Dispose();

        Invalidate();
        Update();
    }

    public void SetImage(Image newImg, int timeLeft)
    {
        _feedMode = false;
        var old = Interlocked.Exchange(ref img, newImg);
        old?.Dispose();

        this.time = timeLeft;
        
        Invoke(RebuildBackBuffer);

        Task.Run(() =>
        {
            Image captured = this.img;
            Console.WriteLine($"Waiting {timeLeft}ms...");
            Thread.Sleep(timeLeft);
            if (this.img != captured || _feedMode) return;

            var cleared = Interlocked.Exchange(ref img, null);
            cleared?.Dispose();

            Invoke(RebuildBackBuffer);
            Console.WriteLine("Image cleared.");
        });
    }

    // FORK (feed-overlay): persistent feed frame (desktop overlay).
    // displayDurationSec > 0 hides the frame that long after it is shown.
    public void SetFeedImage(Image newImg, int displayDurationSec = 0)
    {
        _feedMode = true;
        var old = Interlocked.Exchange(ref img, newImg);
        old?.Dispose();

        // FORK: re-show the window when the host turns the overlay back
        // on after the user closed (hid) it.
        Invoke(() =>
        {
            if (!Visible) Show();
            RebuildBackBuffer();
        });

        if (displayDurationSec > 0)
        {
            var captured = newImg;
            Task.Run(() =>
            {
                Thread.Sleep(displayDurationSec * 1000);
                try
                {
                    if (_feedMode && ReferenceEquals(this.img, captured) && !IsDisposed)
                        ClearImage();
                }
                catch (ObjectDisposedException) { }
            });
        }
    }

    // FORK (feed-overlay)
    public void ClearImage()
    {
        _feedMode = false;
        var cleared = Interlocked.Exchange(ref img, null);
        cleared?.Dispose();

        Invoke(RebuildBackBuffer);
    }

    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_LAYERED = 0x80000;

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const UInt32 SWP_NOSIZE = 0x0001;
    private const UInt32 SWP_NOMOVE = 0x0002;
    private const UInt32 TOPMOST_FLAGS = SWP_NOMOVE | SWP_NOSIZE;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
}