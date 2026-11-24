using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace ApexFit.WinUI;

// Classe WinUI usada como entrada do aplicativo no Windows.
// O compilador XAML gera o Main() associado a App.xaml.
public partial class App : MauiWinUIApplication
{
    public App()
    {
        InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => global::ApexFit.MauiProgram.CreateMauiApp();
}
