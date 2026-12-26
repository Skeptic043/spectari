using System.Drawing;
using Spectari.Ui;
using Xunit;

namespace Spectari.Tests;

public sealed class DisplayScalingTests
{
    [Fact]
    public void WindowThatFitsKeepsItsSizes()
    {
        var result = DisplayScaling.Fit(new Size(840, 714), new Size(680, 600), new Size(1920, 1040));

        Assert.Equal((new Size(840, 714), new Size(680, 600)), result);
    }

    [Fact]
    public void WindowTallerThanTheScreenIsShortened()
    {
        var result = DisplayScaling.Fit(new Size(1260, 1071), new Size(1020, 900), new Size(1920, 1040));

        Assert.Equal((new Size(1260, 1040), new Size(1020, 900)), result);
    }

    [Fact]
    public void MinimumSizeNeverExceedsTheScreen()
    {
        var result = DisplayScaling.Fit(new Size(1680, 1428), new Size(1360, 1200), new Size(1280, 680));

        Assert.Equal((new Size(1280, 680), new Size(1280, 680)), result);
    }
}
