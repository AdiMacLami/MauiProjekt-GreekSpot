namespace MauiProjekt;

public partial class LocationPage : ContentPage
{
	public LocationPage()
	{
		InitializeComponent();
	}

	private async void OnMenuClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//menu");
	}
}
