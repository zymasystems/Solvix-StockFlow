using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Solvix.Web.ViewModels.Settings;

public sealed class CompanyBrandSettingsViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = "";

    [Required, RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Choose a six-digit hex colour.")]
    public string Color { get; set; } = "#4f46e5";

    [Required, RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Choose a six-digit hex colour.")]
    public string AccentColor { get; set; } = "#172a3c";

    [StringLength(80)]
    public string Tagline { get; set; } = "";

    [Required]
    public string Icon { get; set; } = "inventory_2";

    [StringLength(2048)]
    public string? LogoUrl { get; set; }

    public IFormFile? LogoFile { get; set; }

    public bool ClearLogo { get; set; }

    [BindNever]
    public string CurrentLogoUrl { get; set; } = "";

    [BindNever]
    public bool HasCurrentLogo { get; set; }
}

public sealed class ProfileSettingsViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = "";

    [StringLength(2048)]
    public string? PhotoUrl { get; set; }

    public IFormFile? PhotoFile { get; set; }

    public bool ClearPhoto { get; set; }

    [BindNever]
    public string Email { get; set; } = "";

    [BindNever]
    public string CurrentPhotoUrl { get; set; } = "";
}

public sealed class SettingsPageViewModel
{
    public CompanyBrandSettingsViewModel Branding { get; set; } = new();
    public ProfileSettingsViewModel Profile { get; set; } = new();
    public bool CanManageCompany { get; set; }
    public string MobileServerUrl { get; set; } = "";
}
