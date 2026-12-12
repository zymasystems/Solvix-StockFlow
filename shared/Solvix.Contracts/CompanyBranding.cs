using System.Text.RegularExpressions;

namespace Solvix.Contracts;

public static class CompanyBranding
{
    private const string DefaultColor = "#4f46e5";
    private const int MaximumLogoBytes = 200_000;
    private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public static string SafeColor(string? value)
    {
        if (value is not { Length: 7 } || value[0] != '#')
            return DefaultColor;
        for (var index = 1; index < value.Length; index++)
            if (!Uri.IsHexDigit(value[index]))
                return DefaultColor;
        return value;
    }

    public static string ForegroundColor(string? value)
    {
        var color = SafeColor(value);
        var red = Convert.ToInt32(color.Substring(1, 2), 16) / 255d;
        var green = Convert.ToInt32(color.Substring(3, 2), 16) / 255d;
        var blue = Convert.ToInt32(color.Substring(5, 2), 16) / 255d;
        var luminance = 0.2126 * Linearize(red) + 0.7152 * Linearize(green) + 0.0722 * Linearize(blue);
        return luminance > 0.179 ? "#172a3c" : "#ffffff";
    }

    public static string AccentColor(string? value)
    {
        var color = SafeColor(value);
        var red = Convert.ToInt32(color.Substring(1, 2), 16) / 255d;
        var green = Convert.ToInt32(color.Substring(3, 2), 16) / 255d;
        var blue = Convert.ToInt32(color.Substring(5, 2), 16) / 255d;
        var luminance = 0.2126 * Linearize(red) + 0.7152 * Linearize(green) + 0.0722 * Linearize(blue);
        return luminance > 0.179 ? "#172a3c" : color;
    }

    public static string SafeLogoUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 2_800_000)
            return "";
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo))
            return value;
        if (value.StartsWith("data:image/png;base64,", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("data:image/jpeg;base64,", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("data:image/webp;base64,", StringComparison.OrdinalIgnoreCase))
        {
            var comma = value.IndexOf(',');
            if (comma >= 0 && Regex.IsMatch(value[(comma + 1)..], @"\A[A-Za-z0-9+/]*={0,2}\z"))
                return value;
        }
        return "";
    }

    public static bool IsSecureLogoUrl(string? value) =>
        string.IsNullOrWhiteSpace(value) ||
        (value.Length <= 2048 && Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
         uri.Scheme == Uri.UriSchemeHttps && !string.IsNullOrEmpty(uri.Host) &&
         string.IsNullOrEmpty(uri.UserInfo));

    public static bool TryEncodeLogo(ReadOnlySpan<byte> image, out string dataUrl)
    {
        dataUrl = "";
        if (image.Length is 0 or > MaximumLogoBytes)
            return false;

        string mediaType;
        if (image.StartsWith(PngSignature))
            mediaType = "image/png";
        else if (image.Length >= 3 && image[0] == 0xff && image[1] == 0xd8 && image[2] == 0xff)
            mediaType = "image/jpeg";
        else
            return false;

        dataUrl = $"data:{mediaType};base64,{Convert.ToBase64String(image)}";
        return true;
    }

    private static double Linearize(double component) =>
        component <= 0.04045 ? component / 12.92 : Math.Pow((component + 0.055) / 1.055, 2.4);
}
