using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class TreinoFormPage : ContentPage
{
    private readonly AcademiaDatabase _db;
    private readonly TreinoFormViewModel _vm;
    private readonly Func<Task> _aposSalvar;
    private readonly Picker _picker;

    public TreinoFormPage(AcademiaDatabase db, Treino? registro, Func<Task> aposSalvar)
    {
        _db = db;
        _vm = new TreinoFormViewModel(db, registro);
        _aposSalvar = aposSalvar;
        BindingContext = _vm;
        Title = registro is null ? "Nova ficha de treino" : "Editar ficha";
        BackgroundColor = UI.Fundo;
        var corpo = UI.Corpo();
        corpo.Children.Add(UI.Titulo(Title));
        corpo.Children.Add(UI.Subtitulo("Vincule a ficha a um aluno e escolha o objetivo."));

        _picker = new Picker { Title = "Selecione o aluno", TextColor = UI.Texto,
            TitleColor = UI.Muted, BackgroundColor = UI.Painel2,
            ItemDisplayBinding = new Binding(nameof(Aluno.Nome)) };
        _picker.SelectedIndexChanged += (_, _) =>
            _vm.AlunoId = (_picker.SelectedItem as Aluno)?.Id ?? 0;
        corpo.Children.Add(UI.Campo("ALUNO *", _picker));

        var titulo = UI.Entrada("Ex.: Treino A - Superiores");
        titulo.SetBinding(Entry.TextProperty, nameof(TreinoFormViewModel.Titulo));
        corpo.Children.Add(UI.Campo("TÍTULO DO TREINO *", titulo));

        corpo.Children.Add(UI.Rotulo("OBJETIVO *"));
        var radios = new VerticalStackLayout { Spacing = 1 };
        var grupoRadio = Guid.NewGuid().ToString("N");
        foreach (var opcao in new[] { "Hipertrofia", "Emagrecimento", "Condicionamento" })
        {
            var radio = UI.Radio(opcao, grupoRadio, _vm.Objetivo == opcao);
            radio.CheckedChanged += (_, e) => { if (e.Value) _vm.Objetivo = opcao; };
            radios.Children.Add(radio);
        }
        corpo.Children.Add(UI.Cartao(radios));

        var dias = UI.Entrada("Ex.: 3", Keyboard.Numeric);
        dias.SetBinding(Entry.TextProperty, nameof(TreinoFormViewModel.DiasPorSemana));
        corpo.Children.Add(UI.Campo("DIAS POR SEMANA *", dias));

        var check = UI.Caixa(_vm.Ativo);
        check.SetBinding(CheckBox.IsCheckedProperty, nameof(TreinoFormViewModel.Ativo));
        corpo.Children.Add(UI.Cartao(new HorizontalStackLayout { Spacing = 8,
            Children = { check, UI.TextoCartao("Treino ativo", 14) } }));

        var salvar = UI.Botao("Salvar ficha");
        salvar.Clicked += async (_, _) => await SalvarAsync(salvar);
        var cancelar = UI.Botao("Cancelar", false);
        cancelar.Clicked += async (_, _) => await Navigation.PopModalAsync();
        corpo.Children.Add(salvar);
        corpo.Children.Add(cancelar);
        Content = new ScrollView { Content = corpo };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var alunos = await _db.ObterAlunosAsync();
            var idAnterior = _vm.AlunoId;
            _picker.ItemsSource = alunos;
            _picker.SelectedItem = alunos.FirstOrDefault(a => a.Id == idAnterior);
            if (alunos.Count == 0)
                await DisplayAlertAsync("Aluno necessário", "Cadastre um aluno antes de criar treinos.", "OK");
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
    }

    private async Task SalvarAsync(Button botao)
    {
        if (!botao.IsEnabled) return;
        botao.IsEnabled = false;
        try
        {
            var erro = await _vm.SalvarAsync();
            if (erro is not null) { await DisplayAlertAsync("Verifique os dados", erro, "OK"); return; }
            await Navigation.PopModalAsync();
            await _aposSalvar();
            await Toast.Make("Ficha salva com sucesso!").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao salvar", ex.Message, "OK"); }
        finally { botao.IsEnabled = true; }
    }
}
