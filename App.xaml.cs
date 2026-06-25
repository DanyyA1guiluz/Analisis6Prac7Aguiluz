using Microsoft.Extensions.DependencyInjection;

namespace Analisis6Prac7Aguiluz;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}