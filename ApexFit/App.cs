using ApexFit.Pages;
using ApexFit.Services;

namespace ApexFit;

public sealed class App : Application
{
    private readonly Page _root;

    public App(AcademiaDatabase database)
    {
        UserAppTheme = AppTheme.Dark;
        _root = new MainFlyoutPage(database);
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new(_root);
}
