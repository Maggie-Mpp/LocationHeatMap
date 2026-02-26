using SQLite;
using LocationHeatmap.Models;

namespace LocationHeatmap.Data;

public class HeatmapDb
{
    private readonly SQLiteAsyncConnection _db;

    public HeatmapDb(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<TrackedPoint>();
    }

    public Task<int> InsertAsync(TrackedPoint p) => _db.InsertAsync(p);

    public Task<List<TrackedPoint>> GetAllAsync() =>
        _db.Table<TrackedPoint>().OrderByDescending(x => x.TimestampUtc).ToListAsync();

    public Task<int> ClearAsync() => _db.DeleteAllAsync<TrackedPoint>();
}