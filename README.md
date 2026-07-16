# Hazard Report Web App (ASP.NET Core)

This is a small Razor Pages app that implements the hazard report form and saves entries to a local SQLite database using EF Core.

Setup

1. Install .NET SDK 7.0 or later.
2. Confirm the connection string in `appsettings.json` points to `hazardreports.db`.

Run the app:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 7.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Open `https://localhost:5001` to view the form.
# SMS
