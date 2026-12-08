using SQLite;

namespace FitnessApp.Models;

[Table("Exercicios")]
public class Exercicio
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int TreinoId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public int Series { get; set; }

    public int Repeticoes { get; set; }

    public int SeriesConcluidas { get; set; }

    // Foto salva no próprio app
    public string? ImagemPath { get; set; }

    // Vídeo enviado do dispositivo (cópia salva no app)
    public string? VideoPath { get; set; }

    // Link de vídeo (YouTube, Drive etc.)
    public string? VideoUrl { get; set; }

    [Ignore]
    public string Status => $"{SeriesConcluidas}/{Series} séries  •  {Repeticoes} repetições";

    [Ignore]
    public bool TemImagem => !string.IsNullOrEmpty(ImagemPath) && File.Exists(ImagemPath);

    [Ignore]
    public ImageSource? Imagem => TemImagem ? ImageSource.FromFile(ImagemPath!) : null;

    [Ignore]
    public bool TemVideo => !string.IsNullOrEmpty(VideoPath) || !string.IsNullOrEmpty(VideoUrl);
}
