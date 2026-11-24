using ApexFit.Models;
using SQLite;

namespace ApexFit.Services;

/// <summary>
/// DAO: todas as operações de persistência ficam nesta classe.
/// As exclusões em cascata são executadas em transação.
/// </summary>
public sealed class AcademiaDatabase
{
    private readonly SQLiteAsyncConnection _db;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public AcademiaDatabase()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "apexfit.db3");
        _db = new SQLiteAsyncConnection(path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
    }

    private async Task EnsureReadyAsync()
    {
        if (_initialized) return;
        await _initLock.WaitAsync();
        try
        {
            if (_initialized) return;
            await _db.CreateTableAsync<Aluno>();
            await _db.CreateTableAsync<Treino>();
            await _db.CreateTableAsync<Exercicio>();
            _initialized = true;
        }
        finally { _initLock.Release(); }
    }

    public async Task<List<Aluno>> ObterAlunosAsync()
    {
        await EnsureReadyAsync();
        var result = await _db.Table<Aluno>().ToListAsync();
        return result.OrderBy(a => a.Nome, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public async Task<List<Treino>> ObterTreinosAsync()
    {
        await EnsureReadyAsync();
        var result = await _db.Table<Treino>().ToListAsync();
        return result.OrderBy(t => t.Titulo, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public async Task<List<Exercicio>> ObterExerciciosAsync()
    {
        await EnsureReadyAsync();
        var result = await _db.Table<Exercicio>().ToListAsync();
        return result.OrderBy(e => e.Nome, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public async Task SalvarAlunoAsync(Aluno aluno)
    {
        await EnsureReadyAsync();
        if (aluno.Id == 0) await _db.InsertAsync(aluno);
        else await _db.UpdateAsync(aluno);
    }

    public async Task SalvarTreinoAsync(Treino treino)
    {
        await EnsureReadyAsync();
        if (treino.Id == 0) await _db.InsertAsync(treino);
        else await _db.UpdateAsync(treino);
    }

    public async Task SalvarExercicioAsync(Exercicio exercicio)
    {
        await EnsureReadyAsync();
        if (exercicio.Id == 0) await _db.InsertAsync(exercicio);
        else await _db.UpdateAsync(exercicio);
    }

    public async Task ExcluirAlunoAsync(int id)
    {
        await EnsureReadyAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            var treinos = conn.Table<Treino>().Where(t => t.AlunoId == id).ToList();
            foreach (var treino in treinos)
                conn.Execute("DELETE FROM Exercicio WHERE TreinoId = ?", treino.Id);
            conn.Execute("DELETE FROM Treino WHERE AlunoId = ?", id);
            conn.Execute("DELETE FROM Aluno WHERE Id = ?", id);
        });
    }

    public async Task ExcluirTreinoAsync(int id)
    {
        await EnsureReadyAsync();
        await _db.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Exercicio WHERE TreinoId = ?", id);
            conn.Execute("DELETE FROM Treino WHERE Id = ?", id);
        });
    }

    public async Task ExcluirExercicioAsync(int id)
    {
        await EnsureReadyAsync();
        await _db.ExecuteAsync("DELETE FROM Exercicio WHERE Id = ?", id);
    }

    public async Task<(int alunos, int ativos, int treinos, int exercicios)> ObterIndicadoresAsync()
    {
        await EnsureReadyAsync();
        var alunos = await _db.Table<Aluno>().CountAsync();
        var ativos = await _db.Table<Aluno>().Where(a => a.Ativo).CountAsync();
        var treinos = await _db.Table<Treino>().CountAsync();
        var exercicios = await _db.Table<Exercicio>().CountAsync();
        return (alunos, ativos, treinos, exercicios);
    }

    /// <returns>false se já houver alunos; nunca altera dados existentes.</returns>
    public async Task<bool> InserirDemonstracaoAsync()
    {
        await EnsureReadyAsync();
        if (await _db.Table<Aluno>().CountAsync() > 0) return false;
        await _db.RunInTransactionAsync(conn =>
        {
            var ana = new Aluno { Nome = "Ana Martins", Telefone = "(54) 99999-1001", Idade = 24, Ativo = true };
            var bruno = new Aluno { Nome = "Bruno Oliveira", Telefone = "(54) 99999-1002", Idade = 29, Ativo = true };
            conn.Insert(ana);
            conn.Insert(bruno);
            var treinoA = new Treino { AlunoId = ana.Id, Titulo = "Treino A - Superiores", Objetivo = "Hipertrofia", DiasPorSemana = 4, Ativo = true };
            var treinoB = new Treino { AlunoId = bruno.Id, Titulo = "Treino B - Pernas", Objetivo = "Condicionamento", DiasPorSemana = 3, Ativo = true };
            conn.Insert(treinoA);
            conn.Insert(treinoB);
            conn.Insert(new Exercicio { TreinoId = treinoA.Id, Nome = "Supino reto", GrupoMuscular = "Superior", Series = 4, Repeticoes = 10, CargaKg = 35 });
            conn.Insert(new Exercicio { TreinoId = treinoA.Id, Nome = "Remada baixa", GrupoMuscular = "Superior", Series = 3, Repeticoes = 12, CargaKg = 30, Concluido = true });
            conn.Insert(new Exercicio { TreinoId = treinoB.Id, Nome = "Agachamento", GrupoMuscular = "Inferior", Series = 4, Repeticoes = 12, CargaKg = 45 });
        });
        return true;
    }
}
