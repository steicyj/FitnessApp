using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FitnessApp.Models;
using FitnessApp.Services;

namespace FitnessApp.ViewModels;

public partial class ExerciciosViewModel : ObservableObject
{
    // MET de treino de força de intensidade moderada
    private const double MetTreinoForca = 5.0;

    private readonly DatabaseService _db;
    private DateTime? _inicio;

    public Treino Treino { get; }

    public ObservableCollection<Exercicio> Exercicios { get; } = new();

    [ObservableProperty]
    private string resumo = string.Empty;

    [ObservableProperty]
    private bool treinoEmAndamento;

    public ExerciciosViewModel(DatabaseService db, Treino treino)
    {
        _db = db;
        Treino = treino;
    }

    public async Task CarregarAsync()
    {
        Exercicios.Clear();
        foreach (var e in await _db.GetExerciciosAsync(Treino.Id))
            Exercicios.Add(e);

        AtualizarResumo();
    }

    public async Task SalvarAsync(Exercicio exercicio)
    {
        exercicio.TreinoId = Treino.Id;
        await _db.SaveExercicioAsync(exercicio);
        await CarregarAsync();
    }

    public async Task SalvarImagemAsync(Exercicio exercicio, string caminho)
    {
        exercicio.ImagemPath = caminho;
        await _db.SaveExercicioAsync(exercicio);
        await CarregarAsync();
    }

    public async Task ExcluirAsync(Exercicio exercicio)
    {
        await _db.DeleteExercicioAsync(exercicio);
        await CarregarAsync();
    }

    public async Task MarcarSerieAsync(Exercicio exercicio)
    {
        if (exercicio.SeriesConcluidas >= exercicio.Series)
            return;

        exercicio.SeriesConcluidas++;
        await _db.SaveExercicioAsync(exercicio);
        await CarregarAsync();
    }

    public async Task ReiniciarAsync()
    {
        foreach (var e in Exercicios)
        {
            e.SeriesConcluidas = 0;
            await _db.SaveExercicioAsync(e);
        }
        await CarregarAsync();
    }

    // ----- Cronômetro do treino -----

    public void IniciarTreino()
    {
        _inicio = DateTime.Now;
        TreinoEmAndamento = true;
    }

    public TimeSpan? FinalizarTreino()
    {
        if (_inicio is null)
            return null;

        var duracao = DateTime.Now - _inicio.Value;
        _inicio = null;
        TreinoEmAndamento = false;
        return duracao;
    }

    public TimeSpan TempoDecorrido => _inicio is null ? TimeSpan.Zero : DateTime.Now - _inicio.Value;

    public static int EstimarKcal(TimeSpan duracao, double pesoKg) =>
        (int)Math.Round(MetTreinoForca * pesoKg * duracao.TotalHours);

    private void AtualizarResumo()
    {
        if (Exercicios.Count == 0)
        {
            Resumo = "Adicione exercícios a este treino.";
            return;
        }

        var totalSeries = Exercicios.Sum(e => e.Series);
        var seriesFeitas = Exercicios.Sum(e => Math.Min(e.SeriesConcluidas, e.Series));
        Resumo = $"Séries concluídas: {seriesFeitas}/{totalSeries}";
    }
}
