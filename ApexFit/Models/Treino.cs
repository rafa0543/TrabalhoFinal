using SQLite;

namespace ApexFit.Models;

public sealed class Treino
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int AlunoId { get; set; }
    [NotNull] public string Titulo { get; set; } = "";
    public string Objetivo { get; set; } = "Hipertrofia";
    public int DiasPorSemana { get; set; } = 3;
    public bool Ativo { get; set; } = true;
}
