using LocationTracker.Models;
using LocationTracker.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace LocationTracker;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly LocationService _locationService;

    public MainPage()
    {
        InitializeComponent();

        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "locationtracker.db");
        _databaseService = new DatabaseService(databasePath);
        _locationService = new LocationService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMapAsync();
    }

    private async void OnTrackClicked(object? sender, EventArgs e)
    {
        try
        {
            StatusLabel.Text = "Getting current location...";

            LocationRecord? currentLocation = await _locationService.GetCurrentLocationAsync();

            if (currentLocation == null)
            {
                await DisplayAlert("Location unavailable",
                    "Location could not be detected on this device. Use Android Emulator/phone for GPS, or use Demo Trail for screenshots.",
                    "OK");

                StatusLabel.Text = "Location unavailable. Try Android or Demo Trail.";
                return;
            }

            await _databaseService.SaveLocationAsync(currentLocation);
            await LoadMapAsync();

            StatusLabel.Text = $"Saved location at {currentLocation.TimeStamp:t}.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Tracking failed.";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnDemoClicked(object? sender, EventArgs e)
    {
        // Demo data is included so the heat-map visualization can be tested when GPS is unavailable on Windows.
        // Real devices still use the Track button for actual GPS points.
        var demoPoints = new List<LocationRecord>
        {
            new() { Latitude = 32.8140, Longitude = -96.9489, TimeStamp = DateTime.Now.AddMinutes(-12) },
            new() { Latitude = 32.8142, Longitude = -96.9491, TimeStamp = DateTime.Now.AddMinutes(-10) },
            new() { Latitude = 32.8141, Longitude = -96.9490, TimeStamp = DateTime.Now.AddMinutes(-8) },
            new() { Latitude = 32.8150, Longitude = -96.9501, TimeStamp = DateTime.Now.AddMinutes(-6) },
            new() { Latitude = 32.8152, Longitude = -96.9503, TimeStamp = DateTime.Now.AddMinutes(-4) },
            new() { Latitude = 32.8160, Longitude = -96.9511, TimeStamp = DateTime.Now.AddMinutes(-2) }
        };

        foreach (LocationRecord point in demoPoints)
        {
            await _databaseService.SaveLocationAsync(point);
        }

        await LoadMapAsync();
        StatusLabel.Text = "Demo heat-map trail added.";
    }

    private async void OnClearClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Clear locations",
            "Do you want to remove all saved location points?",
            "Clear",
            "Cancel");

        if (!confirm)
            return;

        await _databaseService.ClearLocationsAsync();
        await LoadMapAsync();
        StatusLabel.Text = "All saved locations cleared.";
    }

    private async Task LoadMapAsync()
    {
        MapView.Pins.Clear();
        MapView.MapElements.Clear();

        List<LocationRecord> locations = await _databaseService.GetLocationsAsync();

        if (locations.Count == 0)
        {
            // Default view near Irving/Dallas so the map does not appear empty on first launch.
            MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(32.8140, -96.9489),
                Distance.FromKilometers(0.5)));

            StatusLabel.Text = "No saved locations yet.";
            return;
        }

        foreach (LocationRecord location in locations)
        {
            var mapLocation = new Location(location.Latitude, location.Longitude);

            MapView.Pins.Add(new Pin
            {
                Label = "Saved Location",
                Address = location.TimeStamp.ToString("g"),
                Location = mapLocation
            });

            // Heat-map style layer: repeated/nearby locations create stronger visible density.
            MapView.MapElements.Add(new Circle
            {
                Center = mapLocation,
                Radius = Distance.FromMeters(55),
                StrokeColor = Colors.OrangeRed,
                StrokeWidth = 2,
                FillColor = Color.FromRgba(255, 59, 48, 85)
            });
        }

        LocationRecord lastLocation = locations[^1];
        MapView.MoveToRegion(MapSpan.FromCenterAndRadius(
            new Location(lastLocation.Latitude, lastLocation.Longitude),
            Distance.FromKilometers(1)));

        StatusLabel.Text = $"Location history loaded successfully.";
    }
}
