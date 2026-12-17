# IAMPLC Portfolio Management System (new, API based)

The new version of `amclinvanalysisandpfms`, built in the same style as the **User Management System**:

| Folder | What |
| --- | --- |
| `IAMPLC-PORTFOLIO-MANAGEMENT-BACKEND` | ASP.NET Core Web API (.NET 9), Dapper, Oracle, JWT |
| `IAMPLC-PORTFOLIO-MANAGEMENT-FRONTEND` | React 19 + MUI 7 (same look as User Management) |

## Step 1 (done): login

- Users, passwords, project access and menus come from the central tables in schema **UNIT**
  (`USER_INFO`, `PROJECTS`, `USER_PROJECT`, `MENU`, `USER_MENU`, `LOGINHISTORY`), the same tables
  the User Management System uses. Users are created and given access **in User Management**;
  this app has no register / user-admin screens.
- Login also checks that the user has access to the Portfolio project (`USER_PROJECT`).
- After login: dashboard shell with the left menu (from `UNIT.MENU`), user photo, session timer,
  dark mode, logout, forced password change when `PASS_CHANGE_DATE` is empty.

## First-time setup

1. **Database (you run it, on TEST first):**
   `IAMPLC-PORTFOLIO-MANAGEMENT-BACKEND/Database/01_register_portfolio_project.sql`
   adds the project row in `UNIT.PROJECTS`. Note the new project ID.
2. **Give yourself access** in the User Management System (project access for the new project).
3. **Backend:** fill in `appsettings.json` (DB passwords, the same AES key as User Management,
   a JWT secret, the project ID, image-share login). Then:
   ```
   cd IAMPLC-PORTFOLIO-MANAGEMENT-BACKEND
   dotnet restore portfolio-management-backend.sln
   dotnet watch run          (runs on http://localhost:5238)
   ```
4. **Frontend:** set `PROJECT_ID` in `src/config.js` (same number). Then:
   ```
   cd IAMPLC-PORTFOLIO-MANAGEMENT-FRONTEND
   npm install
   npm start                 (opens http://localhost:3000)
   ```
   For another API address create `.env` from `.env.example`.

## Next steps (one module at a time)

Masters (fund, company, sector) → market price upload → howla → transaction posting →
balance update → snapshot (PFOLIO_BK) → corporate actions & dividend → non-listed → demat →
limit / pay-in files → reports. Each module adds: backend `Controllers/` + `Services/` + `DTOs/`,
frontend `src/api/` + `src/pages/` + an entry in `src/pages/menuPages.js`, and a `UNIT.MENU` row
(SQL script for you to run).

Database rule: Claude never changes the database. Any SQL is delivered as a script for you to review and run.
