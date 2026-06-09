namespace MauiProjekt;

public partial class OrderPage : ContentPage
{
	private bool? isMobileLayout;

	public OrderPage()
	{
		InitializeComponent();
		DishPicker.ItemsSource = DishRepository.GetDishes().Select(d => d.Name).ToList();
		PickupDatePicker.MinimumDate = DateTime.Today;
		PickupDatePicker.Date = DateTime.Today;
		PickupTimePicker.Time = new TimeSpan(18, 0, 0);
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

		SetTwoColumnGrid(NameGrid, mobile);
		SetTwoColumnGrid(AddressGrid, mobile);
		SetTwoColumnGrid(DeliveryTimeGrid, mobile);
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

	private void OnQuantityChanged(object? sender, ValueChangedEventArgs e)
	{
		var quantity = (int)e.NewValue;
		QuantityLabel.Text = quantity == 1 ? "1 Portion" : $"{quantity} Portionen";
	}

	private void OnTipChanged(object? sender, ValueChangedEventArgs e)
	{
		TipLabel.Text = $"{Math.Round(e.NewValue):0}%";
	}

	private async void OnCancelClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//menu");
	}

	private async void OnSubmitClicked(object sender, EventArgs e)
	{
		if (!ValidateForm())
		{
			await DisplayAlert("Eingabe prüfen", "Bitte korrigieren Sie die markierten Felder.", "OK");
			return;
		}

		OrderState.GuestName = NameEntry.Text!.Trim();
		OrderState.LastName = LastNameEntry.Text!.Trim();
		OrderState.Email = EmailEntry.Text!.Trim();
		OrderState.Phone = PhoneEntry.Text!.Trim();
		OrderState.Street = StreetEntry.Text!.Trim();
		OrderState.Zip = ZipEntry.Text!.Trim();
		OrderState.City = CityEntry.Text!.Trim();
		OrderState.DeliveryNote = DeliveryNoteEntry.Text?.Trim() ?? string.Empty;
		OrderState.Dish = DishPicker.SelectedItem!.ToString()!;
		OrderState.Quantity = (int)QuantityStepper.Value;
		OrderState.PickupDate = PickupDatePicker.Date;
		OrderState.PickupTime = PickupTimePicker.Time;
		OrderState.OrderType = "Lieferung";
		OrderState.NeedsAllergyHelp = AllergySwitch.IsToggled;
		OrderState.TipPercent = Math.Round(TipSlider.Value);

		await Shell.Current.GoToAsync("//summary");
	}

	private bool ValidateForm()
	{
		var valid = true;
		valid &= SetError(NameError, string.IsNullOrWhiteSpace(NameEntry.Text) || NameEntry.Text.Trim().Length < 2, "Bitte geben Sie Ihren Vornamen ein.");
		valid &= SetError(LastNameError, string.IsNullOrWhiteSpace(LastNameEntry.Text) || !LastNameEntry.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-'), "Bitte verwenden Sie nur Buchstaben.");
		valid &= SetError(EmailError, string.IsNullOrWhiteSpace(EmailEntry.Text) || !EmailEntry.Text.Contains('@') || !EmailEntry.Text.Contains('.'), "Bitte geben Sie eine gültige E-Mail-Adresse ein.");
		valid &= SetError(PhoneError, string.IsNullOrWhiteSpace(PhoneEntry.Text) || PhoneEntry.Text.Count(char.IsDigit) < 9, "Bitte geben Sie eine gültige Telefonnummer ein.");
		valid &= SetError(StreetError, string.IsNullOrWhiteSpace(StreetEntry.Text) || !StreetEntry.Text.Any(char.IsDigit), "Bitte geben Sie Strasse und Hausnummer ein.");
		valid &= SetError(ZipError, string.IsNullOrWhiteSpace(ZipEntry.Text) || ZipEntry.Text.Count(char.IsDigit) != 4, "Bitte geben Sie eine gültige PLZ ein.");
		valid &= SetError(CityError, string.IsNullOrWhiteSpace(CityEntry.Text) || CityEntry.Text.Trim().Length < 2, "Bitte geben Sie einen Ort ein.");
		valid &= SetError(DishError, DishPicker.SelectedItem is null, "Bitte wählen Sie ein Gericht aus.");
		valid &= SetError(ConfirmError, !ConfirmCheckBox.IsChecked, "Bitte bestätigen Sie die Angaben.");
		return valid;
	}

	private static bool SetError(Label label, bool showError, string message)
	{
		label.Text = message;
		label.IsVisible = showError;
		return !showError;
	}
}
