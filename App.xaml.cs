namespace EmpaqueRosasApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		UserAppTheme = AppTheme.Light;
	}

	protected override Window CreateWindow(IActivationState activationState)
	{
		return new Window(new NavigationPage(new CajasPage())
		{
			BarBackgroundColor = Color.FromArgb("#F7B8C8"),
			BarTextColor = Color.FromArgb("#6B3A4A")
		});
	}
}
