using System.Text.Json;

namespace Solvix.Sims.Services;

/// <summary>Reads packaged settings asynchronously when a backend call is needed.</summary>
public static class ApiSettings
{
    public static async Task<Uri> LoadAsync(Stream stream, CancellationToken ct = default)
    {
        const string message = "Set Solvix.Api.BaseUrl in mobile/appsettings.json to your reachable HTTPS backend URL, then rebuild the app.";
        try
        {
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("Solvix", out var solvix) || solvix.ValueKind != JsonValueKind.Object ||
                !solvix.TryGetProperty("Api", out var api) || api.ValueKind != JsonValueKind.Object ||
                !api.TryGetProperty("BaseUrl", out var value) || value.ValueKind != JsonValueKind.String)
                throw new ApiException(message);
            try
            {
                return ParseBaseAddress(value.GetString());
            }
            catch (ApiException)
            {
                throw new ApiException(message);
            }
        }
        catch (JsonException)
        {
            throw new ApiException("mobile/appsettings.json is not valid JSON. Correct it and rebuild the app.");
        }
    }

    public static Uri ParseBaseAddress(string? address)
    {
        const string message = "Enter a valid HTTPS server address, such as https://inventory.example.com.";
        var value = address?.Trim();
        if (string.IsNullOrWhiteSpace(value) || value.Length > 2048)
            throw new ApiException(message);
        if (!value.Contains("://", StringComparison.Ordinal))
            value = "https://" + value;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
            !string.IsNullOrEmpty(uri.Fragment) ||
            uri.Host.Contains("YOUR_API_HOST", StringComparison.OrdinalIgnoreCase))
            throw new ApiException(message);
        return new Uri(uri.AbsoluteUri.TrimEnd('/') + "/");
    }
}
