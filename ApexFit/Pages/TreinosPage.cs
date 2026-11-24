using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class TreinosPage : ContentPage
{
    private readonly AcademiaDatabase _db;
    private readonly TreinosViewModel _vm;

    public TreinosPage(AcademiaDatabase db)
    {
        _db = db;
        _vm = new TreinosViewModel(db);
        BindingContext = _vm;
        Title = "Treinos";
        BackgroundColor = UI.Fundo;
        var raiz = new Grid { Padding = new Thickness(20, 18), RowSpacing = 13,
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) } };
        raiz.Children.Add(new VerticalStackLayout { Spacing = 3,
            Children = { UI.Titulo("Treinos"), UI.Subtitulo("Organize as fichas dos alunos") } });

        var novo = UI.Botao("+  Criar ficha de treino");
        novo.Clicked += async (_, _) => await AbrirFormularioAsync(null);
        Grid.SetRow(novo, 1); raiz.Children.Add(novo);
        var busca = UI.Pesquisa("Buscar treino, aluno ou objetivo");
        busca.SetBinding(SearchBar.TextProperty, nameof(TreinosViewModel.Pesquisa));
        Grid.SetRow(busca, 2); raiz.Children.Add(busca);
        var lista = new CollectionView { SelectionMode = SelectionMode.None,
            EmptyView = UI.Vazio("Ainda não há treinos. Cadastre um aluno e crie uma ficha."),
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 11 },
            ItemTemplate = new DataTemplate(CriarItem) };
        lista.SetBinding(ItemsView.ItemsSourceProperty, nameof(TreinosViewModel.Itens));
        Grid.SetRow(lista, 3); raiz.Children.Add(lista);
        Content = raiz;
    }

    private View CriarItem()
    {
        var titulo = UI.TextoCartao("", 18);
        titulo.SetBinding(Label.TextProperty, nameof(TreinoCard.Titulo));
        var aluno = UI.Subtitulo("");
        aluno.SetBinding(Label.TextProperty, nameof(TreinoCard.AlunoNome), stringFormat: "Aluno: {0}");
        var resumo = UI.Subtitulo("");
        resumo.SetBinding(Label.TextProperty, nameof(TreinoCard.Resumo));
        var status = UI.Rotulo("");
        status.SetBinding(Label.TextProperty, nameof(TreinoCard.Status));
        status.TextColor = UI.Destaque;

        var editar = UI.BotaoPequeno("Editar");
        editar.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is TreinoCard t)
            {
                var registro = (await _db.ObterTreinosAsync()).FirstOrDefault(x => x.Id == t.Id);
                if (registro is not null) await AbrirFormularioAsync(registro);
            }
        };
        var excluir = UI.BotaoPequeno("Excluir", true);
        excluir.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is TreinoCard t) await ExcluirAsync(t);
        };
        return UI.Cartao(new VerticalStackLayout { Spacing = 7,
            Children = { UI.Rotulo("FICHA DE TREINO"), titulo, aluno, resumo,
                status, UI.BotoesRegistro(editar, excluir) } });
    }

    private async Task AbrirFormularioAsync(Treino? registro)
    {
        await Navigation.PushModalAsync(new NavigationPage(new TreinoFormPage(_db, registro, RecarregarAsync))
        { BarBackgroundColor = UI.Painel, BarTextColor = UI.Texto });
    }

    private async Task ExcluirAsync(TreinoCard treino)
    {
        if (!await DisplayAlertAsync("Excluir ficha?",
            $"Excluir '{treino.Titulo}' e todos os seus exercícios?", "Excluir", "Cancelar")) return;
        try
        {
            await _db.ExcluirTreinoAsync(treino.Id);
            await RecarregarAsync();
            await Toast.Make("Ficha excluída.").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
    }

    private Task RecarregarAsync() => _vm.RecarregarAsync();
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await RecarregarAsync(); }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao carregar treinos", ex.Message, "OK"); }
    }
}
