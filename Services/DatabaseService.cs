using FitnessApp.Models;
using SQLite;

namespace FitnessApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _conn;

    private async Task<SQLiteAsyncConnection> GetConnAsync()
    {
        if (_conn is null)
        {
            var caminho = Path.Combine(FileSystem.AppDataDirectory, "fitness_v4.db3");
            _conn = new SQLiteAsyncConnection(caminho);
            await _conn.CreateTableAsync<Treino>();
            await _conn.CreateTableAsync<Exercicio>();
        }
        return _conn;
    }

    // ----- Treinos -----

    public async Task<List<Treino>> GetTreinosAsync()
    {
        var conn = await GetConnAsync();
        return await conn.Table<Treino>().ToListAsync();
    }

    public async Task SaveTreinoAsync(Treino treino)
    {
        var conn = await GetConnAsync();
        if (treino.Id == 0)
            await conn.InsertAsync(treino);
        else
            await conn.UpdateAsync(treino);
    }

    public async Task DeleteTreinoAsync(Treino treino)
    {
        var conn = await GetConnAsync();
        // Remove também os exercícios do treino
        var exercicios = await GetExerciciosAsync(treino.Id);
        foreach (var ex in exercicios)
            await conn.DeleteAsync(ex);

        await conn.DeleteAsync(treino);
    }

    // ----- Exercícios -----

    public async Task<List<Exercicio>> GetExerciciosAsync(int treinoId)
    {
        var conn = await GetConnAsync();
        return await conn.Table<Exercicio>()
                         .Where(e => e.TreinoId == treinoId)
                         .ToListAsync();
    }

    public async Task SaveExercicioAsync(Exercicio exercicio)
    {
        var conn = await GetConnAsync();
        if (exercicio.Id == 0)
            await conn.InsertAsync(exercicio);
        else
            await conn.UpdateAsync(exercicio);
    }

    public async Task DeleteExercicioAsync(Exercicio exercicio)
    {
        var conn = await GetConnAsync();
        await conn.DeleteAsync(exercicio);
    }
}
