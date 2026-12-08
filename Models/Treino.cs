using SQLite;

namespace FitnessApp.Models;

[Table("Treinos")]
public class Treino
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
}
