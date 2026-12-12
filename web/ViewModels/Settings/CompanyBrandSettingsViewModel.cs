using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Solvix.Web.ViewModels.Settings;

public sealed class CompanyBrandSettingsViewModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = "";

    [Required, RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Choose a six-digit hex colour.")]
    public string Color { get; set; } = "#4f46e5";

    [StringLength(2048)]
    public string? LogoUrl { get; set; }

    public IFormFile? LogoFile { get; set; }

    public bool ClearLogo { get; set; }

    [BindNever]
    public string CurrentLogoUrl { get; set; } = "";

    [BindNever]
    public bool HasCurrentLogo { get; set; }
}
