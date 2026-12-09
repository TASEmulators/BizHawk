namespace BizHawk.Client.MAUI
{
	public sealed class App : Application
	{
		protected override Window CreateWindow(IActivationState? activationState)
		{
			MainPage mainPage = new();
			Window window = new(mainPage)
			{
				Title = "MainPage \u2014 MAUI Test",
			};
			window.Created += mainPage.OnWindowCreated;
			window.Deactivated += mainPage.OnWindowFocusLost;
			window.Activated += mainPage.OnWindowFocusRegained;
			window.Destroying += mainPage.OnWindowClosing;
			return window;
		}
	}
}
