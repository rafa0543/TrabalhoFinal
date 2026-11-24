using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class AlunosPage : ContentPage
{
    private readonly AcademiaDatabase _db;
    private readonly AlunosViewModel _vm;

    public AlunosPage(AcademiaDatabase db)
    {
        _db = db;
        _vm = new AlunosViewModel(db);
        BindingContext = _vm;
        Title = "Alunos";
        BackgroundColor = UI.Fundo;

        var raiz = new Grid { Padding = new Thickness(20, 18), RowSpacing = 13,
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star) } };
        var topo = new VerticalStackLayout { Spacing = 3,
            Children = { UI.Titulo("Alunos"), UI.Subtitulo("Cadastre e acompanhe seus alunos") } };
        raiz.Children.Add(topo);

        var novo = UI.Botao("+  Adicionar aluno");
        novo.Clicked += async (_, _) => await AbrirFormularioAsync(null);
        Grid.SetRow(novo, 1); raiz.Children.Add(novo);

        var pesquisa = UI.Pesquisa("Buscar por nome, telefone ou código");
        pesquisa.SetBinding(SearchBar.TextProperty, nameof(AlunosViewModel.Pesquisa));
        Grid.SetRow(pesquisa, 2); raiz.Children.Add(pesquisa);

        var lista = new CollectionView
        {
            SelectionMode = SelectionMode.None,
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 11 },
            EmptyView = UI.Vazio("Nenhum aluno encontrado. Use o botão acima para cadastrar."),
            ItemTemplate = new DataTemplate(CriarItem)
        };
        lista.SetBinding(ItemsView.ItemsSourceProperty, nameof(AlunosViewModel.Itens));
        Grid.SetRow(lista, 3); raiz.Children.Add(lista);
        Content = raiz;
    }

    private View CriarItem()
    {
        var nome = UI.TextoCartao("", 18);
        nome.SetBinding(Label.TextProperty, nameof(Aluno.Nome));
        var telefone = UI.Subtitulo("");
        telefone.SetBinding(Label.TextProperty, nameof(Aluno.Telefone), stringFormat: "Telefone: {0}");
        var idade = UI.Subtitulo("");
        idade.SetBinding(Label.TextProperty, nameof(Aluno.Idade), stringFormat: "Idade: {0} anos");
        var ativo = UI.Rotulo("");
        ativo.SetBinding(Label.TextProperty, nameof(Aluno.Ativo),
            converter: new StatusConverter("ATIVO", "INATIVO"));
        ativo.TextColor = UI.Destaque;

        var editar = UI.BotaoPequeno("Editar");
        editar.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is Aluno a) await AbrirFormularioAsync(a);
        };
        var excluir = UI.BotaoPequeno("Excluir", true);
        excluir.Clicked += async (s, _) =>
        {
            if ((s as Button)?.BindingContext is Aluno a) await ConfirmarExclusaoAsync(a);
        };
        return UI.Cartao(new VerticalStackLayout
        {
            Spacing = 7,
            Children = { UI.Rotulo("ALUNO"), nome, telefone, idade, ativo, UI.BotoesRegistro(editar, excluir) }
        });
    }

    private async Task AbrirFormularioAsync(Aluno? aluno)
    {
        await Navigation.PushModalAsync(new NavigationPage(new AlunoFormPage(_db, aluno, RecarregarAsync))
        { BarBackgroundColor = UI.Painel, BarTextColor = UI.Texto });
    }

    private async Task ConfirmarExclusaoAsync(Aluno aluno)
    {
        var ok = await DisplayAlertAsync("Excluir aluno?",
            $"Remover {aluno.Nome} também excluirá seus treinos e exercícios. Esta ação não pode ser desfeita.",
            "Excluir", "Cancelar");
        if (!ok) return;
        try
        {
            await _db.ExcluirAlunoAsync(aluno.Id);
            await RecarregarAsync();
            await Toast.Make("Aluno excluído.").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
    }

    private Task RecarregarAsync() => _vm.RecarregarAsync();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await RecarregarAsync(); }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao carregar alunos", ex.Message, "OK"); }
    }
}
