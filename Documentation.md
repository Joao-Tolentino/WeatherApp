# Developer & Technical Documentation

This document provides a technical guide to the **WeatherApp** application's architecture and execution.

---

## System Architecture

The application relies on dual external APIs (IP Geolocation and Weather Forecasting) processed asynchronously via `System.Text.Json`.

```mermaid
graph TD
    App[Main Method] -->|Fetch IP Location| LocationService
    LocationService -->|HTTP GET| IpApi[ip-api.com]
    IpApi -->|lat, lon| App
    App -->|Current & Forecast Requests| ApiRequest
    ApiRequest -->|HTTP GET| WeatherApi[api.weatherapi.com]
    WeatherApi -->|JSON Response| App
    App -->|Parse JsonDocument| Output[Console Render]
```

---

## Directory Structure & File Roles

```
.
├── main.cs             # Core application code containing API and Location services
├── WeatherApp.csproj   # C# Project definition
├── README.md           # General overview
└── Documentation.md    # Technical documentation
```

---

## Workflow

The execution flow of WeatherApp:
1. **Initialization**: Checks for `WEATHER_API_KEY` in `Environment`. Halts if absent.
2. **Action Trigger**: Calls `LocationService.GetLocationByIPAsync()`, falling back to London coordinates on failure.
3. **Processing**: Triggers `ApiRequest.GetDataAsync()` for both current weather and a 3-day forecast endpoint. Uses `JsonDocument` to traverse properties without complex strongly-typed models.
4. **Output Generation**: Prints parsed metrics (temperature, humidity, condition strings, and daily chances of rain) directly to the console.

---

## Launcher Compilation Guide

If you need to compile or run the WeatherApp executable, use the standard .NET CLI.

### Compilation or Execution Commands

Execute the following commands in order within your terminal:

```powershell
# Build for release
dotnet build -c Release

# Run directly during development
dotnet run
```
