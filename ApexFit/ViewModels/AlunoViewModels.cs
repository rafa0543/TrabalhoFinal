using ApexFit.Models;
using ApexFit.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApexFit.ViewModels;

public sealed class AlunosViewModel(AcademiaDatabase db) : ListViewModelBase<Aluno>
{
    public async Task RecarregarAsync() => Atualizar(await db.ObterAlunosAsync());

    protected override bool Corresponde(Aluno a, string q) =>
        Contem(a.Nome, q) || Contem(a.Telefone, q) || Contem(a.Id.ToString(), q);
}

public sealed class AlunoFormViewModel : ObservableObject
{
    private readonly AcademiaDatabase _db;
    public int Id { get; }
    private string _nome;
    private string _telefone;
    private string _idade;
    private bool _ativo;

    public AlunoFormViewModel(AcademiaDatabase db, Aluno? aluno)
    {
        _db = db;
        Id = aluno?.Id ?? 0;
        _nome = aluno?.Nome ?? "";
        _telefone = aluno?.Telefone ?? "";
        _idade = aluno?.Idade.ToString() ?? "";
        _ativo = aluno?.Ativo ?? true;
    }

    public string Nome { get => _nome; set => SetProperty(ref _nome, value); }
    public string Telefone { get => _telefone; set => SetProperty(ref _telefone, value); }
    public string Idade { get => _idade; set => SetProperty(ref _idade, value); }
    public bool Ativo { get => _ativo; set => SetProperty(ref _ativo, value); }

    public async Task<string?> SalvarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nome) || Nome.Trim().Length < 3)
            return "Informe o nome completo (mínimo de 3 caracteres).";
        if (!int.TryParse(Idade, out var idade) || idade is < 12 or > 100)
            return "Informe uma idade entre 12 e 100 anos.";
        var telefone = Telefone ?? "";
        if (telefone.Length > 0 && telefone.Count(char.IsDigit) < 10)
            return "O telefone deve ter DDD e ao menos 10 dígitos, ou ficar vazio.";

        await _db.SalvarAlunoAsync(new Aluno
        {
            Id = Id, Nome = Nome.Trim(), Telefone = telefone.Trim(),
            Idade = idade, Ativo = Ativo
        });
        return null;
    }
}
