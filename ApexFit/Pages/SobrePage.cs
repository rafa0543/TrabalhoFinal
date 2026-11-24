using ApexFit.Services;
using CommunityToolkit.Maui.Alerts;

namespace ApexFit.Pages;

public sealed class SobrePage : ContentPage
{
    public SobrePage(AcademiaDatabase db, Action voltar)
    {
        Title = "Sobre";
        BackgroundColor = UI.Fundo;
        var corpo = UI.Corpo();
        corpo.Children.Add(UI.Titulo("Sobre o ApexFit"));
        corpo.Children.Add(UI.Subtitulo("Aplicativo de gestão de academias desenvolvido para o Trabalho Final de Desenvolvimento Mobile."));
        corpo.Children.Add(new Image { Source = "gym_hero.png", HeightRequest = 155, Aspect = Aspect.AspectFill });
        corpo.Children.Add(UI.Cartao(new VerticalStackLayout { Spacing = 10, Children =
        {
            UI.TextoCartao("Tecnologias utilizadas", 18),
            UI.Subtitulo("• .NET MAUI + C#"), UI.Subtitulo("• SQLite local (3 tabelas)"),
            UI.Subtitulo("• Arquitetura MVVM com ViewModels"),
            UI.Subtitulo("• CRUD: alunos, treinos e exercícios"),
            UI.Subtitulo("• TabbedPage, NavigationPage, FlyoutPage e ContentPage modal")
        } }));
        corpo.Children.Add(UI.Cartao(new VerticalStackLayout { Spacing = 9, Children =
        {
            UI.TextoCartao("Dados para apresentação", 18),
            UI.Subtitulo("Insira dois alunos, duas fichas e três exercícios de exemplo. Disponível somente quando não existem alunos cadastrados.")
        } }));
        var seed = UI.Botao("Inserir dados de demonstração");
        seed.Clicked += async (_, _) =>
        {
            if (!await DisplayAlertAsync("Carregar demonstração?",
                "Inserir registros fictícios para testar e apresentar o aplicativo?", "Inserir", "Cancelar")) return;
            try
            {
                if (await db.InserirDemonstracaoAsync())
                    await Toast.Make("Dados de demonstração inseridos!").Show(CancellationToken.None);
                else
                    await DisplayAlertAsync("Dados existentes", "A demonstração só pode ser inserida quando não existem alunos.", "OK");
            }
            catch (Exception ex) { await DisplayAlertAsync("Erro", ex.Message, "OK"); }
        };
        corpo.Children.Add(seed);
        var voltarBotao = UI.Botao("Voltar ao painel", false);
        voltarBotao.Clicked += (_, _) => voltar();
        corpo.Children.Add(voltarBotao);
        Content = new ScrollView { Content = corpo };
    }
}
