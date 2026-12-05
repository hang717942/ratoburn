# Ratoburn MES Demo

Visual Studio 2026 / C# / WPF / .NET Framework 4.8 / MVVM / MySQL.

Open Ratoburn.MES.sln on Windows, restore NuGet packages and build. Start in DEMO mode (virtual data). MySQL product mode requires a separately provisioned database and local connection settings. Never commit real credentials.

ClickOnce: use the ClickOnceLocal publish profile in Release mode. Automatic updates and manifest signing are disabled for local testing. Configure trusted signing and update location before production.

This is a demo, not a production-ready MES. Unimplemented menus show placeholders. MySqlConnector 2.3.7 requires a security review and update. Windows build and publish of this repository have not been independently verified.

## Stacker dashboard

Windows: open Ratoburn.MES.sln; the KPI and process-monitoring screens show four animated demo stackers. Android: open Mobile/Ratoburn.Mobile/Ratoburn.Mobile.csproj with the .NET 10 MAUI Android workload installed. The dashboard and process tabs show the same shared demo model. Stackers are locally simulated on both clients; the API endpoint /api/stackers is available for future integration. Quantities and rates are illustrative, not measured. No PLC control is implemented. Windows and Android builds remain unverified.
