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

			MenubarViewModel viewModel = new();

			MenuBarItem fileMenu = new()
			{
				Text = "File",
			};
			fileMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.ExitCommand,
				Text = "Exit",
			});
			MenuBarItems.Add(fileMenu);

			MenuFlyoutSubItem changeLocationSubMenu = new() // hmm doesn't seem to work
			{
				Text = "Change Location",
			};
			changeLocationSubMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.ChangeLocationCommand,
				CommandParameter = "Redmond",
				Text = "Redmond, USA",
			});
			changeLocationSubMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.ChangeLocationCommand,
				CommandParameter = "London",
				Text = "London, UK",
			});
			changeLocationSubMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.ChangeLocationCommand,
				CommandParameter = "Berlin",
				Text = "Berlin, DE",
			});

			MenuBarItem locationsMenu = new()
			{
				Text = "Locations",
			};
			locationsMenu.Add(changeLocationSubMenu);
			locationsMenu.Add(new MenuFlyoutSeparator());
			locationsMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.AddLocationCommand,
				Text = "Add Location",
			});
			locationsMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.EditLocationCommand,
				Text = "Edit Location",
			});
			locationsMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.RemoveLocationCommand,
				Text = "Remove Location",
			});
			MenuBarItems.Add(locationsMenu);

			MenuFlyoutItem changeThemeMenuItem = new()
			{
				Text = "Change Theme",
			};
			changeThemeMenuItem.KeyboardAccelerators.Add(new() // hmm doesn't seem to work
			{
				Key = "S",
				Modifiers = KeyboardAcceleratorModifiers.Ctrl | KeyboardAcceleratorModifiers.Alt,
			});
			changeThemeMenuItem.Clicked += async (_, _) => await DisplayAlertAsync(
				"mewo",
				"imagine this is a settings dialog",
				"OK");

			MenuBarItem viewMenu = new()
			{
				Text = "View",
			};
			viewMenu.Add(new MenuFlyoutItem
			{
				Command = viewModel.RefreshCommand,
				Text = "Refresh",
			});
			viewMenu.Add(changeThemeMenuItem);
			MenuBarItems.Add(viewMenu);
		}

		public void OnWindowCreated(object? sender, EventArgs args) {}

		public void OnWindowFocusLost(object? sender, EventArgs args) {}

		public void OnWindowFocusRegained(object? sender, EventArgs args) {}

		public void OnWindowClosing(object? sender, EventArgs args) {}
	}
}
