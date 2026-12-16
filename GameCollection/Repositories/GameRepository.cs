using GameCollection.Models;
using SQLite;

namespace GameCollection;

public class GameRepository
{
    private readonly SQLiteAsyncConnection _database;
    private bool _initialized;

    public GameRepository()
    {
        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "games.db3");
        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        await _database.CreateTableAsync<Game>();
        _initialized = true;
    }

    public async Task<List<Game>> GetAllAsync()
    {
        await InitializeAsync();
        return await _database.Table<Game>()
            .OrderBy(game => game.Title)
            .ToListAsync();
    }

    public async Task<int> SaveAsync(Game game)
    {
        await InitializeAsync();

        if (game.Id == 0)
            return await _database.InsertAsync(game);

        return await _database.UpdateAsync(game);
    }

    public async Task<int> DeleteAsync(Game game)
    {
        await InitializeAsync();
        return await _database.DeleteAsync(game);
    }
}
