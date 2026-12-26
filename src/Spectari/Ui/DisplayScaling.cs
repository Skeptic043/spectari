namespace Spectari.Ui;

/// <summary>Sizes windows for the Windows display scale. Layout sizes are written for 100% scaling.</summary>
internal static class DisplayScaling
{
    private const float DesignDpi = 96;

    /// <summary>
    /// Scales the window and every control in it. Call once, after all controls are
    /// added: anything added or sized later must use LogicalToDeviceUnits itself.
    /// </summary>
    internal static void Apply(Form form)
    {
        form.AutoScaleDimensions = new SizeF(DesignDpi, DesignDpi);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.PerformAutoScale();
        if (form.FormBorderStyle != FormBorderStyle.Sizable) return;

        Size available = Screen.FromPoint(Control.MousePosition).WorkingArea.Size;
        (Size size, Size minimum) = Fit(form.Size, form.MinimumSize, available);
        form.MinimumSize = minimum;
        form.Size = size;
    }

    /// <summary>Limits a window's starting and minimum size to the space the screen has.</summary>
    internal static (Size Size, Size Minimum) Fit(Size size, Size minimum, Size available) =>
        (Smaller(size, available), Smaller(minimum, available));

    private static Size Smaller(Size a, Size b) =>
        new(Math.Min(a.Width, b.Width), Math.Min(a.Height, b.Height));
}
