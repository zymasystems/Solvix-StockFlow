using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solvix.Contracts;
using Solvix.Web.Authorization;
using Solvix.Web.Connected;
using Solvix.Web.Services;
using Solvix.Web.ViewModels.Settings;

namespace Solvix.Web.Controllers;

[Authorize(Policy = "CompanyIdentity"), AutoValidateAntiforgeryToken]
[ServiceFilter(typeof(CompanyPageFilter))]
public sealed class SettingsController(CompanyMvcContext context, CompanyService companies, IConnectedProfiles profiles) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var workspace = await context.RequireAsync();
        return View(await CreateModelAsync(workspace));
    }

    [HttpPost, Authorize(Policy = Policies.CompanyAdmin)]
    [RequestSizeLimit(300_000)]
    public async Task<IActionResult> SaveBranding([Bind(Prefix = "Branding")] CompanyBrandSettingsViewModel model)
    {
        var workspace = await context.RequireAsync(admin: true);
        SetCurrentLogo(model, workspace.Company.LogoUrl);

        var hasUpload = model.LogoFile is { Length: > 0 };
        var hasLogoUrl = !string.IsNullOrWhiteSpace(model.LogoUrl);
        if (!CompanyBranding.IsSecureLogoUrl(model.LogoUrl))
            ModelState.AddModelError("Branding." + nameof(model.LogoUrl), "Use a secure HTTPS logo address or leave it blank.");
        if (hasUpload && hasLogoUrl)
            ModelState.AddModelError("Branding." + nameof(model.LogoFile), "Choose either a logo address or an image file, not both.");
        if (model.ClearLogo && (hasUpload || hasLogoUrl))
            ModelState.AddModelError("Branding." + nameof(model.ClearLogo), "Remove the current logo or replace it, not both.");
        if (hasUpload && model.LogoFile!.Length > 200_000)
            ModelState.AddModelError("Branding." + nameof(model.LogoFile), "Choose a PNG or JPEG image smaller than 200 KB.");
        if (!CompanyBranding.IsWorkspaceIcon(model.Icon))
            ModelState.AddModelError("Branding." + nameof(model.Icon), "Choose a supported workspace icon.");

        var uploadedLogo = "";
        if (ModelState.IsValid && hasUpload)
        {
            await using var buffer = new MemoryStream();
            await model.LogoFile!.CopyToAsync(buffer);
            if (!CompanyBranding.TryEncodeLogo(buffer.ToArray(), out uploadedLogo))
                ModelState.AddModelError("Branding." + nameof(model.LogoFile), "Choose a valid PNG or JPEG image smaller than 200 KB.");
        }

        if (!ModelState.IsValid)
            return View("Index", await CreateModelAsync(workspace, branding: model));

        var savedLogo = model.ClearLogo
            ? ""
            : uploadedLogo.Length > 0
                ? uploadedLogo
                : hasLogoUrl
                    ? model.LogoUrl!.Trim()
                    : workspace.Company.LogoUrl;

        try
        {
            await companies.ExecuteAsync(context.Uid, workspace.Company.Id, "company.brand", new Operation
            {
                Name = model.Name.Trim(),
                PhotoUrl = savedLogo,
                Color = CompanyBranding.SafeColor(model.Color),
                UiJson = UpdateBrandingUiJson(workspace.Company.UiJson, model),
                RequestId = context.FormRequestId()
            });
            TempData["Success"] = "Company branding saved.";
            return RedirectToAction(nameof(Index));
        }
        catch (ServiceException error) when (error.StatusCode is 400 or 403 or 404 or 409 or 410)
        {
            ModelState.AddModelError("", error.Message);
            return View("Index", await CreateModelAsync(workspace, branding: model));
        }
    }

    [HttpPost]
    [RequestSizeLimit(300_000)]
    public async Task<IActionResult> SaveProfile([Bind(Prefix = "Profile")] ProfileSettingsViewModel model)
    {
        var workspace = await context.RequireAsync();
        var current = await profiles.GetAsync(context.Uid);
        model.Email = current.Email;
        model.CurrentPhotoUrl = CompanyBranding.SafeLogoUrl(current.PhotoUrl);

        var hasUpload = model.PhotoFile is { Length: > 0 };
        var hasPhotoUrl = !string.IsNullOrWhiteSpace(model.PhotoUrl);
        if (!CompanyBranding.IsSecureLogoUrl(model.PhotoUrl))
            ModelState.AddModelError("Profile." + nameof(model.PhotoUrl), "Use a secure HTTPS photo address or leave it blank.");
        if (hasUpload && hasPhotoUrl)
            ModelState.AddModelError("Profile." + nameof(model.PhotoFile), "Choose either a photo address or an uploaded image, not both.");
        if (model.ClearPhoto && (hasUpload || hasPhotoUrl))
            ModelState.AddModelError("Profile." + nameof(model.ClearPhoto), "Remove the current photo or replace it, not both.");
        if (hasUpload && model.PhotoFile!.Length > 200_000)
            ModelState.AddModelError("Profile." + nameof(model.PhotoFile), "Choose a PNG or JPEG image smaller than 200 KB.");

        var uploadedPhoto = "";
        if (ModelState.IsValid && hasUpload)
        {
            await using var buffer = new MemoryStream();
            await model.PhotoFile!.CopyToAsync(buffer);
            if (!CompanyBranding.TryEncodeLogo(buffer.ToArray(), out uploadedPhoto))
                ModelState.AddModelError("Profile." + nameof(model.PhotoFile), "Choose a valid PNG or JPEG image smaller than 200 KB.");
        }

        if (!ModelState.IsValid)
            return View("Index", await CreateModelAsync(workspace, profile: model));

        var savedPhoto = model.ClearPhoto
            ? ""
            : uploadedPhoto.Length > 0
                ? uploadedPhoto
                : hasPhotoUrl
                    ? model.PhotoUrl!.Trim()
                    : CompanyBranding.SafeLogoUrl(current.PhotoUrl);

        try
        {
            await profiles.SaveAsync(context.Uid, new Operation
            {
                Name = model.Name.Trim(),
                PhotoUrl = savedPhoto
            });
            TempData["Success"] = "Profile updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (ServiceException error) when (error.StatusCode is 400 or 403 or 404 or 409 or 410)
        {
            ModelState.AddModelError("", error.Message);
            return View("Index", await CreateModelAsync(workspace, profile: model));
        }
    }

    private async Task<SettingsPageViewModel> CreateModelAsync(
        Solvix.Contracts.Workspace workspace,
        CompanyBrandSettingsViewModel? branding = null,
        ProfileSettingsViewModel? profile = null)
    {
        var currentProfile = await profiles.GetAsync(context.Uid);
        branding ??= new CompanyBrandSettingsViewModel
        {
            Name = workspace.Company.Name,
            Color = CompanyBranding.SafeColor(workspace.Company.Color),
            AccentColor = CompanyBranding.AccentColor(workspace.Company.Color, workspace.Company.UiJson),
            Tagline = CompanyBranding.WorkspaceTagline(workspace.Company.UiJson),
            Icon = CompanyBranding.WorkspaceIcon(workspace.Company.UiJson)
        };
        SetCurrentLogo(branding, workspace.Company.LogoUrl);

        profile ??= new ProfileSettingsViewModel
        {
            Name = string.IsNullOrWhiteSpace(currentProfile.FullName) ? currentProfile.Email : currentProfile.FullName
        };
        profile.Email = currentProfile.Email;
        profile.CurrentPhotoUrl = CompanyBranding.SafeLogoUrl(currentProfile.PhotoUrl);

        return new SettingsPageViewModel
        {
            Branding = branding,
            Profile = profile,
            CanManageCompany = workspace.Permission.Role == "admin",
            MobileServerUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}".TrimEnd('/')
        };
    }

    private static void SetCurrentLogo(CompanyBrandSettingsViewModel model, string? logoUrl)
    {
        model.CurrentLogoUrl = CompanyBranding.SafeLogoUrl(logoUrl);
        model.HasCurrentLogo = !string.IsNullOrWhiteSpace(logoUrl);
    }

    private static string UpdateBrandingUiJson(string? existingJson, CompanyBrandSettingsViewModel model)
    {
        var details = JsonNode.Parse(string.IsNullOrWhiteSpace(existingJson) ? "{}" : existingJson) as JsonObject
            ?? throw new ServiceException(400, "The company branding details could not be updated.");
        details["accentColor"] = CompanyBranding.SafeAccentColor(model.Color, model.AccentColor);
        details["tagline"] = model.Tagline.Trim();
        details["icon"] = CompanyBranding.SafeWorkspaceIcon(model.Icon);
        return details.ToJsonString();
    }
}
