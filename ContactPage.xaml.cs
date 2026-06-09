namespace MauiProjekt;

public partial class ContactPage : ContentPage
{
	public ContactPage()
	{
		InitializeComponent();
	}

	private async void OnFaqClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//faq");
	}

	private async void OnLocationClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//location");
	}
}
