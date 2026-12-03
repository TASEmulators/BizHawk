namespace BizHawk.Client.MAUI
{
	public sealed class App : Application
	{
		protected override Window CreateWindow(IActivationState? activationState)
			=> new Window(new MainPage())
			{
				Title = "MainPage \u2014 MAUI Test",
			};
	}
}
