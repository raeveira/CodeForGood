# Code for Good Sales to Dev

<p align="center">
  <strong>Bring sales and development together around every deal.</strong>
  <br />
  A shared workspace for managing deals, requirements, modules, and conversations.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/status-in%20development-yellow?style=flat-square" alt="Project status: in development" />
  <img src="https://img.shields.io/badge/.NET-10.0-blue?style=flat-square" alt=".NET 10" />
</p>

<p align="center">
  <a href="#overview">Overview</a> ·
  <a href="#features">Features</a> ·
  <a href="#architecture">Architecture</a> ·
  <a href="#getting-started">Getting Started</a> ·
  <a href="#documentation">Documentation</a>
</p>

---

## Overview

Code for Good Sales to Dev is a web application for Sales and Developer teams to
collaborate on customer deals. It connects deal details and requirements with
requirement-specific chats and a reusable module library, keeping discussions
and decisions alongside the work they concern.

The application currently uses mock authentication;
it is intended for development and demonstration, not production use.

## Preview

<p align="center">
  <img src="application-screenshot.png" alt="Application interface preview" width="90%" />
</p>

## Features

| Feature | Description |
| --- | --- |
| Deals and statuses | Search deals by title or customer, sort and filter them, and change their status from Deal Information. |
| Requirements | Sales can create, update, and delete requirements associated with a deal. |
| Real-time chat | Discuss requirements in real time; older messages load when scrolling up. |
| Deadline requests | Developers can request a deadline in chat; Sales can adapt the deal and requirement deadlines. |
| Attention indicators | Deal and requirement badges highlight new items, messages, and pending deadline requests. |
| Module library | Developers can search, sort and filter reusable modules and add them to requirements. The library is paginated. |

## Technology Stack

| Category | Technology |
| --- | --- |
| Frontend | ASP.NET Core MVC, Razor views, JavaScript, CSS, Bootstrap |
| Backend | C#, ASP.NET Core 10, SignalR |
| Data | PostgreSQL, versioned SQL migrations |
| Infrastructure | Docker and Docker Compose |
| Testing | xUnit, optional PostgreSQL integration tests |

## Architecture

The application follows a layered structure:

- **Presentation** contains MVC controllers, Razor views, static assets, and the SignalR hub.
- **Application** contains entities, DTOs, service logic, and repository interfaces.
- **Infrastructure** implements the repository interfaces.

Controllers call application services, which use repository interfaces to access
data. SignalR notifies connected clients about chat changes. Application data
is persisted in PostgreSQL.

### Project Structure

```text
CodeForGood/
├── Application/         # Entities, services, DTOs, and interfaces
├── Infrastructure/      # Repository implementations
├── Presentation/        # MVC application, views, hub, and static assets
├── CodeForGood.slnx
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- Docker and Docker Compose (optional, for the container setup)
- PostgreSQL (required for the local .NET setup)

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/raeveira/CodeForGood.git
cd CodeForGood
```

**2. Restore and build**

```bash
dotnet restore CodeForGood.slnx
dotnet build CodeForGood.slnx
```

**3. Configure and run the application**

Create a PostgreSQL database. The development appsettings provide a local
connection without a password; configure credentials using .NET user secrets
or an environment variable. Do not commit credentials.

For the development PostgreSQL container, this PowerShell setup stores its
configured password in user secrets for both the application and tests:

```powershell
docker compose up -d postgres
$password = (docker compose exec -T postgres printenv POSTGRES_PASSWORD).Trim()
$connection = "Host=localhost;Port=5432;Database=CodeForGood;Username=postgres;Password=$password"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connection --project Presentation\Presentation.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connection --project Tests\CodeForGood.Tests.csproj
Remove-Variable password, connection
```

An existing PostgreSQL volume may have a different password from the container
environment; in that case, configure its actual password instead.

```bash
dotnet run --project Presentation --launch-profile http
```

