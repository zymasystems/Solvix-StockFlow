using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solvix.Contracts;

namespace Solvix.Web.Controllers;
[Authorize(Policy = "CompanyIdentity")]
public sealed class WorkspaceController(Solvix.Web.Connected.CompanyMvcContext company) : Controller
{
    [HttpGet("Workspace"), HttpGet("Dispatch"), HttpGet("Dispatch/Approvals"), HttpGet("Transfers"), HttpGet("Warehouses"), HttpGet("Employees")]
    public async Task<IActionResult> Index()
    {
        var state = await company.LoadAsync();
        ViewData["CompanyContextId"] = state?.Company.Id;
        ViewData["WarehouseContextId"] = company.WarehouseId;
        ViewData["CurrentCompany"] = state?.Company;
        ViewData["CurrentWarehouseName"] = state?.Warehouses.FirstOrDefault(w => w.Id == company.WarehouseId)?.Name ?? "";
        ViewData["BrandColor"] = CompanyBranding.SafeColor(state?.Company.Color);
        ViewData["BrandForeground"] = CompanyBranding.ForegroundColor(state?.Company.Color);
        ViewData["BrandAccent"] = CompanyBranding.AccentColor(state?.Company.Color, state?.Company.UiJson);
        var requestedSection = Request.Query["section"].ToString().ToLowerInvariant();
        ViewData["Section"] = requestedSection switch
        {
            "inventory" => "Inventory",
            "receiving" => "Receiving",
            "dispatch" => "Dispatch",
            "transfers" => "Transfers",
            "audits" => "Audits",
            "movements" => "Movements",
            "operations" => "Operations",
            _ => Request.Path.Value?.Trim('/').Split('/')[0].ToLowerInvariant() switch
            {
                "receiving" => "Receiving",
                "dispatch" or "sales" => "Dispatch",
                "transfers" => "Transfers",
                "audits" => "Audits",
                "reports" => "Movements",
                "warehouses" or "employees" or "suppliers" or "users" => "Operations",
                _ => "Inventory"
            }
        };
        return View();
    }
}
