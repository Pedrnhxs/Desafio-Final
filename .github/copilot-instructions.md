# GitHub Copilot instructions for Sprint3 API

Purpose: provide focused guidance for AI coding agents to be immediately productive in this repository.

- **Quick start**
  - Configure DB: edit `appsettings.json` -> `ConnectionStrings:DefaultConnection` (MySQL). See [appsettings.json](Sprint3/appsettings.json).
  - Ensure EF tools: `dotnet tool install --global dotnet-ef` (if not installed).
  - Apply migrations: run `dotnet ef database update` from the project folder (or use Package Manager Console `Update-Database`). Migrations live in `Migrations/`.
  - Build & run: from the project folder run `dotnet build` then `dotnet run` (or open solution in Visual Studio and F5). Swagger is available in Development.

- **Big-picture architecture**
  - Layered design: Controllers -> Services -> Repositories -> Data (EF DbContext) -> Models/DTOs.
  - DI registrations are centralized in `Program.cs` (services and repositories registered with `AddScoped`). See [Program.cs](Sprint3/Program.cs).
  - Data access uses EF Core with `AppDbContext` (`Data/AppDbContext.cs`) and MySQL (`UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))`).

- **Key patterns & conventions (project-specific)**
  - Portuguese naming: classes, DTOs and messages are in Portuguese (e.g., `Aluno`, `Professor`, `Nota`). Follow existing naming/style.
  - DTO separation: `DTOs/Request` for input payloads and `DTOs/Response` for output shapes. Services return `Response` DTOs (not entities).
  - Repository contract: repositories provide CRUD + `SalvarAlteracoes()` which returns `bool` (important when implementing changes).
  - Services map entities -> response DTOs (e.g., `MapearParaResponse`) and contain business logic (average calculation, status).
  - Controllers use attribute routing and provide `ProducesResponseType` annotations for status codes.

- **Authentication & authorization**
  - JWT-backed auth configured in `Program.cs` and `appsettings.json` under `JwtSettings` (SecretKey, Issuer, Audience, ExpirationInMinutes).
  - `AuthController` issues tokens using hard-coded test accounts (for local/dev):
    - `admin@sprint3.com` / `123456` -> role `Admin`
    - `professor@sprint3.com` / `123456` -> role `Professor`
    - `aluno@sprint3.com` / `123456` -> role `Aluno`
  - Endpoints enforce role-based authorization via `[Authorize(Roles = "Admin,Professor,Aluno")]` attributes. Use these exact role strings when creating tokens in tests.
  - Swagger includes a Bearer security definition; include `Authorization: Bearer <token>` when testing secured endpoints.

- **Database & models**
  - `AppDbContext` exposes DbSets: `Alunos`, `Professores`, `Notas`, `Disciplinas`.
  - Models use data annotations and `[Table]` attributes (check `Models/*`). Repositories often include `Include(...)` to eager-load navigation collections (e.g., `Notas`).

- **Static files / frontend**
  - The app serves `wwwroot` and falls back to `index.html` via `MapFallbackToFile("index.html")`. Frontend assets live in `wwwroot/` and are served by the API.

- **Development notes / gotchas**
  - The project uses MySQL; if using SQL Server, update `Program.cs` and packages accordingly.
  - Tokens are generated from configuration values in `appsettings.json`. Keep `SecretKey` length > 32 for HMAC-SHA256.
  - `AuthController` is a simple dev stub (hard-coded users) — replace with a proper user store for production.
  - `SalvarAlteracoes()` pattern: some repository methods (e.g., `Adicionar`) do not call `SaveChanges` immediately; callers must call `SalvarAlteracoes()` and check its boolean result.

- **Files to inspect when making changes**
  - `Program.cs` — DI, Swagger, JWT, DB provider
  - `Data/AppDbContext.cs` — DbSets and EF config
  - `Controllers/*` — routing and authorization patterns (see `AlunoController.cs` for full example)
  - `Services/Implementations/*` — business logic and DTO mapping (e.g., `AlunoService.cs`)
  - `Repositories/Implementations/*` — EF queries and Save pattern (e.g., `AlunoRepository.cs`)
  - `DTOs/Request` and `DTOs/Response` — input/output contract conventions

If any section is unclear or you want more examples (e.g., common PR changes, testing scripts, or recommended linters/formatters), tell me which area to expand.
