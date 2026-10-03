# WeatherApp

[![License: AGPL v3](https://img.shields.io/badge/License-AGPL_v3-blue.svg)](LICENSE)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078D6.svg?logo=windows&logoColor=white)](#)

A C# console application that automatically determines your geographic location via IP and fetches your current weather conditions along with a detailed 3-day forecast using the WeatherAPI.

---

## Features

- **Zero-Config Geolocation**: Uses `ip-api.com` to dynamically detect your latitude and longitude with no GPS permissions required.
- **Current Conditions**: Displays real-time temperatures, conditions, humidity, and "feels like" metrics.
- **3-Day Forecast**: Iterates over API forecast days to present upcoming temperatures, rain probability, and humidity.

---

## Quick Start

1. Set your WeatherAPI key as an environment variable:
   - Windows: `set WEATHER_API_KEY=your_key_here`
   - Linux/Mac: `export WEATHER_API_KEY=your_key_here`
2. Run `dotnet run` in the terminal to launch the app.

---

## Configuration Details

You must provide a `WEATHER_API_KEY` environment variable. The app automatically aborts and prints a warning if it is not detected upon boot. You can obtain a free key from `api.weatherapi.com`.

---

## Usage Guidelines

- Set the environment variable.
- Execute the application. The program requires no manual input.
- It will automatically fetch your IP, retrieve location data, hit the WeatherAPI endpoints, display current weather and the 3-day forecast, and then prompt to exit.

---

## Technical Documentation

For developers interested in directory structures, code architecture, or compilation guidelines, please refer to the **[Documentation.md](Documentation.md)** file.

---

## License

This project is licensed under the **GNU Affero General Public License Version 3 (AGPLv3)**. See the LICENSE file for details.
