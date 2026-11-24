using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class ExercicioFormPage : ContentPage
{
    private readonly AcademiaDatabase _db;
    private readonly ExercicioFormViewModel _vm;
    private readonly Func<Task> _aposSalvar;
    private readonly Picker _picker;

    public ExercicioFormPage(AcademiaDatabase db, Exercicio? registro, Func<Task> aposSalvar)
    {
        _db = db;
        _vm = new ExercicioFormViewModel(db, registro);
        _aposSalvar = aposSalvar;
        BindingContext = _vm;
        Title = registro is null ? "Novo exercício" : "Editar exercício";
        BackgroundColor = UI.Fundo;
        var corpo = UI.Corpo();
        corpo.Children.Add(UI.Titulo(Title));
        corpo.Children.Add(UI.Subtitulo("Configure um exercício de uma ficha de treino."));

        _picker = new Picker { Title = "Selecione a ficha", TextColor = UI.Texto,
            TitleColor = UI.Muted, BackgroundColor = UI.Painel2,
            ItemDisplayBinding = new Binding(nameof(Treino.Titulo)) };
        _picker.SelectedIndexChanged += (_, _) =>
            _vm.TreinoId = (_picker.SelectedItem as Treino)?.Id ?? 0;
        corpo.Children.Add(UI.Campo("FICHA DE TREINO *", _picker));

        var nome = UI.Entrada("Ex.: Supino reto");
        nome.SetBinding(Entry.TextProperty, nameof(ExercicioFormViewModel.Nome));
        corpo.Children.Add(UI.Campo("EXERCÍCIO *", nome));

        corpo.Children.Add(UI.Rotulo("GRUPO MUSCULAR *"));
        var radios = new VerticalStackLayout { Spacing = 1 };
        var grupo = Guid.NewGuid().ToString("N");
        foreach (var opcao in new[] { "Superior", "Inferior", "Core" })
        {
            var radio = UI.Radio(opcao, grupo, _vm.GrupoMuscular == opcao);
            radio.CheckedChanged += (_, e) => { if (e.Value) _vm.GrupoMuscular = opcao; };
            radios.Children.Add(radio);
        }
        corpo.Children.Add(UI.Cartao(radios));

        var series = UI.Entrada("3", Keyboard.Numeric);
        series.SetBinding(Entry.TextProperty, nameof(ExercicioFormViewModel.Series));
        var reps = UI.Entrada("12", Keyboard.Numeric);
        reps.SetBinding(Entry.TextProperty, nameof(ExercicioFormViewModel.Repeticoes));
        corpo.Children.Add(UI.DuasColunas(UI.Campo("SÉRIES *", series), UI.Campo("REPETIÇÕES *", reps)));

        var carga = UI.Entrada("Ex.: 20,5", Keyboard.Numeric);
        carga.SetBinding(Entry.TextProperty, nameof(ExercicioFormViewModel.CargaKg));
        corpo.Children.Add(UI.Campo("CARGA EM KG *", carga));

        var check = UI.Caixa(_vm.Concluido);
        check.SetBinding(CheckBox.IsCheckedProperty, nameof(ExercicioFormViewModel.Concluido));
        corpo.Children.Add(UI.Cartao(new HorizontalStackLayout { Spacing = 8,
            Children = { check, UI.TextoCartao("Exercício concluído", 14) } }));

        var salvar = UI.Botao("Salvar exercício");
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
            var treinos = await _db.ObterTreinosAsync();
            var idAnterior = _vm.TreinoId;
            _picker.ItemsSource = treinos;
            _picker.SelectedItem = treinos.FirstOrDefault(t => t.Id == idAnterior);
            if (treinos.Count == 0)
                await DisplayAlertAsync("Treino necessário", "Crie uma ficha de treino antes de adicionar exercícios.", "OK");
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
            await Toast.Make("Exercício salvo com sucesso!").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao salvar", ex.Message, "OK"); }
        finally { botao.IsEnabled = true; }
    }
}
