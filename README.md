# PrimeScout

A mobile app for connecting athletes, coaches, scouts and parents. Athletes under 18 need a parent's consent before their account is unlocked.

**Roles:** Athlete, Coach, Parent, Scout, LeagueAdmin

## Tech stack

| Part | Technology |
|------|------------|
| Mobile app | React Native with Expo (run through Expo Go) |
| Backend | ASP.NET Core Web API, Entity Framework Core |
| Database | Microsoft SQL Server |
| Auth | JWT tokens, passwords hashed with BCrypt |
| API docs | Swagger |

## Running it locally

You need: SQL Server, SSMS, Visual Studio (with the ASP.NET workload), Node.js, VS Code, and the **Expo Go** app on your phone. Your phone and computer must be on the **same Wi-Fi**.

### 1. Create the database
1. Open SSMS and connect to your local SQL Server.
2. Open `Database/MyAppDb_schema.sql` (File, Open, File) and click **Execute**.
3. Refresh **Databases**. You should see `MyAppDb` with 24 tables. The tables are empty, so register a new user in the app.

### 2. Start the backend
1. Open the backend `.sln` file in Visual Studio.
2. Next to the green Play button, choose the **http** profile (not https or IIS Express).
3. Click **Play**. The backend listens on `http://0.0.0.0:5000`.
4. Allow it through Windows Firewall if asked.
5. Test it on the computer at `http://localhost:5000/swagger`, then on your phone's browser at `http://YOUR-IP:5000/swagger`.

To find your IP, run `ipconfig` and copy the **IPv4 Address** of your Wi-Fi adapter.

The database connection string is in the `OnConfiguring` method of the `PrimeScoutContext` class. It defaults to `Server=localhost;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True;`. If you connect to SQL Server with a different server name, change it there.

### 3. Start the app
1. In the frontend folder, copy `.env.example` to `.env`.
2. Set your own IP in it:
   ```
   EXPO_PUBLIC_API_URL=http://YOUR-IP:5000
   ```
   No spaces, and use `http`, not `https`.
3. In a terminal in the frontend folder:
   ```
   npm install
   npx expo start -c
   ```
4. Scan the QR code with Expo Go (Android: inside Expo Go; iPhone: with the Camera app).

If you change Wi-Fi networks your IP may change. Update `.env` and restart with `npx expo start -c`.

## Changes from the original school-hosted version

The project was originally hosted on the school's servers. These changes were made so it runs on its own:

1. **Database moved to a local SQL Server.** The structure (no data) was scripted from the school database and cleaned into `Database/MyAppDb_schema.sql`. It creates `MyAppDb` with 24 tables.
2. **Connection string changed** in the DbContext `OnConfiguring` method, from the school server to `Server=localhost;Database=MyAppDb;...`. The school server login was removed from the code.
3. **Swagger fix in `Program.cs`.** Two classes were both named `RespondToOfferDto` (in `ParentDtos` and `AthleteDtos`), which crashed Swagger. Adding this inside `AddSwaggerGen` fixed it:
   ```csharp
   options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
   ```
4. **Backend reachable from a phone.** In `launchSettings.json`, the `http` profile uses `applicationUrl` `http://0.0.0.0:5000`, and `app.UseHttpsRedirection();` is commented out in `Program.cs`, because phones reject the local development certificate.
5. **Frontend API address.** `EXPO_PUBLIC_API_URL` in `.env` used to point to a temporary ngrok link, which stops working when ngrok is closed. It now points to the developer's own computer. `.env` is not committed; use `.env.example` as the template.

## Security notes
- Passwords are hashed with BCrypt and never stored in plain text.
- Do not commit `.env` files, real connection strings or JWT secrets.

## Next steps
- Host the backend and database online (for example Azure App Service and Azure SQL) so the app works without a laptop.
- Move the connection string out of the code and into configuration or environment settings.
- Build the Android app with EAS Build and publish it on the Google Play Store.

