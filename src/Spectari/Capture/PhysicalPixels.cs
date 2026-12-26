using System.Runtime.InteropServices;

namespace Spectari.Capture;

/// <summary>
/// While held, Windows reports monitor and window sizes to this thread in real pixels,
/// matching what capture produces. Without it, sizes shrink under a DPI override or on
/// a monitor scaled differently from the main one. Dispose on the same thread.
/// </summary>
internal readonly struct PhysicalPixels : IDisposable
{
    private static readonly IntPtr PerMonitorAwareV2 = new(-4);

    private readonly IntPtr _previous;

    private PhysicalPixels(IntPtr previous) => _previous = previous;

    internal static PhysicalPixels Use() => new(SetThreadDpiAwarenessContext(PerMonitorAwareV2));

    public void Dispose()
    {
        if (_previous != IntPtr.Zero) SetThreadDpiAwarenessContext(_previous);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
}
