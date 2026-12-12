using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solvix.Contracts;
using Solvix.Web.Connected;
using Solvix.Web.Services;
using Solvix.Web.ViewModels.Settings;

namespace Solvix.Web.Controllers;

[Authorize(Policy = "CompanyAdmin"), AutoValidateAntiforgeryToken]
[ServiceFilter(typeof(CompanyPageFilter))]
public sealed class SettingsController(CompanyMvcContext context, CompanyService companies) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var workspace = await context.RequireAsync(admin: true);
        return View(CreateModel(workspace));
    }

    [HttpPost]
    [RequestSizeLimit(300_000)]
    public async Task<IActionResult> SaveBranding(CompanyBrandSettingsViewModel model)
    {
        var workspace = await context.RequireAsync(admin: true);
        SetCurrentLogo(model, workspace.Company.LogoUrl);

        var hasUpload = model.LogoFile is { Length: > 0 };
        var hasLogoUrl = !string.IsNullOrWhiteSpace(model.LogoUrl);
        if (!CompanyBranding.IsSecureLogoUrl(model.LogoUrl))
            ModelState.AddModelError(nameof(model.LogoUrl), "Use a secure HTTPS logo address or leave it blank.");
        if (hasUpload && hasLogoUrl)
            ModelState.AddModelError(nameof(model.LogoFile), "Choose either a logo address or an image file, not both.");
        if (model.ClearLogo && (hasUpload || hasLogoUrl))
            ModelState.AddModelError(nameof(model.ClearLogo), "Remove the current logo or replace it, not both.");
        if (hasUpload && model.LogoFile!.Length > 200_000)
            ModelState.AddModelError(nameof(model.LogoFile), "Choose a PNG or JPEG image smaller than 200 KB.");

        var uploadedLogo = "";
        if (ModelState.IsValid && hasUpload)
        {
            await using var buffer = new MemoryStream();
            await model.LogoFile!.CopyToAsync(buffer);
            if (!CompanyBranding.TryEncodeLogo(buffer.ToArray(), out uploadedLogo))
                ModelState.AddModelError(nameof(model.LogoFile), "Choose a valid PNG or JPEG image smaller than 200 KB.");
        }

        if (!ModelState.IsValid)
            return View("Index", model);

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
                UiJson = workspace.Company.UiJson,
                RequestId = context.FormRequestId()
            });
            TempData["Success"] = "Company branding saved.";
            return RedirectToAction(nameof(Index));
        }
        catch (ServiceException error) when (error.StatusCode is 400 or 403 or 404 or 409 or 410)
        {
            ModelState.AddModelError("", error.Message);
            return View("Index", model);
        }
    }

    private static CompanyBrandSettingsViewModel CreateModel(Solvix.Contracts.Workspace workspace)
    {
        var model = new CompanyBrandSettingsViewModel
        {
            Name = workspace.Company.Name,
            Color = CompanyBranding.SafeColor(workspace.Company.Color)
        };
        SetCurrentLogo(model, workspace.Company.LogoUrl);
        return model;
    }

    private static void SetCurrentLogo(CompanyBrandSettingsViewModel model, string? logoUrl)
    {
        model.CurrentLogoUrl = CompanyBranding.SafeLogoUrl(logoUrl);
        model.HasCurrentLogo = !string.IsNullOrWhiteSpace(logoUrl);
    }
}
