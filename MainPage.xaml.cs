namespace MauiProjekt;

public partial class MainPage : ContentPage
{
	private readonly List<MenuDish> allDishes = DishRepository.GetDishes();
	private bool? isMobileLayout;
	private int menuSpan;

	public MainPage()
	{
		InitializeComponent();
		CategoryPicker.ItemsSource = new List<string> { "Alle", "Vorspeisen", "Hauptgerichte", "Desserts", "Getränke" };
		CategoryPicker.SelectedIndex = 0;
		ApplyFilter();
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		UpdateResponsiveLayout(width);
	}

	private void UpdateResponsiveLayout(double width)
	{
		var mobile = width < 640;
		var desiredSpan = width >= 900 ? 2 : 1;
		if (isMobileLayout == mobile && menuSpan == desiredSpan)
		{
			return;
		}

		isMobileLayout = mobile;
		menuSpan = desiredSpan;
		PageContainer.MaximumWidthRequest = mobile ? double.PositiveInfinity : 980;
		ContentContainer.Padding = mobile ? new Thickness(16, 14, 16, 24) : new Thickness(24, 20, 24, 32);
		HeaderGrid.Padding = mobile ? new Thickness(16, 12) : new Thickness(24, 16);
		PageTitle.FontSize = mobile ? 28 : 34;
		MenuItemsLayout.Span = desiredSpan;

		FilterGrid.ColumnDefinitions = mobile
			? new ColumnDefinitionCollection { new(GridLength.Star) }
			: new ColumnDefinitionCollection { new(GridLength.Star), new(GridLength.Star) };
		FilterGrid.RowDefinitions = mobile
			? new RowDefinitionCollection { new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Auto) }
			: new RowDefinitionCollection { new(GridLength.Auto), new(GridLength.Auto) };

		FilterGrid.SetColumn(CategoryPicker, mobile ? 0 : 1);
		FilterGrid.SetRow(CategoryPicker, mobile ? 1 : 0);
		var hint = FilterGrid.Children.OfType<Label>().First();
		FilterGrid.SetColumn(hint, 0);
		FilterGrid.SetRow(hint, mobile ? 2 : 1);
		FilterGrid.SetColumnSpan(hint, mobile ? 1 : 2);
	}

	private void OnFilterChanged(object? sender, EventArgs e)
	{
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		var search = SearchEntry.Text?.Trim().ToLowerInvariant() ?? string.Empty;
		var category = CategoryPicker.SelectedItem?.ToString() ?? "Alle";

		MenuCollection.ItemsSource = allDishes
			.Where(d => (category == "Alle" || d.Category == category)
				&& (string.IsNullOrWhiteSpace(search)
					|| d.Name.ToLowerInvariant().Contains(search)
					|| d.Description.ToLowerInvariant().Contains(search)))
			.ToList();
	}

	private async void OnOrderClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//order");
	}
}
