namespace MauiProjekt;

public partial class SummaryPage : ContentPage
{
	private bool? isMobileLayout;

	public SummaryPage()
	{
		InitializeComponent();
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		UpdateResponsiveLayout(width);
	}

	private void UpdateResponsiveLayout(double width)
	{
		var mobile = width < 640;
		if (isMobileLayout == mobile)
		{
			return;
		}

		isMobileLayout = mobile;
		PageContainer.MaximumWidthRequest = mobile ? double.PositiveInfinity : 760;
		ContentContainer.Padding = mobile ? new Thickness(16, 16, 16, 28) : new Thickness(24, 20, 24, 32);
		HeaderGrid.Padding = mobile ? new Thickness(16, 12) : new Thickness(24, 16);
		PageTitle.FontSize = mobile ? 28 : 34;
		StepGrid.ColumnSpacing = mobile ? 5 : 8;
		SetTwoColumnGrid(ActionGrid, mobile);
	}

	private static void SetTwoColumnGrid(Grid grid, bool mobile)
	{
		grid.ColumnDefinitions = mobile
			? new ColumnDefinitionCollection { new(GridLength.Star) }
			: new ColumnDefinitionCollection { new(GridLength.Star), new(GridLength.Star) };
		grid.RowDefinitions = mobile
			? new RowDefinitionCollection { new(GridLength.Auto), new(GridLength.Auto) }
			: new RowDefinitionCollection { new(GridLength.Auto) };

		if (grid.Children.Count < 2)
		{
			return;
		}

		var second = grid.Children[1];
		grid.SetColumn(second, mobile ? 0 : 1);
		grid.SetRow(second, mobile ? 1 : 0);
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		SummaryLabel.Text = string.IsNullOrWhiteSpace(OrderState.GuestName)
			? "Noch keine Bestellung vorhanden. Bitte erfassen Sie zuerst eine Bestellung."
			: OrderState.Summary;
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//order");
	}

	private async void OnSendClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Bestellung abgeschickt", "Ihre Lieferung wurde erfasst. Vielen Dank für Ihre Bestellung bei GreekSpot.", "OK");
	}

	private async void OnMenuClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//menu");
	}
}
