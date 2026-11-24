using ApexFit.Models;
using ApexFit.Services;
using ApexFit.ViewModels;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class AlunoFormPage : ContentPage
{
    private readonly AlunoFormViewModel _vm;
    private readonly Func<Task> _aposSalvar;

    public AlunoFormPage(AcademiaDatabase db, Aluno? aluno, Func<Task> aposSalvar)
    {
        _vm = new AlunoFormViewModel(db, aluno);
        _aposSalvar = aposSalvar;
        BindingContext = _vm;
        Title = aluno is null ? "Novo aluno" : "Editar aluno";
        BackgroundColor = UI.Fundo;

        var corpo = UI.Corpo();
        corpo.Children.Add(UI.Titulo(Title));
        corpo.Children.Add(UI.Subtitulo("Preencha os dados abaixo. Campos obrigatórios: nome e idade."));

        var nome = UI.Entrada("Nome completo");
        nome.SetBinding(Entry.TextProperty, nameof(AlunoFormViewModel.Nome));
        corpo.Children.Add(UI.Campo("NOME *", nome));

        var telefone = UI.Entrada("(54) 99999-9999", Keyboard.Telephone);
        telefone.SetBinding(Entry.TextProperty, nameof(AlunoFormViewModel.Telefone));
        corpo.Children.Add(UI.Campo("TELEFONE", telefone));

        var idade = UI.Entrada("Ex.: 23", Keyboard.Numeric);
        idade.SetBinding(Entry.TextProperty, nameof(AlunoFormViewModel.Idade));
        corpo.Children.Add(UI.Campo("IDADE *", idade));

        var ativo = UI.Caixa(_vm.Ativo);
        ativo.SetBinding(CheckBox.IsCheckedProperty, nameof(AlunoFormViewModel.Ativo));
        var checkLine = new HorizontalStackLayout { Spacing = 7, VerticalOptions = LayoutOptions.Center,
            Children = { ativo, UI.TextoCartao("Aluno ativo", 14) } };
        corpo.Children.Add(UI.Cartao(checkLine));

        var salvar = UI.Botao("Salvar aluno");
        salvar.Clicked += async (_, _) => await SalvarAsync(salvar);
        var cancelar = UI.Botao("Cancelar", false);
        cancelar.Clicked += async (_, _) => await Navigation.PopModalAsync();
        corpo.Children.Add(salvar);
        corpo.Children.Add(cancelar);
        Content = new ScrollView { Content = corpo };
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
            await Toast.Make("Aluno salvo com sucesso!").Show(CancellationToken.None);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao salvar", ex.Message, "OK"); }
        finally { botao.IsEnabled = true; }
    }
}
