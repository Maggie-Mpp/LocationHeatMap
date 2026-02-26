using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace LocationHeatmap.Services;

public class LocationTracker
{
    public event Action<Location>? LocationUpdated;

    private CancellationTokenSource? _cts;

    public async Task<bool> EnsurePermissionsAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        return status == PermissionStatus.Granted;
    }

    public void Start(TimeSpan interval)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        _ = Task.Run(async () =>
        {
            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    var location = await Geolocation.GetLocationAsync(
                        new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10)));

                    if (location != null)
                        LocationUpdated?.Invoke(location);
                }
                catch
                {
                    // ignore in demo; in production log it
                }

                await Task.Delay(interval, _cts.Token);
            }
        }, _cts.Token);
    }

    public void Stop() => _cts?.Cancel();
}