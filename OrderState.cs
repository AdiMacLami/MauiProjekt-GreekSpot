namespace MauiProjekt;

public static class OrderState
{
	public static string GuestName { get; set; } = string.Empty;
	public static string LastName { get; set; } = string.Empty;
	public static string Email { get; set; } = string.Empty;
	public static string Phone { get; set; } = string.Empty;
	public static string Street { get; set; } = string.Empty;
	public static string Zip { get; set; } = string.Empty;
	public static string City { get; set; } = string.Empty;
	public static string DeliveryNote { get; set; } = string.Empty;
	public static string Dish { get; set; } = string.Empty;
	public static int Quantity { get; set; } = 1;
	public static DateTime PickupDate { get; set; } = DateTime.Today;
	public static TimeSpan PickupTime { get; set; } = new(18, 0, 0);
	public static string OrderType { get; set; } = "Im Restaurant";
	public static bool NeedsAllergyHelp { get; set; }
	public static double TipPercent { get; set; }

	public static string Summary =>
		$"Persönliche Daten\nVorname: {GuestName}\nNachname: {LastName}\nE-Mail: {Email}\nTelefon: {Phone}\n\nLieferadresse\nStrasse & Hausnummer: {Street}\nPLZ: {Zip}\nOrt: {City}\n\nBestellung\nGericht: {Quantity}x {Dish}\nLieferzeit: {PickupDate:dd.MM.yyyy} um {PickupTime:hh\\:mm}\nHinweis: {(string.IsNullOrWhiteSpace(DeliveryNote) ? "Kein Hinweis" : DeliveryNote)}\nAllergie-Hinweis: {(NeedsAllergyHelp ? "Ja" : "Nein")}\nTrinkgeld: {TipPercent:0}%";
}
