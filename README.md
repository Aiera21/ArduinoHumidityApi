# IoT Humidity Sensor Monitoring API

A lightweight RESTful Web API and web interface for monitoring and managing agricultural/greenhouse humidity sensors. Built with modern .NET 9 and designed with IoT/Edge device constraints in mind.

## Key Features

- **Full Sensor Lifecycle (CRUD):** Add, view, update readings, and archive sensors.
- **Soft Delete / Archiving:** Disabled or decommissioned sensors are safely moved to an `archive` table without losing data history.
- **Input Validation & Safety:** Protection against invalid humidity ranges (0–100%), duplicate sensor names, and updates on inactive sensors.
- **Real-Time Web Dashboard:** Built-in web UI with live sensor status and automatic data polling every 5 seconds.

## Tech Stack & Architecture Choices

- **Backend:** C# / .NET 9.0 (ASP.NET Core Minimal API)
  - *Why Minimal API?* Provides high performance and minimal memory footprint, ideal for embedded devices and microservices.
- **Database & ORM:** SQLite with Entity Framework Core 9.0
  - *Why SQLite?* Standalone single-file database. Eliminates the overhead of a dedicated database server, making it perfect for Edge/IoT deployments (e.g., Raspberry Pi / Linux ARM).
  - *Migrations:* Fully managed schema evolution via EF Core Migrations.
- **Frontend:** Vanilla JavaScript, HTML5, CSS3
  - *Why Vanilla JS?* Zero external dependencies. Keeps the frontend extremely fast and lightweight without heavy framework bloat.

## API Endpoints Summary

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/garden` | Get all active sensors |
| `GET` | `/garden/{name}` | Get a specific sensor by name |
| `POST` | `/garden` | Register a new sensor |
| `PUT` | `/garden/{name}` | Update sensor humidity reading |
| `PATCH` | `/garden/{name}/status` | Pause / resume sensor activity |
| `DELETE` | `/garden/{name}` | Move sensor to archive (Soft Delete) |
| `GET` | `/archive` | Get all archived sensors |

## How to Run Locally

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.

### Steps

1. **Clone the repository:**
```bash
git clone https://github.com/Aiera21/ArduinoHumidityApi.git
cd ArduinoHumidityApi
```

2. **Apply database migrations:**
   This command will automatically create the local SQLite database (`garden.db`) with initial seed data.
```bash
dotnet ef database update
```

3. **Run the application:**
```bash
dotnet run
```

4. **Open in browser:**
   Navigate to `http://localhost:5000/` to access the Web UI, or test API endpoints directly.