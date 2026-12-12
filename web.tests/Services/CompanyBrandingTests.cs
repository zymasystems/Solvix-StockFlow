using Solvix.Contracts;

namespace Solvix.Web.Tests.Services;

public sealed class CompanyBrandingTests
{
    [Theory]
    [InlineData("#ffffff", "#ffffff", "#172a3c")]
    [InlineData("#000000", "#000000", "#ffffff")]
    [InlineData("invalid", "#4f46e5", "#ffffff")]
    public void BrandingColorsAreValidatedAndReadable(string input, string expectedColor, string expectedForeground)
    {
        Assert.Equal(expectedColor, CompanyBranding.SafeColor(input));
        Assert.Equal(expectedForeground, CompanyBranding.ForegroundColor(input));
    }

    [Theory]
    [InlineData("https://cdn.example.com/logo.png", true)]
    [InlineData("http://cdn.example.com/logo.png", false)]
    [InlineData("https://user:pass@cdn.example.com/logo.png", false)]
    [InlineData("", true)]
    public void LogoAddressesRequireSecureUrls(string value, bool expected)
    {
        Assert.Equal(expected, CompanyBranding.IsSecureLogoUrl(value));
    }

    [Fact]
    public void LogoUploadsAreLimitedToSmallPngAndJpegImages()
    {
        var png = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10, 1 };
        var jpeg = new byte[] { 0xff, 0xd8, 0xff, 1 };

        Assert.True(CompanyBranding.TryEncodeLogo(png, out var pngDataUrl));
        Assert.Equal("data:image/png;base64," + Convert.ToBase64String(png), pngDataUrl);
        Assert.True(CompanyBranding.TryEncodeLogo(jpeg, out var jpegDataUrl));
        Assert.Equal("data:image/jpeg;base64," + Convert.ToBase64String(jpeg), jpegDataUrl);
        Assert.False(CompanyBranding.TryEncodeLogo(new byte[] { 1, 2, 3 }, out _));
        Assert.False(CompanyBranding.TryEncodeLogo(new byte[200_001], out _));
    }
}
