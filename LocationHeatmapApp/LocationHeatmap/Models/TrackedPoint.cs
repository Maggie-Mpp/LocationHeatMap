using SQLite;

namespace LocationHeatmap.Models;

public class TrackedPoint
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public DateTime TimestampUtc { get; set; }
}