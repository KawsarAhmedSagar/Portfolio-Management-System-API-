# Portfolio Management – Backend

ASP.NET Core Web API (.NET 9) · Dapper · Oracle.ManagedDataAccess.Core · JWT.
Same structure as `IAMPLC-USER-MANAGEMENT-BACKEND`.

```
Controllers/   AuthController (api/auth), UserController (api/users)
Services/      AuthService, UserService  – all SQL lives here
DTOs/          request / response objects
Models/        UserInfo (UNIT.USER_INFO)
Helpers/       AESEncryption, TokenStore, DbQuery, NetworkConnection
Database/      SQL scripts for YOU to review and run (never run by the app)
```

## Run

```
dotnet restore portfolio-management-backend.sln
dotnet watch run
```
Runs on `http://localhost:5238` (User Management uses 5237).

## appsettings.json

`appsettings.json` is in `.gitignore`; `appsettings.Example.json` shows every key.

| Key | Value |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | schema UNIT (users, menus, login history) |
| `ConnectionStrings:InvestConnection` | schema INVEST (portfolio data – used from step 2) |
| `App:ProjectId` | ID of "Portfolio Management System" in `UNIT.PROJECTS` |
| `Encryption:Key` | **must be the same key as User Management's `AESEncryption.cs`**, or no password will match |
| `JwtSettings:SecretKey` | long random secret (32+ characters) |
| `NetworkShare:*` | employee photo share (`\\172.16.189.3\emp_images`) |

## CORS

Allowed frontend addresses are listed in `Program.cs` ("for test server" / "for live server"), the same style as the other IAMPLC APIs. Add the deployed frontend address there.

## Endpoints (step 1)

| Method | URL | Auth | Purpose |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | – | `{ userId, password, projectId }` → `{ token, userId, userName, passwordUpToDate }` |
| POST | `/api/auth/logout` | JWT | blacklist token, set `LOGINHISTORY.LOGOUTTIME` |
| POST | `/api/users/update-password` | JWT | own password only |
| GET | `/api/users/menus?userId=&projectId=` | JWT | own menu tree only |
| GET | `/api/users/project?projectId=` | JWT | project name for the top bar |
| GET | `/api/users/image/{file}` | JWT | employee photo |

## Differences from User Management (on purpose)

- No public `register` endpoint – users are created in User Management.
- Login checks `USER_PROJECT` access for this project (project ID from server config, not from the browser).
- A user can read only their own menus and change only their own password (checked against the JWT).
- AES key, JWT secret and share password are read from `appsettings.json`, not hard-coded.
- Login-history insert and the closing of the previous session run in one transaction.

## Publish

```
dotnet publish "PortfolioManagement.csproj" -c Release -o "<deployment folder>"
```
