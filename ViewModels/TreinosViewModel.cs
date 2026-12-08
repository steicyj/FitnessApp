using System.Collections.ObjectModel;
using FitnessApp.Models;
using FitnessApp.Services;

namespace FitnessApp.ViewModels;

public class TreinosViewModel
{
    private readonly DatabaseService _db;

    public ObservableCollection<Treino> Treinos { get; } = new();

    public TreinosViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task CarregarAsync()
    {
        Treinos.Clear();
        foreach (var t in await _db.GetTreinosAsync())
            Treinos.Add(t);
    }

    public async Task SalvarAsync(Treino treino)
    {
        await _db.SaveTreinoAsync(treino);
        await CarregarAsync();
    }

    public async Task ExcluirAsync(Treino treino)
    {
        await _db.DeleteTreinoAsync(treino);
        await CarregarAsync();
    }
}
