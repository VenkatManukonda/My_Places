using LocationTracker.Models;
using SQLite;

namespace LocationTracker.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService(string databasePath)
    {
        _database = new SQLiteAsyncConnection(databasePath);
        _database.CreateTableAsync<LocationRecord>().Wait();
    }

    public Task<int> SaveLocationAsync(LocationRecord location)
    {
        return _database.InsertAsync(location);
    }

    public Task<List<LocationRecord>> GetLocationsAsync()
    {
        return _database.Table<LocationRecord>()
                        .OrderBy(location => location.TimeStamp)
                        .ToListAsync();
    }

    public Task<int> ClearLocationsAsync()
    {
        return _database.DeleteAllAsync<LocationRecord>();
    }
}
