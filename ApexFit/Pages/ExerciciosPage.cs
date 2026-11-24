using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class ExerciciosPage : ContentPage
{
    private readonly AcademiaDatabase _db;
    private readonly ExerciciosViewModel _vm;

    public ExerciciosPage(AcademiaDatabase db)
    {
        _db = db;
        _vm = new ExerciciosViewModel(db);
        BindingContext = _vm;
        Title = "Exercícios";
        BackgroundColor = UI.Fundo;
        var raiz = new Grid { Padding = new Thickness(20, 18), RowSpacing = 13,
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) } };
        raiz.Children.Add(new VerticalStackLayout { Spacing = 3,
            Children = { UI.Titulo("Exercícios"), UI.Subtitulo("Configure séries, repetições e cargas") } });
        var novo = UI.Botao("+  Adicionar exercício");
        novo.Clicked += async (_, _) => await AbrirFormularioAsync(null);
        Grid.SetRow(novo, 1); raiz.Children.Add(novo);
        var busca = UI.Pesquisa("Buscar exercício, ficha ou grupo");
        busca.SetBinding(SearchBar.TextProperty, nameof(ExerciciosViewModel.Pesquisa));
        Grid.SetRow(busca, 2); raiz.Children.Add(busca);
        var lista = new CollectionView { SelectionMode = SelectionMode.None,
            EmptyView = UI.Vazio("Nenhum exercício encontrado. Primeiro crie uma ficha de treino."),
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 11 },
            ItemTemplate = new DataTemplate(CriarItem) };
        lista.SetBinding(ItemsView.ItemsSourceProperty, nameof(ExerciciosViewModel.Itens));
        Grid.SetRow(lista, 3); raiz.Children.Add(lista);
        Content = raiz;
    }

    private View CriarItem()
    {
        var nome = UI.TextoCartao("", 18);
        nome.SetBinding(Label.TextProperty, nameof(ExercicioCard.Nome));
        var treino = UI.Subtitulo("");
        treino.SetBinding(Label.TextProperty, nameof(ExercicioCard.TreinoTitulo), stringFormat: "Ficha: {0}");
        var resumo = UI.Subtitulo("");
        resumo.SetBinding(Label.TextProperty, nameof(ExercicioCard.Resumo));
        var grupo = UI.Rotulo("");
        grupo.SetBinding(Label.TextProperty, nameof(ExercicioCard.GrupoMuscular));
        var status = UI.Rotulo("");
        status.SetBinding(Label.TextProperty, nameof(ExercicioCard.Status));
        status.TextColor = UI.Destaque;

        var editar = UI.BotaoPequeno("Editar");
        editar.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is ExercicioCard e)
            {
                var registro = (await _db.ObterExerciciosAsync()).FirstOrDefault(x => x.Id == e.Id);
                if (registro is not null) await AbrirFormularioAsync(registro);
            }
        };
        var excluir = UI.BotaoPequeno("Excluir", true);
        excluir.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is ExercicioCard e) await ExcluirAsync(e);
        };
        var concluir = UI.BotaoPequeno("Marcar / desmarcar concluído");
        concluir.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is ExercicioCard e)
            {
                try { await _vm.AlternarConclusaoAsync(e); await Toast.Make("Status atualizado.").Show(CancellationToken.None); }
                catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
            }
        };
        return UI.Cartao(new VerticalStackLayout { Spacing = 7,
            Children = { UI.Rotulo("EXERCÍCIO"), nome, treino, resumo, grupo, status,
                concluir, UI.BotoesRegistro(editar, excluir) } });
    }

    private async Task AbrirFormularioAsync(Exercicio? registro)
    {
        await Navigation.PushModalAsync(new NavigationPage(new ExercicioFormPage(_db, registro, RecarregarAsync))
        { BarBackgroundColor = UI.Painel, BarTextColor = UI.Texto });
    }

    private async Task ExcluirAsync(ExercicioCard exercicio)
    {
        if (!await DisplayAlertAsync("Excluir exercício?",
            $"Remover '{exercicio.Nome}' desta ficha?", "Excluir", "Cancelar")) return;
        try
        {
            await _db.ExcluirExercicioAsync(exercicio.Id);
            await RecarregarAsync();
            await Toast.Make("Exercício excluído.").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
    }

    private Task RecarregarAsync() => _vm.RecarregarAsync();
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await RecarregarAsync(); }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao carregar exercícios", ex.Message, "OK"); }
    }
}
