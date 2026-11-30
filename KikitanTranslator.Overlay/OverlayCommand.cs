// FORK (feed-overlay): overlay-to-host command channel. The host only
// pushes the feed down "kikitan-feed"; the desktop overlay window needs a
// way back (its X button turns the desktop overlay off in the host).
// JSON over MMF, same pattern as FeedPipe.cs. The overlay creates it;
// the host opens it lazily and tolerates its absence.

using System.IO.MemoryMappedFiles;
using System.Text;
using Newtonsoft.Json;

namespace KikitanTranslator.Overlay;

public sealed class OverlayCommand
{
    [JsonProperty("v")] public int Version { get; set; } = 1;
    [JsonProperty("counter")] public int Counter { get; set; }
    [JsonProperty("desktopOverlayEnabled")] public bool DesktopOverlayEnabled { get; set; } = true;
}

public sealed class OverlayCommandWriter : IDisposable
{
    private const string PipeName = "kikitan-overlay-cmd";
    private const int Capacity = 1024;

    private readonly MemoryMappedFile _mmf;
    private readonly MemoryMappedViewAccessor _accessor;
    private int _counter;
    private bool _disposed;

    public OverlayCommandWriter()
    {
        _mmf = MemoryMappedFile.CreateNew(PipeName, Capacity);
        _accessor = _mmf.CreateViewAccessor();
    }

    public void WriteDesktopOverlayEnabled(bool enabled)
    {
        if (_disposed) return;
        var cmd = new OverlayCommand
        {
            Counter = Interlocked.Increment(ref _counter),
            DesktopOverlayEnabled = enabled,
        };
        var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(cmd));
        if (bytes.Length + 4 > Capacity) return;
        _accessor.Write(0, bytes.Length);
        _accessor.WriteArray(4, bytes, 0, bytes.Length);
    }

    public void Dispose()
    {
        _disposed = true;
        _accessor.Dispose();
        _mmf.Dispose();
    }
}
