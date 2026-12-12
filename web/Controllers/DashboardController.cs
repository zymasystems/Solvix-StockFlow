using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solvix.Web.Authorization;
using Solvix.Web.Contracts.Requests;
using Solvix.Web.Contracts.Responses;
using Solvix.Web.Services.Interfaces;

using Solvix.Web.Controllers.Support;
using Solvix.Web.ViewModels.Dashboard;
namespace Solvix.Web.Controllers;
[Authorize(Policy = "CompanyIdentity")]
[ServiceFilter(typeof(Solvix.Web.Connected.CompanyPageFilter))]
public sealed class DashboardController : Controller
{
    private readonly IDashboardService dashboard;
    private readonly Solvix.Web.Connected.CompanyMvcServices current;
    private readonly Solvix.Web.Connected.CompanyMvcContext company;
    private readonly IReportService reports;
    public DashboardController(IDashboardService dashboard, Solvix.Web.Connected.CompanyMvcServices current,
        Solvix.Web.Connected.CompanyMvcContext company, IReportService reports)
    {
        this.dashboard = dashboard;
        this.current = current;
        this.company = company;
        this.reports = reports;
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var profile = await current.CurrentProfileAsync();
        var data = await dashboard.GetAsync();
        var inventory = await reports.GetInventoryAsync();
        var state = company.State ?? throw new InvalidOperationException("The selected company workspace was not loaded.");
        var today = DateTime.UtcNow.Date;
        var movementByDay = state.Movements
            .Where(m => m.At.UtcDateTime.Date >= today.AddDays(-6) && m.At.UtcDateTime.Date <= today)
            .GroupBy(m => m.At.UtcDateTime.Date)
            .ToDictionary(g => g.Key, g => new
            {
                Inbound = g.Where(m => m.Kind == "Inbound").Sum(m => Math.Abs(m.Delta)),
                Outbound = g.Where(m => m.Kind == "Outbound").Sum(m => Math.Abs(m.Delta)),
                Adjustments = g.Where(m => m.Kind is "Adjustment" or "Audit").Sum(m => Math.Abs(m.Delta))
            });
        var model = new DashboardViewModel
        {
            UserDisplayName = profile.DisplayName,
            TotalProducts = data.TotalProducts,
            TotalSuppliers = data.TotalSuppliers,
            TotalUnits = data.TotalUnits,
            InventoryValue = data.InventoryValue,
            LowStockCount = data.LowStockCount,
            OutOfStockCount = data.OutOfStockCount,
            LowStockProducts = data.LowStockProducts.Select(ViewMapping.Product).ToList(),
            RecentSales = data.RecentSales.Select(ViewMapping.Sale).ToList(),
            RecentAdjustments = data.RecentAdjustments.Select(ViewMapping.Adjustment).ToList(),
            CompanyName = state.Company.Name,
            WarehouseName = state.Warehouses.FirstOrDefault(w => w.Id == company.WarehouseId)?.Name ?? "",
            Categories = inventory.Products.GroupBy(x => x.Category)
                .Select(g => new CategorySummaryViewModel
                {
                    Category = string.IsNullOrWhiteSpace(g.Key) ? "Uncategorized" : g.Key,
                    ProductCount = g.Count(),
                    StockUnits = g.Sum(x => x.Stock)
                })
                .OrderByDescending(x => x.StockUnits)
                .ToList(),
            DailyActivity = Enumerable.Range(0, 7)
                .Select(offset =>
                {
                    var date = today.AddDays(offset - 6);
                    movementByDay.TryGetValue(date, out var totals);
                    return new DailyActivityViewModel
                    {
                        Date = date,
                        InboundUnits = totals?.Inbound ?? 0,
                        OutboundUnits = totals?.Outbound ?? 0,
                        AdjustmentUnits = totals?.Adjustments ?? 0
                    };
                })
                .ToList()
        };
        model.ActivityPeak = Math.Max(1L, model.DailyActivity.Max(day => day.InboundUnits + day.OutboundUnits + day.AdjustmentUnits));
        model.HealthyStockCount = Math.Max(0, model.TotalProducts - model.LowStockCount - model.OutOfStockCount);
        model.RecentActivity = model.RecentSales.Select(sale => new RecentActivityViewModel
            {
                ProductName = sale.ProductName,
                Description = sale.Type,
                Detail = $"{sale.Quantity:N0} units · {sale.PerformedByName}",
                OccurredAt = sale.Timestamp.HasValue ? new DateTimeOffset(sale.Timestamp.Value.ToDateTime()) : null
            })
            .Concat(model.RecentAdjustments.Select(entry => new RecentActivityViewModel
            {
                ProductName = entry.ProductName,
                Description = string.IsNullOrWhiteSpace(entry.Reason) ? "Stock adjustment" : entry.Reason,
                Detail = $"{entry.Change} units · {entry.PerformedByName}",
                OccurredAt = entry.Timestamp.HasValue ? new DateTimeOffset(entry.Timestamp.Value.ToDateTime()) : null
            }))
            .OrderByDescending(item => item.OccurredAt)
            .Take(8)
            .ToList();
        return View(profile.Role=="admin"?"Admin":"Staff",model);
    }
}
