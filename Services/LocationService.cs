using LocationTracker.Models;

namespace LocationTracker.Services;

public class LocationService
{
    public async Task<LocationRecord?> GetCurrentLocationAsync()
    {
        try
        {
            PermissionStatus permissionStatus = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (permissionStatus != PermissionStatus.Granted)
            {
                permissionStatus = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (permissionStatus != PermissionStatus.Granted)
            {
                return null;
            }

            var request = new GeolocationRequest(
                GeolocationAccuracy.High,
                TimeSpan.FromSeconds(10));

            Location? location = await Geolocation.Default.GetLocationAsync(request);

            if (location == null)
            {
                location = await Geolocation.Default.GetLastKnownLocationAsync();
            }

            if (location == null)
            {
                return null;
            }

            return new LocationRecord
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                TimeStamp = DateTime.Now
            };
        }
        catch
        {
            return null;
        }
    }
}
