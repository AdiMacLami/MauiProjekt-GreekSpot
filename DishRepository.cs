namespace MauiProjekt;

public static class DishRepository
{
	public static List<MenuDish> GetDishes() =>
	[
		new() { Category = "Vorspeisen", Name = "Tzatziki mit Pita", Description = "Joghurt, Gurke, Knoblauch und warmes Pita-Brot.", Details = "Vegetarisch | Allergene: Milch, Gluten", Price = 8.50m, Image = "dish_starter.png" },
		new() { Category = "Vorspeisen", Name = "Dolmades", Description = "Gefüllte Weinblätter mit Reis, Zitrone und frischen Kräutern.", Details = "Vegan | Allergene: keine Hauptallergene", Price = 9.00m, Image = "dish_starter.png" },
		new() { Category = "Hauptgerichte", Name = "Gyros Teller", Description = "Poulet-Gyros mit Pommes, Salat und Tzatziki.", Details = "Allergene: Milch, Gluten", Price = 23.50m, Image = "dish_main.png" },
		new() { Category = "Hauptgerichte", Name = "Moussaka", Description = "Auberginen, Kartoffeln, Hackfleisch und cremige Béchamel-Sauce.", Details = "Allergene: Milch, Ei", Price = 24.00m, Image = "dish_main.png" },
		new() { Category = "Hauptgerichte", Name = "Souvlaki Vegi", Description = "Grillgemüse-Spiess mit Reis, Salat und Zitronen-Dressing.", Details = "Vegetarisch | Allergene: keine Hauptallergene", Price = 21.50m, Image = "dish_main.png" },
		new() { Category = "Desserts", Name = "Baklava", Description = "Süsses Gebäck mit Nüssen, Honig und Zimt.", Details = "Allergene: Nüsse, Gluten", Price = 7.50m, Image = "dish_dessert.png" },
		new() { Category = "Desserts", Name = "Griechischer Joghurt", Description = "Cremiger Joghurt mit Honig und Walnüssen.", Details = "Vegetarisch | Allergene: Milch, Nüsse", Price = 6.50m, Image = "dish_dessert.png" },
		new() { Category = "Getränke", Name = "Hausgemachte Limonade", Description = "Zitrone, Minze und stilles Wasser.", Details = "Alkoholfrei", Price = 5.00m, Image = "dish_drink.png" },
		new() { Category = "Getränke", Name = "Griechischer Kaffee", Description = "Traditionell gekocht, intensiv und aromatisch.", Details = "Koffeinhaltig", Price = 4.50m, Image = "dish_drink.png" }
	];
}
