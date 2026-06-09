namespace MauiProjekt;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(SummaryPage), typeof(SummaryPage));
	}
}
