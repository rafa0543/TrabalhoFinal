using SQLite;

namespace ApexFit.Models;

public sealed class Exercicio
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int TreinoId { get; set; }
    [NotNull] public string Nome { get; set; } = "";
    public string GrupoMuscular { get; set; } = "Superior";
    public int Series { get; set; } = 3;
    public int Repeticoes { get; set; } = 12;
    public double CargaKg { get; set; }
    public bool Concluido { get; set; }
}
