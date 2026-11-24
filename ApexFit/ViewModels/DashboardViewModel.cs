using ApexFit.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApexFit.ViewModels;

public sealed class DashboardViewModel(AcademiaDatabase db) : ObservableObject
{
    private string _alunos = "0", _ativos = "0", _treinos = "0", _exercicios = "0";
    public string Alunos { get => _alunos; private set => SetProperty(ref _alunos, value); }
    public string Ativos { get => _ativos; private set => SetProperty(ref _ativos, value); }
    public string Treinos { get => _treinos; private set => SetProperty(ref _treinos, value); }
    public string Exercicios { get => _exercicios; private set => SetProperty(ref _exercicios, value); }

    public async Task RecarregarAsync()
    {
        var m = await db.ObterIndicadoresAsync();
        Alunos = m.alunos.ToString();
        Ativos = m.ativos.ToString();
        Treinos = m.treinos.ToString();
        Exercicios = m.exercicios.ToString();
    }
}
