namespace BizHawk.Client.MAUI
{
	public sealed class MainPage : ContentPage
	{
		private int _count = 0;

		public MainPage()
		{
			Label label = new()
			{
				FontSize = 32,
				HorizontalOptions = LayoutOptions.Center,
				Text = "Hello, MAUI on Linux!",
			};

			Label countLabel = new()
			{
				FontSize = 18,
				HorizontalOptions = LayoutOptions.Center,
				Text = "Click count: 0",
			};

			Button button = new()
			{
				HorizontalOptions = LayoutOptions.Center,
				Text = "Click me",
			};
			button.Clicked += (_, _) =>
			{
				_count++;
				countLabel.Text = $"Click count: {_count}";
			};

			Content = new VerticalStackLayout
			{
				Children = {
					label,
					button,
					countLabel,
				},
				Padding = 30,
				Spacing = 25,
				VerticalOptions = LayoutOptions.Center,
			};
		}

		public void OnWindowCreated(object? sender, EventArgs args) {}

		public void OnWindowFocusLost(object? sender, EventArgs args) {}

		public void OnWindowFocusRegained(object? sender, EventArgs args) {}

		public void OnWindowClosing(object? sender, EventArgs args) {}
	}
}
