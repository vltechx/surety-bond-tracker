# Surety Bond Tracker

A small web app for tracking surety bonds, built with ASP.NET Core, SQL Server, Azure and Angular. A surety bond is a guarantee that a contractor will meet an obligation, such as finishing a building project.

![Table of bonds with principal, amount, premium, expiry date and a colored status label](docs/images/bonds.png)

*The bond list, ordered by expiry date, with the status of each bond.*

> **Sample data only.** Everything shown here was created by the project's [data seeder](src/SuretyBondTracker.Api/Data/DevelopmentDataSeeder.cs). Every company and organization name is fictional.

**Live demo:** [app-bond-tracker-180f85.azurewebsites.net](https://app-bond-tracker-180f85.azurewebsites.net). Access is currently limited to approved IP addresses, so other visitors see a 403 error. The first load can be slow, because the free database pauses when idle.

## What it does

- **Lists bonds** with their principal (the contractor who buys the bond), obligee (the party it protects), amount, premium and status.
- **Creates bonds** and enforces the main business rule: a bond can't exceed its principal's approved limit.
- **Reports** the bond count and total premium by type, and the bonds that expire in the next 30 days.
- **Updates statuses daily.** A scheduled job marks bonds as Expiring in their last 30 days, and as Expired once they pass their expiry date.

## How it fits together

```mermaid
flowchart LR
    web["Angular app<br/>(in the browser)"] --> api["ASP.NET Core API<br/>Azure App Service"]
    api --> ef["EF Core<br/>(shared data project)"]
    job["Daily job<br/>Azure Functions timer"] --> ef
    ef --> db[("Azure SQL Database")]
```

The API also serves the built Angular files, so the whole app runs at one address.

## Tech stack

| Area | Technology |
|---|---|
| API | ASP.NET Core Web API on .NET 10, OpenAPI with Scalar UI |
| Data | EF Core 10 with code-first migrations, SQL Server 2022, one stored procedure |
| Web | Angular 22 with standalone components and signals |
| Daily job | Azure Functions (.NET isolated worker) |
| Tests | xUnit integration tests against a real SQL Server, Vitest for Angular |
| Hosting | Azure App Service, Azure SQL Database, Azure Functions |
| CI/CD | GitHub Actions: build, test and deploy on every push to `main` |

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download), [Docker](https://www.docker.com/products/docker-desktop/) and [Node.js 24](https://nodejs.org/). The commands are for a macOS or Linux terminal, starting in the repository folder.

**1. Start SQL Server.** Copy the settings file, then open `.env` and set a password of your own:

```bash
cp .env.example .env
```

```bash
docker compose up -d --wait sqlserver
```

**2. Save the connection string** in .NET user-secrets, which keeps it out of the repository:

```bash
source .env
dotnet user-secrets set "ConnectionStrings:BondDb" \
  "Server=localhost,1433;Database=SuretyBondTracker;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=True" \
  --project src/SuretyBondTracker.Api
```

**3. Create the database:**

```bash
dotnet tool restore
dotnet restore
dotnet ef database update --project src/SuretyBondTracker.Data --startup-project src/SuretyBondTracker.Api
```

**4. Start the API.** The first start adds 50 sample bonds:

```bash
dotnet run --project src/SuretyBondTracker.Api
```

**5. Start the Angular app** in a second terminal:

```bash
cd web
npm ci
npm start
```

Open <http://localhost:4200> for the app, or <http://localhost:5010/scalar> to try the API. The daily job is a separate project, and you don't need it to use the app.

### Run the tests

The API tests need the SQL Server container. They use their own database, so your local data isn't touched.

```bash
dotnet test
```

```bash
cd web
npm test -- --watch=false
```

## License

[MIT](LICENSE)
