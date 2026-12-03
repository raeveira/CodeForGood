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

The application currently uses mock authentication and temporary data storage;
it is intended for development and demonstration, not production use.

## Preview

<p align="center">
  <img src="application-screenshot.png" alt="Application interface preview" width="90%" />
</p>

## Features

| Feature | Description |
| --- | --- |
| Deals and statuses | View deals, sort and filter them, and change their status from Deal Information. |
| Requirements | Sales can create, update, and delete requirements associated with a deal. |
| Real-time chat | Discuss requirements in real time; older messages load when scrolling up. |
| Deadline requests | Developers can request a deadline in chat; Sales can adapt the deal and requirement deadlines. |
| Attention indicators | Deal and requirement badges highlight new items, messages, and pending deadline requests. |
| Module library | Developers can manage reusable modules and add them to requirements. The library is paginated. |

## Technology Stack

| Category | Technology |
| --- | --- |
| Frontend | ASP.NET Core MVC, Razor views, JavaScript, CSS, Bootstrap |
| Backend | C#, ASP.NET Core 10, SignalR |
| Data | Database integration planned |
| Infrastructure | Docker and Docker Compose; PostgreSQL is included in Compose but not yet connected |
| Testing | No automated test project is currently included |

## Architecture

The application follows a layered structure:

- **Presentation** contains MVC controllers, Razor views, static assets, and the SignalR hub.
- **Application** contains entities, DTOs, service logic, and repository interfaces.
- **Infrastructure** implements the repository interfaces.

Controllers call application services, which use repository interfaces to access
data. SignalR notifies connected clients about chat changes. Data currently
resets when the application restarts; database integration is planned.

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

No database server is required for the local .NET setup.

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

**3. Run the application**

```bash
dotnet run --project Presentation --launch-profile http
```

Open [http://localhost:5224](http://localhost:5224). Alternatively, use the
`https` launch profile and open [https://localhost:7162](https://localhost:7162).

### Docker

```bash
docker compose up --build
```

Open [http://localhost:8080](http://localhost:8080). Compose also starts a
PostgreSQL container. Stop the
containers with `docker compose down`.

## Configuration

| Setting | Description | Required |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Sets the ASP.NET Core environment; launch profiles and Compose use `Development`. | No |
| `ASPNETCORE_URLS` | Sets the listening URLs; the container listens on port 8080. | No |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string supplied by Compose; not currently used by the application. | No |

The Compose file contains a development-only PostgreSQL password. Do not use
the sample credentials in production or commit real secrets.

## Usage

1. Sign in as **Sales** or **Developer**. This is a mock role-based login and
   does not verify a password.
2. Select a deal and then a requirement to view its chat. Select a status and
   use **Change status** in Deal Information to update the deal.
3. As a Developer, enter `/deadline YYYY-MM-DD` in a requirement chat to request
   a deadline. Sales can select **Adapt** to update the deal and requirement
   deadlines.
4. As a Developer, open **Modules** to manage the module library or add existing
   modules to a requirement. Remove a module from all requirements before deleting it.

The module library shows 12 modules per page. Chats initially load the latest
20 messages and fetch older messages as you scroll up. Sort and status filter
preferences and attention read state are stored in the browser; read state does
not sync across devices.

## Testing

There is currently no automated test project in the solution. To check that the
application compiles, run:

```bash
dotnet build CodeForGood.slnx
```

## Documentation

- [Project structure and setup](#architecture)
- [Configuration](#configuration)
- [Usage](#usage)
- [Design document](Documents/design-document.md)
- [Technical design document](Documents/technical-design.md)
- [Proposed database design](Documents/database-design.md)

## Roadmap

Potential areas for future work includes production-ready authentication.

## Contributing

1. Fork the repository and create a feature branch.
2. Make and test your changes.
3. Commit and push your branch.
4. Open a pull request.

For larger changes, consider opening an issue first.

## License

No project license is currently specified in the repository.
