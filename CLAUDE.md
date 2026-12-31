# Surety Bond Tracker

A small, realistic practice project for learning C#/.NET, SQL Server and Azure by building and deploying it.
The owner is a senior engineer, strongest in Angular/TypeScript, with older C#, Java and C++.
Coach through each step; understanding matters more than speed. All data is made up.

Public repo: `vltechx/surety-bond-tracker` (MIT). The local folder is named `bond-tracker`.

## Domain

- **Principal** (the contractor who buys the bond): Id, Name, State, ApprovedLimit.
- **Bond**: Id, BondNumber (unique), Type (Bid, Performance, Payment), PrincipalId, Obligee, BondAmount, Premium, EffectiveDate, ExpiryDate, Status (Active, Expiring, Expired, Cancelled).
- **Business rule:** a new bond's BondAmount can't exceed its principal's ApprovedLimit. Return 400 with a clear message.
- **Report:** premium total and bond count by Type, plus bonds expiring in the next 30 days.
- **Daily job:** marks Active bonds that expire within 30 days as Expiring, and Active or Expiring bonds past their expiry date as Expired.

## Stack, in build order

1. ASP.NET Core Web API on .NET 10: controllers (not minimal APIs), DTOs, validation, OpenAPI document plus Scalar UI.
2. EF Core with SQL Server: code-first migrations, seed data (about 50 bonds).
3. Stored procedure `usp_BondSummaryByType` called from EF Core, and one indexed query for expiring bonds.
4. xUnit integration tests using `WebApplicationFactory`.
5. Local SQL Server in Docker for development. Set up before the first migration, because step 2 needs it.
6. Azure, one resource group: Azure SQL Database (free serverless offer), App Service F1 for the API, Azure Functions (.NET isolated worker, timer trigger) for the daily job.
7. GitHub Actions: build, test, deploy on push to main.
8. Angular app (latest, standalone components): bond list, bond form, report page.

Build and run everything locally first. Move to Azure only once the API and tests work.

**Stretch, only if asked:** Service Bus queue (API publishes BondCreated, a Function consumes it), Key Vault, managed identity to Azure SQL, Application Insights.

## Folder layout

```
SuretyBondTracker.slnx            solution file
src/SuretyBondTracker.Api/        controllers, services, DTOs
src/SuretyBondTracker.Data/       entities, DbContext, migrations (shared by the API and the Function)
src/SuretyBondTracker.Functions/  daily job
tests/SuretyBondTracker.Api.Tests/
sql/tuning/                       data load, measuring script and results for the tuning exercise
web/                              Angular app
```

The API is one project organised by folders. Only the database code is split out, because the Function shares it.

## Working rules

- Work in small steps, one at a time. Before each: 2-3 plain sentences on what and why. After each: show what changed, give the command to run, and **wait for an OK**.
- Prefer that the owner runs commands. Give the exact command and the expected output.
- Explain each new C#/.NET or Azure concept the first time it appears, by comparison with Angular, NgRx, Node/Express or Java/Spring Boot.
- Suggest a clear commit message after each working step. The owner runs the commit.
- Don't add features, packages or Azure services that weren't asked for. For judgment calls, give options and a recommendation, then let the owner choose.
- Keep this file up to date, including the status below.

## Code conventions

- A service layer sits between controllers and EF Core.
- Async all the way.
- Never return database entities from the API; use DTOs.
- Nullable reference types on.

## Secrets

Never put secrets or connection strings in code or git. Use user-secrets locally and App Service settings in Azure.

## SQL tuning

For the expiring-bonds query, show how to view the execution plan before and after adding the index, and have the owner note the numbers (logical reads as well as elapsed time).

## Azure

- Before creating anything: remind the owner to set a budget alert, and state the expected cost (should be $0 within free limits).
- Prefer Azure CLI commands the owner can read and run.
- At the end, show how to delete the resource group.
- Everything is in `rg-bond-tracker`, region **West US 3**: the trial account can't create SQL databases in most other US regions, and has no F1 quota in Central US.
- The server name and admin password are in `.env` (`AZURE_SQL_SERVER`, `AZURE_SQL_PASSWORD`). The admin login is `bondadmin`.
- The SQL firewall rule `my-mac` holds the owner's IP address. Update it when the address changes.
- The API's access restriction `my-mac` also holds the owner's IP address.
- GitHub Actions signs in as the managed identity `id-github-deploy` (OIDC, no stored password). The repo uses GitHub's immutable subject format, which includes the owner and repo IDs.
- The pipeline doesn't run migrations. Apply them to Azure by hand, before pushing code that needs them.

