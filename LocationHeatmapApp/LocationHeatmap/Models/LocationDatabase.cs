using LocationHeatmap.Models;
using SQLite;

namespace LocationHeatmap.Services;

public class LocationDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public LocationDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<LocationPoint>();
    }

    public Task<int> AddAsync(LocationPoint p) => _db.InsertAsync(p);

    public Task<List<LocationPoint>> GetAllAsync() =>
        _db.Table<LocationPoint>().OrderBy(x => x.Timestamp).ToListAsync();

    public Task<int> ClearAsync() => _db.DeleteAllAsync<LocationPoint>();
}