using ApexFit.Services;

namespace ApexFit.Pages;

/// <summary>
/// FlyoutPage raiz; Detail é um TabbedPage cujas abas usam NavigationPage.
/// Os formulários são ContentPage apresentados via PushModalAsync.
/// </summary>
public sealed class MainFlyoutPage : FlyoutPage
{
    private readonly AcademiaDatabase _db;
    private readonly TabbedPage _tabs;

    public MainFlyoutPage(AcademiaDatabase db)
    {
        _db = db;
        FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
        BackgroundColor = UI.Fundo;

        _tabs = new TabbedPage
        {
            BarBackgroundColor = UI.Painel,
            BarTextColor = UI.Texto,
            SelectedTabColor = UI.Destaque,
            UnselectedTabColor = UI.Muted
        };
        _tabs.Children.Add(CriarNavegacao(new InicioPage(db, SelecionarAba, AbrirMenu), "Início"));
        _tabs.Children.Add(CriarNavegacao(new AlunosPage(db), "Alunos"));
        _tabs.Children.Add(CriarNavegacao(new TreinosPage(db), "Treinos"));
        _tabs.Children.Add(CriarNavegacao(new ExerciciosPage(db), "Exercícios"));
        Detail = _tabs;

        var menu = UI.Corpo();
        menu.BackgroundColor = UI.Fundo;
        menu.Children.Add(UI.Titulo("APEXFIT"));
        menu.Children.Add(UI.Subtitulo("GESTÃO DE ACADEMIA  •  MENU"));
        menu.Children.Add(new BoxView { HeightRequest = 1, Color = UI.Borda, Margin = new Thickness(0, 14) });

        AdicionarItem(menu, "⌂  Visão geral", () => SelecionarAba(0));
        AdicionarItem(menu, "◉  Alunos", () => SelecionarAba(1));
        AdicionarItem(menu, "▤  Treinos", () => SelecionarAba(2));
        AdicionarItem(menu, "✓  Exercícios", () => SelecionarAba(3));
        AdicionarItem(menu, "ⓘ  Sobre e dados de teste", AbrirSobre);
        menu.Children.Add(UI.Subtitulo("Projeto acadêmico • Desenvolvimento Mobile"));

        Flyout = new ContentPage
        {
            Title = "Menu",
            BackgroundColor = UI.Fundo,
            Content = new ScrollView { Content = menu }
        };
    }

    private static NavigationPage CriarNavegacao(ContentPage pagina, string titulo)
        => new(pagina)
        {
            Title = titulo,
            BarBackgroundColor = UI.Painel,
            BarTextColor = UI.Texto
        };

    private static void AdicionarItem(Layout menu, string titulo, Action aoClicar)
    {
        var botao = UI.Botao(titulo, false);
        botao.HorizontalOptions = LayoutOptions.Fill;
        botao.Clicked += (_, _) => aoClicar();
        menu.Children.Add(botao);
    }

    public void SelecionarAba(int indice)
    {
        if (Detail != _tabs) Detail = _tabs;
        _tabs.CurrentPage = _tabs.Children[indice];
        IsPresented = false;
    }

    private void AbrirMenu() => IsPresented = true;

    private void AbrirSobre()
    {
        Detail = CriarNavegacao(new SobrePage(_db, () => SelecionarAba(0)), "Sobre");
        IsPresented = false;
    }
}
