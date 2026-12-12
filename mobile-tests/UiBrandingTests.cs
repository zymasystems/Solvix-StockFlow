using Solvix.Sims.Services;

namespace Solvix.Mobile.Auth.Tests;

public sealed class UiBrandingTests
{
    [Theory]
    [InlineData("#ffffff", "#172a3c")]
    [InlineData("#000000", "#ffffff")]
    [InlineData("invalid", "#ffffff")]
    public void BrandForegroundColorHasContrastAgainstBrand(string brandColor, string expectedForeground)
    {
        Assert.Equal(expectedForeground, Ui.BrandForegroundColor(brandColor));
    }

    [Theory]
    [InlineData("#12abEF", "#12abEF")]
    [InlineData("red", "#4f46e5")]
    [InlineData("#12abxF", "#4f46e5")]
    public void SafeBrandColorOnlyAllowsHexColors(string brandColor, string expectedColor)
    {
        Assert.Equal(expectedColor, Ui.SafeBrandColor(brandColor));
    }
}
