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
}
