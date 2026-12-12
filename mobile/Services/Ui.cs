using Solvix.Sims.Models;

namespace Solvix.Sims.Services;

/// <summary>Small helpers that map data to the Stitch design's Tailwind classes.</summary>
public static class Ui
{
	public static string SafeBrandColor(string? color)
	{
		if (color is null || color.Length != 7 || color[0] != '#')
			return "#4f46e5";
		for (var i = 1; i < color.Length; i++)
			if (!Uri.IsHexDigit(color[i]))
				return "#4f46e5";
		return color;
	}

	public static string BrandForegroundColor(string? color)
	{
		var safeColor = SafeBrandColor(color);
		var red = Convert.ToInt32(safeColor.Substring(1, 2), 16) / 255d;
		var green = Convert.ToInt32(safeColor.Substring(3, 2), 16) / 255d;
		var blue = Convert.ToInt32(safeColor.Substring(5, 2), 16) / 255d;
		var luminance = 0.2126 * Linearize(red) + 0.7152 * Linearize(green) + 0.0722 * Linearize(blue);
		return luminance > 0.179 ? "#172a3c" : "#ffffff";
	}

	private static double Linearize(double component) =>
		component <= 0.04045 ? component / 12.92 : Math.Pow((component + 0.055) / 1.055, 2.4);

	public static string StatusLabel(StockStatus s) => s switch
	{
		StockStatus.OutOfStock => "Out of Stock",
		StockStatus.Low => "Low Stock",
		_ => "Optimal"
	};

	public static string StatusBadge(StockStatus s) => s switch
	{
		StockStatus.OutOfStock => "bg-[#fee2e2] text-[#b91c1c]",
		StockStatus.Low => "bg-[#fef3c7] text-[#b45309]",
		_ => "bg-[#ecfdf5] text-[#047857]"
	};

	public static string StatusDot(StockStatus s) => s switch
	{
		StockStatus.OutOfStock => "bg-[#ef4444]",
		StockStatus.Low => "bg-[#f59e0b]",
		_ => "bg-[#10b981]"
	};

	public static string Money(decimal v) => v.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-ZA")); // en-ZA => Rand (R) currency symbol
}