## Local environment

- Apple Silicon Mac. SQL Server images are amd64 only, so `docker-compose.yml` sets `platform: linux/amd64`.
- Start the database with `docker compose up -d --wait`. The `sa` password is in `.env` (ignored by Git; see `.env.example`).
- `dotnet-ef` is a local tool: run `dotnet tool restore` after cloning. Migrations live in `src/SuretyBondTracker.Data/Migrations`; run `dotnet ef` with `--project src/SuretyBondTracker.Data --startup-project src/SuretyBondTracker.Api`.
- Functions: `func start` in `src/SuretyBondTracker.Functions` (Core Tools come from npm). Needs Azurite from `docker-compose.yml`, the user-secrets shared with the API, and this untracked `local.settings.json`:
  `{ "IsEncrypted": false, "Values": { "AzureWebJobsStorage": "UseDevelopmentStorage=true", "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated" } }`
- Angular: `cd web && nvm use && npm start` (Node 24 from `web/.nvmrc`; the Functions tools stay on Node 22.16.0). `web/proxy.conf.json` sends `/api` to the local API on port 5010.
- To run the app as Azure does, on one address: `npm run build` in `web/`, then `dotnet run --project src/SuretyBondTracker.Api -- --webroot ../../web/dist/bond-tracker-web/browser` and open port 5010.
- Keep EF Core packages and `dotnet-ef` on the same 10.x version. EF Core 11 exists, so always pin the version when installing.

## When the project is done

Help write:
1. A two-sentence description to say in an interview.
2. A short README with a Mermaid architecture diagram: Angular → ASP.NET Core API on App Service → EF Core → Azure SQL, plus the timer Function.
3. Three likely interviewer questions with honest answers.

## Status

- [x] Toolchain checked
- [x] `.gitignore`, `LICENSE`, `CLAUDE.md`
- [x] Solution and API project
- [x] `Principal` and `Bond` models, Scalar UI at `/scalar` (Development only)
- [x] SQL Server 2022 in Docker (`docker-compose.yml`)
- [x] EF Core 10.0.16, `BondDbContext`, connection string `BondDb` in user-secrets
- [x] First migration (`InitialCreate`) created and applied
- [x] Seed data: `DevelopmentDataSeeder` runs at startup in Development and only fills an empty database
- [x] Bond endpoints: list, get by ID, create (`BondService` returns a `CreateBondResult`; the controller maps errors to 400 or 409)
- [x] Report: `usp_BondSummaryByType` called from EF Core at `GET /api/reports/bond-summary` (leaves out Cancelled bonds)
- [x] Expiring-bonds report at `GET /api/reports/expiring-bonds`
- [x] Tuning: record "before" numbers in `sql/tuning/RESULTS.md` (uses a separate `SuretyBondTracker_Tuning` database)
- [x] Tuning: filtered index `IX_Bonds_ExpiryDate_Open` (its filter must match the report's status condition)
- [x] Integration tests with `WebApplicationFactory` (`dotnet test`; needs the SQL Server container; recreates `SuretyBondTracker_Tests` on every run)
- [x] Database code moved to the shared `SuretyBondTracker.Data` project
- [x] Daily job as an Azure Function, running locally (rules in `BondStatusUpdater`, in the Data project)
- [x] Azure: account (free trial), budget alert, resource group, App Service plan F1, SQL Database with migrations applied
- [x] `EnableRetryOnFailure` in the API and the Function, because the free database pauses when idle
- [x] API live on `app-bond-tracker-180f85` with sample data, limited to the owner's IP address
- [x] Daily job live on `func-bond-tracker-180f85` (Flex Consumption, no Application Insights, so no logs in Azure)
- [x] GitHub Actions: `.github/workflows/deploy.yml` builds, tests and deploys on push to `main`
- [x] Angular pages: bond list, bond form (uses `GET /api/principals`), report; the list and report share `BondTable`
- [x] Angular hosting: the API serves the built files (one site, no CORS), and the pipeline builds and tests `web/`
- [x] Weather sample removed
