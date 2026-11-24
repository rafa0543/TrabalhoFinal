using CommunityToolkit.Maui;
using ApexFit.Services;

namespace ApexFit;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
               .UseMauiCommunityToolkit();

        builder.Services.AddSingleton<AcademiaDatabase>();

        // Logging.AddDebug() removido: não é necessário para a execução
        // e exigia um pacote NuGet que não estava referenciado.
        return builder.Build();
    }
}
