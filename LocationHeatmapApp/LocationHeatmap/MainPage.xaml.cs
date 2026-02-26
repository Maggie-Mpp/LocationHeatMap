using LocationHeatmap.Models;
using LocationHeatmap.Services;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;

namespace LocationHeatmap;

public partial class MainPage : ContentPage
{
    private readonly LocationDatabase _db;
    private CancellationTokenSource? _cts;

    // ✅ REQUIRED: MAUI can instantiate MainPage during startup with new MainPage()
    public MainPage()
        : this(
            Application.Current?.Handler?.MauiContext?.Services.GetService<LocationDatabase>()
            ?? throw new InvalidOperationException("LocationDatabase is not registered in DI.")
          )
    {
    }

    // ✅ Your existing DI constructor stays
    public MainPage(LocationDatabase db)
    {
        InitializeComponent();
        _db = db;

        // Set initial map region so it displays something instead of blank
        // (Default to San Francisco)
        var initialLocation = new Location(37.7749, -122.4194);
        MyMap.MoveToRegion(
            MapSpan.FromCenterAndRadius(
                initialLocation,
                Distance.FromMiles(1)
            )
        );

        // kick off initialization without blocking the ctor/window display
        _ = InitializeDatabaseAsync();
    }

    private async Task InitializeDatabaseAsync()
    {
        try
        {
            await _db.InitAsync();
        }
        catch (Exception ex)
        {
            // log but don't crash the app; initialization failures will be
            // surfaced when the user tries to interact with the db.
            System.Diagnostics.Debug.WriteLine($"Database init failed: {ex}");
        }
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (_cts != null) return; // already running

        System.Diagnostics.Debug.WriteLine("[DEBUG] Start Tracking clicked");

        var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        System.Diagnostics.Debug.WriteLine($"[DEBUG] Permission status: {status}");

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Permission", "Location permission is required.", "OK");
            return;
        }

        _cts = new CancellationTokenSource();
        _ = RunTrackingLoopAsync(_cts.Token);

        await DisplayAlert("Tracking", "Started tracking location (every 5 seconds).", "OK");
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await RefreshHeatmapAsync();
    }

    private async void OnClearClicked(object sender, EventArgs e)
    {
        await _db.ClearAsync();
        MyMap.MapElements.Clear();
        MyMap.Pins.Clear();
        await DisplayAlert("Cleared", "All saved locations removed.", "OK");
    }

    private async Task RunTrackingLoopAsync(CancellationToken token)
    {
        int updateCount = 0;
        while (!token.IsCancellationRequested)
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                var loc = await Geolocation.GetLocationAsync(request, token);

                System.Diagnostics.Debug.WriteLine($"[DEBUG] Location ping #{updateCount}: {(loc != null ? $"LAT={loc.Latitude}, LON={loc.Longitude}" : "NULL")}");

                if (loc != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Saving to database: ({loc.Latitude}, {loc.Longitude})");
                    await _db.AddAsync(new LocationPoint
                    {
                        Latitude = loc.Latitude,
                        Longitude = loc.Longitude,
                        Timestamp = DateTimeOffset.UtcNow
                    });

                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await RefreshHeatmapAsync();
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Location error: {ex.Message}");
            }

            updateCount++;
            await Task.Delay(TimeSpan.FromSeconds(5), token);
        }
    }

    private async Task RefreshHeatmapAsync()
    {
        var points = await _db.GetAllAsync();
        System.Diagnostics.Debug.WriteLine($"[DEBUG] RefreshHeatmap: Found {points.Count} points in database");

        var mauiLocations = points
            .Select(p => new Location(p.Latitude, p.Longitude))
            .ToList();

        System.Diagnostics.Debug.WriteLine($"[DEBUG] Rendering {mauiLocations.Count} locations on map");
        if (mauiLocations.Count > 0)
        {
            System.Diagnostics.Debug.WriteLine($"[DEBUG] First point: {mauiLocations[0].Latitude}, {mauiLocations[0].Longitude}");
        }
        HeatmapRenderer.Render(MyMap, mauiLocations);
    }
}