Open [http://localhost:5224](http://localhost:5224). Alternatively, use the
`https` launch profile and open [https://localhost:7162](https://localhost:7162).

### Docker

For Production mode:

```bash
docker compose up --build
```

For Development mode:

```bash
docker compose -f docker-compose.yml -f docker-compose.dev.yml up --build
```

Open [http://localhost:8080](http://localhost:8080). Both configurations start
PostgreSQL and share its volume. Production uses the `public` schema without
seed data; Development uses the `development` schema and seeds it on first
creation. The schemas remain separate. Both configurations use the same
container names and ports, so switch between them rather than running them
simultaneously. Stop the containers with `docker compose down`.

## Configuration

| Setting | Description | Required |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Sets the ASP.NET Core environment; launch profiles and the Compose development override use `Development`, while default Compose uses `Production`. | No |
| `ASPNETCORE_URLS` | Sets the listening URLs; the container listens on port 8080. | No |
| `ConnectionStrings__DefaultConnection` | Overrides the PostgreSQL connection string. Compose supplies a connection with sample credentials; production can supply credentials through the environment or a secrets provider. | No |

The Compose file contains a development-only PostgreSQL password. Do not use
the sample credentials in production or commit real secrets. Replace the
Compose connection and PostgreSQL credentials through deployment-specific
configuration; changing PostgreSQL initialization variables does not update
credentials in an existing volume.
The base appsettings default to `127.0.0.1:5432`, database `CodeForGood`, and
user `CodeForGoodDbUser` for production, without a password. For password
authentication, provide a complete connection string through an environment
variable or secrets provider. `127.0.0.1` refers to the machine or container
running the application; override the host if PostgreSQL runs elsewhere.
Local development defaults to localhost with the `postgres` user and can be
overridden with user secrets.

### Database setup

Startup applies the ordered SQL files in `Infrastructure/Migrations` in a
transaction. Migration names and checksums are recorded in each schema; never
edit an applied migration, add a new numbered SQL file instead. Startup fails
if migration history is incompatible or a migration fails. Back up production
data before deploying migrations. The database must already exist, and the
configured user needs permission to create the schema and tables and apply
future migrations.

Development uses the `development` schema and loads
`Infrastructure/Migrations/seed_data.sql` once, when its migration history is first created.
Subsequent startups do not restore deleted or changed seed data. Every other
environment, including production, uses the `public` schema without sample
data. The schemas are isolated even when they share a database. Existing tables
without this application's migration history are not automatically adopted;
use a new database or migrate existing data separately. Deleting a deal deletes
its requirements and messages; deleting a requirement deletes its messages.

## Usage

1. Sign in as **Sales** or **Developer**. This is a mock role-based login and
   does not verify a password.
2. Select a deal and then a requirement to view its chat. Select a status and
   use **Change status** in Deal Information to update the deal.
   On mobile and intermediate-width screens, the deals list appears until a deal is selected; then use
   **Deals** and **Deal information** to open the side panels.
   You can also swipe inward from either screen edge to open its panel and
   outward to close it.
3. As a Developer, enter `/deadline YYYY-MM-DD` in a requirement chat to request
   a deadline. Sales can select **Adapt** to update the deal and requirement
   deadlines.
4. As a Developer, open **Modules** to manage the module library or add existing
   modules to a requirement. Remove a module from all requirements before deleting it.

The module library shows 12 modules per page. Its sort and integration filters
are saved in the browser; a newly created module is shown first immediately
after creation, even if it does not match the saved filter. Refreshing restores
the selected filter and sort. Exact module names must be unique (case-sensitive).
Chats initially load the latest
20 messages and fetch older messages as you scroll up. Sort and status filter
preferences and attention read state are stored in the browser; read state does
not sync across devices.

## Testing

Run the tests with:

```bash
dotnet test Tests/CodeForGood.Tests.csproj
```

PostgreSQL integration tests run by default and require an available test
server. They use the password-free localhost connection in
`Tests/appsettings.json`, overridden by the test project's user secrets.
`CFG_TEST_POSTGRES`, if set, overrides both; remove an old value before using
user secrets. The configured user must be allowed to create and drop databases;
each integration test creates and removes its own database. Use a test server,
not a production database server.
To collect line and branch coverage with the existing Coverlet collector:

```bash
dotnet test Tests/CodeForGood.Tests.csproj --collect:"XPlat Code Coverage"
```

## Documentation

- [Project structure and setup](#architecture)
- [Configuration](#configuration)
- [Usage](#usage)
- [Design document](Documents/design-document.md)
- [Technical design document](Documents/technical-design.md)
- [Database design](Documents/database-design.md)

## Roadmap

Potential areas for future work:

- Production-ready authentication.
- Update deal status changes in real time for other users.

## Contributing

1. Fork the repository and create a feature branch.
2. Make and test your changes.
3. Commit and push your branch.
4. Open a pull request.

For larger changes, consider opening an issue first.

## License

No project license is currently specified in the repository.
