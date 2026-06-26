# TimTroProMax

TimTroProMax is an ASP.NET Core 8 rental listing application. It includes user authentication, listing search and posting, image uploads through Cloudinary, email verification and password reset flows, VNPay payments for VIP packages, and a Deepseek/OpenRouter-powered chat experience.

## Project Structure

```text
.
|-- BusinessObjects/              # Entity Framework Core models and migrations
|-- TimTroProMaxApplication/      # ASP.NET Core Razor Pages web app
|-- scripts/                      # Maintenance and security scripts
|-- .env.example                  # Environment variable template
|-- SECURITY.md                   # Secret handling notes
`-- TimTroProMax.sln              # Visual Studio solution
```

## Prerequisites

- .NET SDK 8.x
- SQL Server or Azure SQL-compatible database
- Optional service accounts for:
  - Cloudinary image upload
  - SMTP email sending
  - Google/Facebook OAuth
  - OpenRouter/Deepseek chat
  - VNPay sandbox or production payment gateway
  - Application Insights telemetry

## Configuration

Live credentials are intentionally not committed. Configure runtime values through your hosting platform, local environment variables, or ASP.NET Core user secrets.

ASP.NET Core maps double underscores to nested configuration keys:

```powershell
$env:ConnectionStrings__TimTroProMaxDB="Server=...;Database=...;User Id=...;Password=...;TrustServerCertificate=True"
$env:JwtSettings__SecretKey="replace-with-a-long-random-secret"
$env:Cloudinary__CloudName="..."
$env:Cloudinary__ApiKey="..."
$env:Cloudinary__ApiSecret="..."
```

See [.env.example](./.env.example) for the full list of required values. The checked-in `appsettings*.json` files only contain non-secret defaults and empty placeholders.

## Run Locally

Restore dependencies:

```powershell
dotnet restore .\TimTroProMax.sln
```

Build the solution:

```powershell
dotnet build .\TimTroProMax.sln
```

Run the web app:

```powershell
dotnet run --project .\TimTroProMaxApplication\TimTroProMaxApplication.csproj
```

The default launch profiles use:

- `http://localhost:5125`
- `https://localhost:5001`
- `http://localhost:5002`

## Database

The application uses Entity Framework Core with SQL Server. Configure `ConnectionStrings__TimTroProMaxDB` before running database-related commands.

If you are using the included migrations:

```powershell
dotnet ef database update --project .\BusinessObjects\BusinessObjects.csproj --startup-project .\TimTroProMaxApplication\TimTroProMaxApplication.csproj
```

## Security Check

Run the secret scanner before pushing or publishing:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\secret-scan.ps1
```

If a real credential was ever committed or shared, rotate it in the provider dashboard. Removing it from the current files does not invalidate exposed credentials.

## Deployment

GitHub Actions workflows are included under `.github/workflows`. Configure these repository secrets and variables before enabling deployment:

- `AZUREAPPSERVICE_CLIENT_ID`
- `AZUREAPPSERVICE_TENANT_ID`
- `AZUREAPPSERVICE_SUBSCRIPTION_ID`
- `AZURE_WEBAPP_NAME`
- `AZURE_WEBAPP_NAME_HCARE`

Application runtime secrets should be configured as Azure App Service application settings using the same double-underscore names shown in [.env.example](./.env.example).

## Notes

- Do not commit `.env`, local appsettings files, publish profiles, or generated secrets.
- Keep package dependencies updated. Current restore/build may report advisory warnings for vulnerable package versions.
- `wwwroot/uploads` is treated as runtime/user content and should not contain production-only private data.

