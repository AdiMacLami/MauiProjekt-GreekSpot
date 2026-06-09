namespace MauiProjekt;

public sealed class MenuDish
{
	public string Category { get; init; } = string.Empty;
	public string Name { get; init; } = string.Empty;
	public string Description { get; init; } = string.Empty;
	public string Details { get; init; } = string.Empty;
	public decimal Price { get; init; }
	public string Image { get; init; } = "greekspot_logo.svg";
	public string PriceText => $"CHF {Price:0.00}";
}
