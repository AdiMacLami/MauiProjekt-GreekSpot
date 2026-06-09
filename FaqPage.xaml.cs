namespace MauiProjekt;

public partial class FaqPage : ContentPage
{
	public FaqPage()
	{
		InitializeComponent();
	}

	private void OnToggleQuestion1(object sender, EventArgs e) => Answer1.IsVisible = !Answer1.IsVisible;
	private void OnToggleQuestion2(object sender, EventArgs e) => Answer2.IsVisible = !Answer2.IsVisible;
	private void OnToggleQuestion3(object sender, EventArgs e) => Answer3.IsVisible = !Answer3.IsVisible;
	private void OnToggleQuestion4(object sender, EventArgs e) => Answer4.IsVisible = !Answer4.IsVisible;
}
