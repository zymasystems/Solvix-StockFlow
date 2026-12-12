using Microsoft.Maui.Storage;

namespace Solvix.Sims.Services;

public sealed class BackendServerSettings
{
    private const string PreferenceKey = "solvix.api.base-url";
    private readonly Func<CancellationToken, Task<Uri>> loadDefault;

    public BackendServerSettings(Func<CancellationToken, Task<Uri>> loadDefault)
    {
        this.loadDefault = loadDefault;
    }

    public async Task<Uri> GetBaseAddressAsync(CancellationToken cancellationToken = default)
    {
        var savedAddress = Preferences.Default.Get(PreferenceKey, string.Empty);
        return string.IsNullOrWhiteSpace(savedAddress)
            ? await loadDefault(cancellationToken)
            : ApiSettings.ParseBaseAddress(savedAddress);
    }

    public Uri Save(string address)
    {
        var parsedAddress = ApiSettings.ParseBaseAddress(address);
        Preferences.Default.Set(PreferenceKey, parsedAddress.AbsoluteUri);
        return parsedAddress;
    }
}
