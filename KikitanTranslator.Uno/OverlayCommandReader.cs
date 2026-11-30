// FORK (feed-overlay): overlay-to-host command reader. Mirrors
// FeedPipeReader in KikitanTranslator.Overlay (keep the JSON shape in
// sync with OverlayCommand.cs). The overlay creates the MMF; this side
// opens it lazily and tolerates its absence.

using System.IO.MemoryMappedFiles;
using System.Text;
using Newtonsoft.Json;

namespace KikitanTranslator.Uno;

public sealed class OverlayCommandDto
{
    [JsonProperty("v")] public int Version { get; set; } = 1;
    [JsonProperty("counter")] public int Counter { get; set; }
    [JsonProperty("desktopOverlayEnabled")] public bool DesktopOverlayEnabled { get; set; } = true;
}

public sealed class OverlayCommandReader : IDisposable
{
    private const string PipeName = "kikitan-overlay-cmd";

    private MemoryMappedFile? _mmf;
    private MemoryMappedViewAccessor? _accessor;
    private int _lastCounter = -1;
    private bool _disposed;

    private bool EnsureOpen()
    {
        if (_accessor != null) return true;
        try
        {
            _mmf = MemoryMappedFile.OpenExisting(PipeName);
            _accessor = _mmf.CreateViewAccessor();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void Reset()
    {
        _accessor?.Dispose();
        _mmf?.Dispose();
        _accessor = null;
        _mmf = null;
        _lastCounter = -1;
    }

    /// <summary>Returns the new command, or null when unchanged / unavailable.</summary>
    public OverlayCommandDto? Read()
    {
        if (_disposed) return null;
        if (!EnsureOpen()) return null;

        try
        {
            int len = _accessor!.ReadInt32(0);
            if (len <= 0 || len > 1024) return null;

            var bytes = new byte[len];
            _accessor.ReadArray(4, bytes, 0, len);
            var cmd = JsonConvert.DeserializeObject<OverlayCommandDto>(Encoding.UTF8.GetString(bytes));
            if (cmd == null || cmd.Counter == _lastCounter) return null;

            _lastCounter = cmd.Counter;
            return cmd;
        }
        catch
        {
            // Overlay restarted (or torn down); reopen on next poll.
            Reset();
            return null;
        }
    }

    public void Dispose()
    {
        _disposed = true;
        Reset();
    }
}
