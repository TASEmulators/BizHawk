using System.ComponentModel;
using System.Windows.Input;

namespace BizHawk.Client.MAUI
{
	public sealed class MenubarViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged = null;

		public ICommand ExitCommand = new Command(() => Environment.Exit(exitCode: 0));

		public ICommand ChangeLocationCommand = new Command(() => {});

		public ICommand AddLocationCommand = new Command(() => {});

		public ICommand EditLocationCommand = new Command(() => {});

		public ICommand RemoveLocationCommand = new Command(() => {});

		public ICommand RefreshCommand = new Command(() => {});

		public ICommand ChangeThemeCommand = new Command(() => {});
	}
}
