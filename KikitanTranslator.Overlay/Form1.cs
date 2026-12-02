using System.Runtime.InteropServices;

namespace KikitanTranslator.Overlay;

public partial class Form1 : Form
{
    private Image img;
    private int time;
    private Bitmap _backBuffer;
    // FORK (feed-overlay): feed frames persist until replaced (no clear timer).
    private bool _feedMode;
    // FORK: the user closed (hid) the window; feed frames must not pop
    // it back open until the desktop overlay is toggled off and on again.
    private bool _hiddenByUser;
    // FORK: the window starts hidden; the first feed frame shows it.
    // (Otherwise an empty titled window sits on the desktop when the
    // desktop overlay is off or has no feed yet.)
    private bool _allowVisible;

    public Form1(Rectangle bounds)
    {
        InitializeComponent();
        // FORK: the desktop overlay is a normal window now — movable via
        // its title bar, minimizable to the taskbar, closeable with X.
        // (Was borderless fullscreen click-through; nothing could move,
        // minimize, or close it.)
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.Text = "KikiVRCTan Overlay";
        // FORK: maximize works now (was disabled — the windowed overlay
        // came out tiny and there was no way to make it bigger).
        this.MaximizeBox = true;
        this.TopMost = true;
        this.BackColor = Color.Lime;
        this.TransparencyKey = Color.Lime;
        this.ShowInTaskbar = true;
        this.Bounds = bounds;
        
        this.DoubleBuffered = true;
        this.SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint,
            true);
        this.UpdateStyles();

        // FORK: layered only (for the lime transparency key), not
        // click-through — the window must take mouse input to be moved.
        int initialStyle = (int)GetWindowLong(this.Handle, GWL_EXSTYLE);
        SetWindowLong(this.Handle, GWL_EXSTYLE, initialStyle | WS_EX_LAYERED);

        // FORK: topmost goes LAST, after the style change above — changing
        // extended styles can drop the window out of the topmost band, and
        // the overlay kept ending up behind other windows.
        AssertTopMost();
    }

    // FORK: (re-)assert the topmost slot. TopMost alone did not hold —
    // the overlay kept sinking behind other windows — so this runs on
    // show, on activation, and after every frame is shown.
    private void AssertTopMost()
    {
        if (!IsHandleCreated || IsDisposed) return;
        this.TopMost = true;
        SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0,
            TOPMOST_FLAGS | SWP_NOACTIVATE);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        AssertTopMost();
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        AssertTopMost();
    }

    // FORK: start hidden (see _allowVisible); Application.Run would
    // otherwise show an empty window before the first feed frame.
    protected override void SetVisibleCore(bool value)
    {
        base.SetVisibleCore(_allowVisible && value);
    }

    // FORK: resizing re-renders the back buffer at the new size.
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (IsHandleCreated && !IsDisposed) RebuildBackBuffer();
    }

    // FORK: closing just hides the window (the VR overlay lives in the
    // same process, so the process must stay up). No message goes to the
    // host — the setting stays on; feed frames will not re-show it until
    // the desktop overlay is toggled off and on again.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            _hiddenByUser = true;
            Hide();
            Console.WriteLine("Desktop overlay closed (hidden).");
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
    
    // FORK: the drawn size of the current frame. The frame is
    // content-width now (FeedRenderer shrinks the desktop PNG to the
    // longest line), so draw it at a fixed scale — half the screen per
    // MaxCanvasWidth of canvas — instead of forcing half-screen wide.
    // Short text gets a narrow window; long text still caps at half the
    // screen. The text stays the same on-screen size either way (same
    // scale factor). The scale also fits a wider-than-max image (legacy
    // 4000px frames) to half the screen, so those still cap there.
    private Size DrawnSize()
    {
        if (img == null) return Size.Empty;
        int maxW = (Screen.PrimaryScreen?.Bounds.Width ?? 1920) / 2;
        double scale = Math.Min((double)maxW / FeedRenderer.MaxCanvasWidth, (double)maxW / img.Width);
        int w = Math.Max(1, (int)Math.Round(img.Width * scale));
        int h = Math.Max(1, (int)Math.Round(img.Height * scale));
        return new Size(w, h);
    }

    private void RebuildBackBuffer()
    {
        var newBuffer = new Bitmap(Math.Max(1, this.ClientSize.Width), Math.Max(1, this.ClientSize.Height));

        using (var g = Graphics.FromImage(newBuffer))
        {
            g.Clear(BackColor);

            if (img != null)
            {
                // FORK: draw 1:1 at the screen-derived size, centered. The
                // window is fitted to this size (FitWindowToImage), so
                // there is no empty border; when the window is bigger
                // (maximized, or dragged larger) the frame stays centered
                // at full size instead of shrinking to fit the window.
                var size = DrawnSize();
                int x = Math.Max(0, (this.ClientSize.Width - size.Width) / 2);
                int y = Math.Max(0, (this.ClientSize.Height - size.Height) / 2);
                g.DrawImage(img, x, y, size.Width, size.Height);
            }
        }

        var old = Interlocked.Exchange(ref _backBuffer, newBuffer);
        old?.Dispose();

        Invalidate();
        Update();
    }

    // FORK: fit the window to the drawn overlay — the frame hugs the
    // content, no empty transparent border. The bottom edge stays put
    // (position preserved), so the feed grows upward as entries arrive,
    // like the old bottom-anchored fullscreen overlay. Skipped while
    // maximized or minimized; the next frame re-fits after restore.
    private void FitWindowToImage()
    {
        if (img == null || WindowState != FormWindowState.Normal) return;
        var target = DrawnSize();
        if (target.IsEmpty || ClientSize == target) return;
        var bottom = this.Top + this.Height;
        ClientSize = target;
        this.Top = bottom - this.Height;
    }

    public void SetImage(Image newImg, int timeLeft)
    {
        _feedMode = false;
        var old = Interlocked.Exchange(ref img, newImg);
        old?.Dispose();

        this.time = timeLeft;

        Invoke(() =>
        {
            FitWindowToImage();
            RebuildBackBuffer();
        });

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

        // FORK: show the window on the first frame, unless the user
        // closed (hid) it — then the frame just updates invisibly.
        Invoke(() =>
        {
            _allowVisible = true;
            if (!Visible && !_hiddenByUser) Show();
            AssertTopMost();
            FitWindowToImage();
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

    // FORK: hide the window without forgetting a user close (the engine
    // stopped — it comes back on the next frame after Start, unless the
    // user closed it). Unlike DisableDesktopOverlay, which is for the
    // desktop overlay setting being turned off.
    public void HideDesktopOverlay()
    {
        // Called from the feed-reader thread; marshal to the UI thread.
        Invoke(() =>
        {
            _allowVisible = false;
            Hide();
            ClearImage();
        });
    }

    // FORK: the host turned the desktop overlay off. Hide the window and
    // forget a user close, so turning it back on re-shows it. (The
    // duration-expiry path uses ClearImage instead, which leaves the
    // closed state alone.)
    public void DisableDesktopOverlay()
    {
        // Called from the feed-reader thread; marshal to the UI thread.
        Invoke(() =>
        {
            _allowVisible = false;
            _hiddenByUser = false;
            Hide();
            ClearImage();
        });
    }

    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_LAYERED = 0x80000;

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const UInt32 SWP_NOSIZE = 0x0001;
    private const UInt32 SWP_NOMOVE = 0x0002;
    private const UInt32 SWP_NOACTIVATE = 0x0010;
    private const UInt32 TOPMOST_FLAGS = SWP_NOMOVE | SWP_NOSIZE;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
}