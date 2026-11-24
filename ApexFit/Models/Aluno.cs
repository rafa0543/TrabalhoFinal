using SQLite;

namespace ApexFit.Models;

public sealed class Aluno
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull] public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public int Idade { get; set; }
    public bool Ativo { get; set; } = true;
}
