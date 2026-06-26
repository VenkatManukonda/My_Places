# Location Tracker

This .NET MAUI application tracks a user's location, stores GPS coordinates in SQLite, and displays saved points on a map using a heat-map style visualization.

## Features

- Tracks current GPS location
- Requests runtime location permission
- Saves latitude, longitude, and timestamp to SQLite
- Displays saved points on .NET MAUI Maps
- Adds translucent circles to represent heat-map density
- Includes a Demo Trail button for testing the heat-map view when GPS is unavailable on Windows
- Clear button removes stored points

## Technologies

- C#
- .NET MAUI
- SQLite
- .NET MAUI Maps

## Run Instructions

1. Open `LocationTracker.csproj` in Visual Studio.
2. Restore NuGet packages if Visual Studio asks.
3. Build the solution.
4. Run on an Android Emulator or Android phone for GPS testing.
5. Use Track to save real GPS points, or Demo Trail to show the heat-map visualization for screenshots.

## Notes

Windows Machine may not provide reliable GPS data. Android Emulator or a physical Android device is recommended for final testing.
