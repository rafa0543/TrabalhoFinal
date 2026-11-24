using ApexFit.Models;
using ApexFit.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Globalization;

namespace ApexFit.ViewModels;

public sealed record ExercicioCard(int Id, string Nome, string TreinoTitulo,
    string GrupoMuscular, int Series, int Repeticoes, double CargaKg, bool Concluido)
{
    public string Resumo => $"{Series} séries × {Repeticoes} rep.  •  {CargaKg:0.##} kg";
    public string Status => Concluido ? "CONCLUÍDO" : "PENDENTE";
}

public sealed class ExerciciosViewModel(AcademiaDatabase db) : ListViewModelBase<ExercicioCard>
{
    public async Task RecarregarAsync()
    {
        var treinos = (await db.ObterTreinosAsync()).ToDictionary(t => t.Id, t => t.Titulo);
        var exercicios = await db.ObterExerciciosAsync();
        Atualizar(exercicios.Select(e => new ExercicioCard(e.Id, e.Nome,
            treinos.GetValueOrDefault(e.TreinoId, "Treino removido"), e.GrupoMuscular,
            e.Series, e.Repeticoes, e.CargaKg, e.Concluido)));
    }

    protected override bool Corresponde(ExercicioCard e, string q) =>
        Contem(e.Nome, q) || Contem(e.TreinoTitulo, q) || Contem(e.GrupoMuscular, q);

    public async Task AlternarConclusaoAsync(ExercicioCard item)
    {
        var registro = (await db.ObterExerciciosAsync()).FirstOrDefault(e => e.Id == item.Id);
        if (registro is null) return;
        registro.Concluido = !registro.Concluido;
        await db.SalvarExercicioAsync(registro);
        await RecarregarAsync();
    }
}

public sealed class ExercicioFormViewModel : ObservableObject
{
    private readonly AcademiaDatabase _db;
    public int Id { get; }
    public int TreinoId { get; set; }
    private string _nome;
    private string _grupo;
    private string _series;
    private string _repeticoes;
    private string _carga;
    private bool _concluido;

    public ExercicioFormViewModel(AcademiaDatabase db, Exercicio? exercicio)
    {
        _db = db;
        Id = exercicio?.Id ?? 0;
        TreinoId = exercicio?.TreinoId ?? 0;
        _nome = exercicio?.Nome ?? "";
        _grupo = exercicio?.GrupoMuscular ?? "Superior";
        _series = exercicio?.Series.ToString() ?? "3";
        _repeticoes = exercicio?.Repeticoes.ToString() ?? "12";
        _carga = exercicio?.CargaKg.ToString("0.##", CultureInfo.CurrentCulture) ?? "0";
        _concluido = exercicio?.Concluido ?? false;
    }

    public string Nome { get => _nome; set => SetProperty(ref _nome, value); }
    public string GrupoMuscular { get => _grupo; set => SetProperty(ref _grupo, value); }
    public string Series { get => _series; set => SetProperty(ref _series, value); }
    public string Repeticoes { get => _repeticoes; set => SetProperty(ref _repeticoes, value); }
    public string CargaKg { get => _carga; set => SetProperty(ref _carga, value); }
    public bool Concluido { get => _concluido; set => SetProperty(ref _concluido, value); }

    public async Task<string?> SalvarAsync()
    {
        if (TreinoId <= 0) return "Selecione um treino.";
        if (string.IsNullOrWhiteSpace(Nome) || Nome.Trim().Length < 3)
            return "Informe o nome do exercício (mínimo 3 caracteres).";
        if (!int.TryParse(Series, out var series) || series is < 1 or > 20)
            return "Séries devem estar entre 1 e 20.";
        if (!int.TryParse(Repeticoes, out var repeticoes) || repeticoes is < 1 or > 100)
            return "Repetições devem estar entre 1 e 100.";
        if (!double.TryParse(CargaKg, NumberStyles.Number, CultureInfo.CurrentCulture, out var carga)
            || double.IsNaN(carga) || double.IsInfinity(carga) || carga is < 0 or > 1000)
            return "Informe a carga em kg entre 0 e 1000 (ex.: 15,5).";
        if (GrupoMuscular is not ("Superior" or "Inferior" or "Core"))
            return "Escolha o grupo muscular.";
        if (!(await _db.ObterTreinosAsync()).Any(t => t.Id == TreinoId))
            return "O treino selecionado não existe mais.";

        await _db.SalvarExercicioAsync(new Exercicio
        {
            Id = Id, TreinoId = TreinoId, Nome = Nome.Trim(), GrupoMuscular = GrupoMuscular,
            Series = series, Repeticoes = repeticoes, CargaKg = carga, Concluido = Concluido
        });
        return null;
    }
}
