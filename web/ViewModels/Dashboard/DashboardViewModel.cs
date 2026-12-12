using Solvix.Web.Models;

namespace Solvix.Web.ViewModels.Dashboard;

public class DashboardViewModel
{
    public string UserDisplayName { get; set; } = string.Empty;

    public int TotalProducts { get; set; }

    public int TotalSuppliers { get; set; }

    public long TotalUnits { get; set; }

    public decimal InventoryValue { get; set; }

    public int LowStockCount { get; set; }

    public int OutOfStockCount { get; set; }

    public int HealthyStockCount { get; set; }

    public long ActivityPeak { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string WarehouseName { get; set; } = string.Empty;

    public List<Product> LowStockProducts { get; set; } = new();

    public List<Sale> RecentSales { get; set; } = new();

    public List<StockAdjustment> RecentAdjustments { get; set; } = new();

    public List<CategorySummaryViewModel> Categories { get; set; } = new();

    public List<DailyActivityViewModel> DailyActivity { get; set; } = new();

    public List<RecentActivityViewModel> RecentActivity { get; set; } = new();
}

public sealed class DailyActivityViewModel
{
    public DateTime Date { get; set; }
    public long InboundUnits { get; set; }
    public long OutboundUnits { get; set; }
    public long AdjustmentUnits { get; set; }
}

public sealed class RecentActivityViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public DateTimeOffset? OccurredAt { get; set; }
}