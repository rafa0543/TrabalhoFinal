using ApexFit.Services;
using ApexFit.ViewModels;

namespace ApexFit.Pages;

public sealed class InicioPage : ContentPage
{
    private readonly DashboardViewModel _vm;

    public InicioPage(AcademiaDatabase db, Action<int> selecionarAba, Action abrirMenu)
    {
        Title = "Painel";
        BackgroundColor = UI.Fundo;
        _vm = new DashboardViewModel(db);
        BindingContext = _vm;
        var corpo = UI.Corpo();

        var menu = UI.BotaoPequeno("☰  Menu");
        menu.Clicked += (_, _) => abrirMenu();
        var topo = new Grid { ColumnDefinitions =
            { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        var saudacao = new VerticalStackLayout { Spacing = 2,
            Children = { UI.Subtitulo("BEM-VINDO AO"), UI.Titulo("Painel ApexFit") } };
        topo.Children.Add(saudacao);
        Grid.SetColumn(menu, 1);
        topo.Children.Add(menu);
        corpo.Children.Add(topo);

        corpo.Children.Add(new Image
        {
            Source = "gym_hero.png", Aspect = Aspect.AspectFill, HeightRequest = 155
        });
        corpo.Children.Add(UI.TextoCartao("Resumo da academia", 19));

        var linha1 = UI.DuasColunas(Indicador("Alunos", "Alunos"), Indicador("Ativos", "Ativos"));
        var linha2 = UI.DuasColunas(Indicador("Treinos", "Treinos"), Indicador("Exercícios", "Exercicios"));
        corpo.Children.Add(linha1);
        corpo.Children.Add(linha2);
        corpo.Children.Add(UI.TextoCartao("Acesso rápido", 19));

        var alunos = UI.Botao("Gerenciar alunos");
        alunos.Clicked += (_, _) => selecionarAba(1);
        var treinos = UI.Botao("Ver fichas de treino", false);
        treinos.Clicked += (_, _) => selecionarAba(2);
        var exercicios = UI.Botao("Ver exercícios", false);
        exercicios.Clicked += (_, _) => selecionarAba(3);
        corpo.Children.Add(alunos);
        corpo.Children.Add(treinos);
        corpo.Children.Add(exercicios);
        corpo.Children.Add(UI.Subtitulo("Os dados são armazenados localmente com SQLite."));

        Content = new ScrollView { Content = corpo };
    }

    private static Border Indicador(string titulo, string propriedade)
    {
        var valor = UI.TextoCartao("0", 30);
        valor.TextColor = UI.Destaque;
        valor.SetBinding(Label.TextProperty, propriedade);
        return UI.Cartao(new VerticalStackLayout
        {
            Spacing = 5, Children = { UI.Subtitulo(titulo.ToUpperInvariant()), valor }
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await _vm.RecarregarAsync(); }
        catch (Exception ex) { await DisplayAlertAsync("Falha ao carregar", ex.Message, "OK"); }
    }
}
