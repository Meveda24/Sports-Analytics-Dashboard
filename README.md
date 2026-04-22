# Sports Analytics Dashboard

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512bd4)](https://dotnet.microsoft.com/download)
[![MAUI](https://img.shields.io/badge/UI-MAUI-blue)](https://dotnet.microsoft.com/en-us/apps/maui)
[![OpenAI](https://img.shields.io/badge/AI-OpenAI-green)](https://openai.com/)

This project is a full-stack sports analytics application that fetches real football data, stores it locally, and provides simple performance insights. It demonstrates how to build a data pipeline from an external API to a cross-platform mobile/desktop UI.

![App Screenshot](assets/dashboard.png)

## 🚀 Key Features

- **Real Data Sync**: Synchronizes live match data from API-Football (RapidAPI) to a local SQLite database.
- **AI-based Comments**: Generates short explanations about team performance using OpenAI API.
- **Performance Metrics**: Calculates "Power Scores" (weighted win-rate and score average) and "Form Trends".
- **Data Visualization**: Real-time charts for performance tracking using LiveCharts.

## 🧱 Project Structure

This project follows **Clean Architecture** to keep the business logic separated from the UI and Data layers.

- **Core**: Business logic and analysis (form, power score, stability calculations).
- **Data**: EF Core + SQLite persistence layer.
- **API**: Handles external API integration, JSON parsing, and database synchronization.
- **MAUI**: Cross-platform UI layer implemented with the MVVM pattern.

## 🛠 Technology Stack

- **Framework**: .NET 8 (C#)
- **UI Platform**: .NET MAUI (iOS, Android, Windows, macOS)
- **Database**: Entity Framework Core with SQLite
- **Intelligence**: OpenAI API (GPT-4o-mini)
- **Data Source**: RapidAPI (API-Football)
- **Charting**: LiveChartsCore

## 🧑‍💻 What I Learned

- Hands-on experience with **external APIs** and complex JSON parsing.
- Designing a simple **data pipeline** (External API -> Local DB -> UI).
- Implementing **custom analytics** (Trend, Form, and Stability calculations).
- Building **cross-platform UI** and managing state with the MVVM pattern in MAUI.

## ⚙️ Setup

1. **Clone the repo**
2. **Configure API keys**: In `SportsAnalytics.API`, copy `appsettings.Example.json` to `appsettings.json` and add your keys.
3. **Run API**:
   ```bash
   dotnet run --project SportsAnalytics.API
   ```
4. **Sync Data**: Open Swagger and use `POST /api/external/sync` to fill the database with real data.
5. **Run MAUI App**: Set `SportsAnalytics.MAUI` as your startup project and run (F5).

---
*Developed as a project to experiment with .NET MAUI and API integration patterns.*
