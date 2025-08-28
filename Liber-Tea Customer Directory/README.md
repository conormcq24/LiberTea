# Customer Directory Application

## Project Overview
The Liber-Tea Customer Directory is a desktop application built using WPF and MVVM architecture pattern. MVVM was selected due to Desktop Application requirements and my familiarity with MVC Web Apps.

## How to run
1. Open Visual Studio
2. Open solution
3. Run the following command below
```
dotnet publish -c Release -r win-x64 
```
4. Navigate to publish folder
5. Click Liber-Tea Customer Directory application file

## System Requirements
- .NET 8.0 SDK
- .NET 8.0 Desktop Runtime
- Windows 10 or later
- SQLite database file (data.db) in project root directory (should be same folder as csproj file)
- Database file property "Copy to Output Directory" set to "Copy if Newer"

## Dependencies
- Microsoft.Data.Sqlite version 9.0.8
- CommunityToolkit.Mvvm version 8.4.0

## Note
The project is currently set up to have the database file within the project, this can of course be changed in the services/customerservice.cs file if you'd like to configure the connection string to reach somewhere else here

```
private readonly string connectionString = @"Data Source=data.db";
```