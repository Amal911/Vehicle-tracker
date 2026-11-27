# Running Vehicle Tracker locally

Stack: .NET 10 (LTS) · Angular 22 · Node 24 (LTS) · SQL Server 2022 Express (`.\SQLEXPRESS`)

## 1. One-time: Google Client ID

1. Go to https://console.cloud.google.com → create (or pick) a project.
2. **APIs & Services → OAuth consent screen**: choose *External*, fill in the app name and your email, and add yourself as a test user.
3. **APIs & Services → Credentials → Create credentials → OAuth client ID**
   - Application type: **Web application**
   - Authorised JavaScript origins: `http://localhost:4200` and `http://localhost`
   - No redirect URIs needed.
4. Copy the Client ID (ends with `.apps.googleusercontent.com`) into
   `backend/src/VehicleTracker.Api/appsettings.json` → `Google:ClientId`.

## 2. One-time: create the database

```powershell
cd "D:\Claude\Vehicle tracker\backend"
dotnet ef migrations add InitialCreate -p src/VehicleTracker.Infrastructure -s src/VehicleTracker.Api
dotnet ef database update -p src/VehicleTracker.Infrastructure -s src/VehicleTracker.Api
```

This creates the `VehicleTracker` database on `.\SQLEXPRESS` with all tables (Users, Vehicles, ServiceRecords, FuelLogs, VehicleDocuments, Expenses, Reminders, Attachments, RefreshTokens).

Whenever the data model changes later, run the same two commands with a new migration name.

## 3. Every time: start both apps (two terminals)

**Terminal 1 — API** (http://localhost:5299)
```powershell
cd "D:\Claude\Vehicle tracker\backend"
dotnet run --project src/VehicleTracker.Api
```

**Terminal 2 — Angular** (http://localhost:4200)
```powershell
cd "D:\Claude\Vehicle tracker\frontend\vehicle-tracker-web"
nvm use 24
npm start
```

Open http://localhost:4200. Angular forwards every `/api` call to the API (see `proxy.conf.json`), so there's no CORS setup.

## Tests

```powershell
cd "D:\Claude\Vehicle tracker\backend";  dotnet test
cd "D:\Claude\Vehicle tracker\frontend\vehicle-tracker-web";  npm test
```

## How sign-in works

1. The login page shows Google's button (Client ID comes from `GET /api/auth/config`).
2. Google returns an ID token → Angular posts it to `POST /api/auth/google`.
3. The API verifies it with Google, creates/updates the user, and returns a 60-minute access token. A 30-day refresh token is set as an httpOnly cookie.
4. On page reload or token expiry, Angular calls `POST /api/auth/refresh` automatically.

## Settings

| Setting | File | Notes |
|---|---|---|
| `ConnectionStrings:Default` | appsettings.json | `.\SQLEXPRESS`, Windows login |
| `Google:ClientId` | appsettings.json | From step 1 |
| `Jwt:Key` | appsettings.Development.json | Random dev key, already generated. Use a different secret in production. |
