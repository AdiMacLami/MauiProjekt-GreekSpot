namespace MauiProjekt;

public partial class InfoPage : ContentPage
{
	public InfoPage()
	{
		InitializeComponent();
	}

	private async void OnContactClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//contact");
	}
}
