using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Services;

using Microsoft.Maui.Devices.Sensors;

public interface ILocationService
{
    Task<Location?> GetOfflineLocationAsync(CancellationToken ct = default);
}

public class LocationService : ILocationService
{
    public async Task<Location?> GetOfflineLocationAsync(CancellationToken ct = default)
    {
        // Check if location is available (works offline)
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                return null;
        }

        try
        {
            var request = new GeolocationRequest(
                GeolocationAccuracy.High,
                TimeSpan.FromSeconds(15) // Timeout
            );

            // This works WITHOUT internet - reads directly from GPS
            var location = await Geolocation.Default.GetLocationAsync(request, ct);
            return location;
        }
        catch (FeatureNotSupportedException)
        {
            // GPS not supported on this device
            return null;
        }
        catch (FeatureNotEnabledException)
        {
            // GPS is disabled in device settings
            return null;
        }
        catch (PermissionException)
        {
            // Permission denied
            return null;
        }
    }
}
