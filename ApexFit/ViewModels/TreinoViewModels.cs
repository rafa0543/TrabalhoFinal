using ApexFit.Models;
using ApexFit.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApexFit.ViewModels;

public sealed record TreinoCard(int Id, string Titulo, string AlunoNome,
    string Objetivo, int DiasPorSemana, bool Ativo)
{
    public string Resumo => $"{Objetivo}  •  {DiasPorSemana}x por semana";
    public string Status => Ativo ? "ATIVO" : "PAUSADO";
}

public sealed class TreinosViewModel(AcademiaDatabase db) : ListViewModelBase<TreinoCard>
{
    public async Task RecarregarAsync()
    {
        var alunos = (await db.ObterAlunosAsync()).ToDictionary(a => a.Id, a => a.Nome);
        var treinos = await db.ObterTreinosAsync();
        Atualizar(treinos.Select(t => new TreinoCard(t.Id, t.Titulo,
            alunos.GetValueOrDefault(t.AlunoId, "Aluno removido"), t.Objetivo, t.DiasPorSemana, t.Ativo)));
    }

    protected override bool Corresponde(TreinoCard t, string q) =>
        Contem(t.Titulo, q) || Contem(t.AlunoNome, q) || Contem(t.Objetivo, q);
}

public sealed class TreinoFormViewModel : ObservableObject
{
    private readonly AcademiaDatabase _db;
    public int Id { get; }
    public int AlunoId { get; set; }
    private string _titulo;
    private string _objetivo;
    private string _dias;
    private bool _ativo;

    public TreinoFormViewModel(AcademiaDatabase db, Treino? treino)
    {
        _db = db;
        Id = treino?.Id ?? 0;
        AlunoId = treino?.AlunoId ?? 0;
        _titulo = treino?.Titulo ?? "";
        _objetivo = treino?.Objetivo ?? "Hipertrofia";
        _dias = treino?.DiasPorSemana.ToString() ?? "3";
        _ativo = treino?.Ativo ?? true;
    }

    public string Titulo { get => _titulo; set => SetProperty(ref _titulo, value); }
    public string Objetivo { get => _objetivo; set => SetProperty(ref _objetivo, value); }
    public string DiasPorSemana { get => _dias; set => SetProperty(ref _dias, value); }
    public bool Ativo { get => _ativo; set => SetProperty(ref _ativo, value); }

    public async Task<string?> SalvarAsync()
    {
        if (AlunoId <= 0) return "Selecione um aluno para o treino.";
        if (string.IsNullOrWhiteSpace(Titulo) || Titulo.Trim().Length < 3)
            return "Digite um título com pelo menos 3 caracteres.";
        if (!int.TryParse(DiasPorSemana, out var dias) || dias is < 1 or > 7)
            return "A frequência precisa ser de 1 a 7 dias por semana.";
        if (Objetivo is not ("Hipertrofia" or "Emagrecimento" or "Condicionamento"))
            return "Selecione um objetivo válido.";
        if (!(await _db.ObterAlunosAsync()).Any(a => a.Id == AlunoId))
            return "O aluno selecionado não existe mais.";

        await _db.SalvarTreinoAsync(new Treino
        {
            Id = Id, AlunoId = AlunoId, Titulo = Titulo.Trim(),
            Objetivo = Objetivo, DiasPorSemana = dias, Ativo = Ativo
        });
        return null;
    }
}
