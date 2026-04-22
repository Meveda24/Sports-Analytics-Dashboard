# 🏆 SportsAnalytics Pro: AI-Powered Intelligence Platform

![Dashboard Mockup](file:///C:/Users/gk247/.gemini/antigravity/brain/9b9349e1-70ff-47fa-9e4b-6b06b3f216ce/sports_analytics_dashboard_mockup_1776855421625.png)

> **"Data talks, but AI listens."**
> SportsAnalytics Pro is a high-performance, real-time sports intelligence platform that transforms raw match data into actionable insights using advanced analytics and OpenAI's GPT-4o.

---

## 🌟 Key Features

### 🤖 1. AI Sports Analyst
The platform doesn't just show numbers; it interprets them. Integrating **OpenAI GPT-4o**, our AI analyst evaluates team form, win rates, and dominance scores to provide professional, human-like strategy summaries.

### 🌐 2. Real-World Data Integration
Connecting directly to **API-Football (RapidAPI)**, the system synchronizes real-time match data, league standings, and historic scores into a local high-performance SQLite database.

### ⚡ 3. Advanced Dominance Metrics (Power Score)
Moving beyond basic win rates, we implemented a custom **Power Score** algorithm. It calculates a team's "Dominance Index" by weighting their Win Rate (70%) against offensive scoring efficiency (30%).

### 📉 4. Performance Trend Analysis
Leveraging **LiveCharts 2**, we provide dynamic visualizations of a team's performance over their last 5 games, identifying rising and falling trends with precision.

---

## 🛠 Tech Stack & Architecture

This project follows **Clean Architecture** principles to ensure scalability and maintainability.

- **Frontend**: `.NET MAUI` (Cross-platform Mobility)
- **Backend**: `ASP.NET Core 8 Web API`
- **Logic**: `C# .NET 8`
- **AI Brain**: `OpenAI API (GPT-4o)`
- **Data Source**: `RapidAPI - API Football`
- **Database**: `SQLite` with `Entity Framework Core`
- **Visualization**: `LiveChartsCore.SkiaSharpView`

---

## 🧠 How It Works (Complexity Simplified)

1. **The Sync Engine**: A dedicated `DataSyncService` pulls raw JSON from the external API, maps it to complex DTOs, and synchronizes it with the local SQLite data, automatically creating missing records.
2. **The Analytic Logic**: The `TeamService` performs statistical variance analysis to determine "Stability" and moving averages to determine "Form Status".
3. **The Presentation Tier**: The MAUI client provides a smooth, dark-mode experience with reactive data binding, ensuring the UI stays alive with the latest metrics.

---

## ⚙️ Setup & Installation

1. **Clone the Repo**:
   ```bash
   git clone https://github.com/your-username/SportsAnalytics.git
   ```
2. **Configure Secrets**:
   Open `appsettings.json` in the API project and add your keys:
   ```json
   "ApiSports": { "ApiKey": "YOUR_KEY" },
   "OpenAI": { "ApiKey": "YOUR_KEY" }
   ```
3. **Run the API**:
   ```bash
   dotnet run --project SportsAnalytics.API
   ```
4. **Launch Application**:
   Set `SportsAnalytics.MAUI` as your startup project and hit `F5`.

---

## 👨‍💻 Author
**[Your Name/Username]** - *Full Stack Developer & Sports Enthusiast*

---
*Built with ❤️ for the future of Sports Intelligence.*
