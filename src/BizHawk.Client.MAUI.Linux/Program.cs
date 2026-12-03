using Microsoft.Maui.Hosting;
using Microsoft.Maui.Platforms.Linux.Gtk4.Essentials.Hosting;
using Microsoft.Maui.Platforms.Linux.Gtk4.Hosting;
using Microsoft.Maui.Platforms.Linux.Gtk4.Platform;

namespace BizHawk.Client.MAUI
{
	public sealed class Program : GtkMauiApplication
	{
		public static void Main(string[] args)
		{
			Program app = new();
			app.Run(args);
		}

		protected override MauiApp CreateMauiApp()
			=> MauiApp.CreateBuilder()
				.UseMauiAppLinuxGtk4<App>()
				.AddLinuxGtk4Essentials()
				.Build();
	}
}
