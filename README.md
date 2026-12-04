# Ratoburn MES Demo

Visual Studio 2026 / C# / WPF / .NET Framework 4.8 / MVVM / MySQL.

Open Ratoburn.MES.sln on Windows, restore NuGet packages and build. Start in DEMO mode (virtual data). MySQL product mode requires a separately provisioned database and local connection settings. Never commit real credentials.

ClickOnce: use the ClickOnceLocal publish profile in Release mode. Automatic updates and manifest signing are disabled for local testing. Configure trusted signing and update location before production.

This is a demo, not a production-ready MES. Unimplemented menus show placeholders. MySqlConnector 2.3.7 requires a security review and update. Windows build and publish of this repository have not been independently verified.
