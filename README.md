# Prime Scout: Backend API

REST API for **Prime Scout**, a digital scouting platform that helps undiscovered South African athletes build verified profiles and be found by scouts and recruiters.

This is a group project (team of four). I designed and built the backend in this repository.



## The problem

Talented athletes in schools, township leagues and rural communities often go unseen because they have no access to professional scouting networks. They depend on physical tournaments, personal connections or social media videos, which give scouts no structured profiles and no verified statistics. High mobile data costs make uploading and sharing video even harder.

Prime Scout aims to give athletes a verified, structured profile and give scouts a single place to search for talent.

## Features

- **Authentication and authorization** with JWT and role-based access
- **Athlete profiles** with sport, position, verified statistics and career progression
- **Verification** of player statistics and match results by coaches and league administrators
- **Scout search** filtering athletes by sport, position, age, location and performance
- **Parental consent** and monitoring for minor athletes
- **Media uploads** for highlight videos and photos
- **Real-time communication** between scouts, athletes and coaches using SignalR
- **Notifications** for match updates and scouting interest
- **Secured Api endpoint, Athorization is required for http request and responses

**[Delete any feature above that is not implemented in the backend.]**

## Tech stack



| Language | C# |
| Framework | ASP.NET Core Web API (**.NET Core 8.0.0**) |
| Authentication | JWT bearer tokens |
| Real-time | SignalR |
| Database | **SQL Server** |
| Data access | **Entity Framework Core** |
| API documentation | Swagger |
| IDE | Visual Studio |

## Architecture

The API separates HTTP handling from business logic:


Client  →  Controllers  →  Services  →  [Data layer / Database]
                 ↘
                  SignalR Hubs (real-time messaging and notifications)


- **Controllers** receive requests, validate input and return structured responses using Data Transfare Objects.
- **Services** contain the business logic.
- **Hubs** handle real-time communication.

## User roles

| Role | What they can do |
| --- | --- |
| Athlete | Create and manage a profile, upload statistics and highlights, track scouting views |
| Coach | Verify player statistics, upload fixtures and results, recommend athletes |
| Scout | Search and filter athletes, review verified highlights, contact athletes or coaches |
| League Administrator | Validate match results and manage competition data |
| Parent / Guardian | Give consent for minor athletes and monitor their profile activity |

## Getting started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) **8.0.0** or later
- **DATABASE: SQL Server **
- Visual Studio 2026 

### Setup

1. Clone the repository

   ```bash
   git clone [REPO URL]
   cd [PROJECT FOLDER]
   ```

2. Check the settings in `appsettings.json`

   The values in `appsettings.json` (JWT key and connection string) are **local development values only**. They do not protect any live system. Change them if you want to use your own database or key.

3. Create the database

   **[Run the Migration to create the database to SQL SERVER(SSMS)]**

4. Run the API

   ```bash
   dotnet restore
   dotnet run
   ```

5. Open Swagger to explore and test the endpoints

   ```
   https://localhost:[PORT]/swagger
   ```

## API endpoints

Open Swagger for the full list. The main areas are:

| Area | endpoint | Description |
| --- | --- | --- |
| Auth | **[POST /api/auth/login]** | Log in and receive a JWT |
| Athletes | **[GET /api/athletes]** | List and filter athlete profiles |
| Matches | **[POST /api/matches]** | Upload match results |
| Media | **[POST /api/media]** | Upload highlight videos and photos |
| Consent | **[POST /api/consent]** | Parent or guardian consent |


Protected endpoints need the header:

```
Authorization: Bearer <your-jwt-token>
```

## Real-time (SignalR)

- Used for: **[messaging between scouts and athletes, match and scouting notifications]**

## Project structure

```
PrimeScout/
├── Controllers/     API endpoints
├── Services/        Business logic
├── Models/          Entities and DTOs
├── Hubs/            SignalR hubs
├── Data/            Database context
└── Program.cs       App startup and configuration
```

## Known issues and future improvements

- Zero-rated (data-free) access needs agreements with mobile network providers, so it is not part of this codebase
- Email notifications, PDF export and Excel export for reports
- Automated tests

## Author

**Rathogwa Mashudu Lucky**, Junior .NET Developer
[LinkedIn](https://www.linkedin.com/in/rathogwa-lucky) · rathogwalucky06@gmail.com
