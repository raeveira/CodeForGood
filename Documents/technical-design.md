# Technical Design: Code for Good Sales to Dev

## 1. Scope and current state

This document describes the current implementation and its principal data flows.
The [database design](database-design.md) describes the PostgreSQL schema,
relationships, and migrations.

## 2. Technology and structure

| Project | Responsibility | Main contents |
| --- | --- | --- |
| [Presentation](../Presentation) | HTTP, rendering, browser interactions, real-time delivery | ASP.NET Core MVC controllers, Razor views, view models, JavaScript, CSS, SignalR hub |
| [Application](../Application) | Business operations and domain data | Entities, enums, DTOs, services, service and repository interfaces |
| [Infrastructure](../Infrastructure) | Persistence and database setup | PostgreSQL repositories, SQL migrations, development seed, and dependency registration |

All three projects target .NET 10. `Presentation` references `Application` and
`Infrastructure`; `Infrastructure` references `Application`. At startup,
`Program.cs` registers MVC, cookie authentication, SignalR, and both layers'
dependencies. Application services and PostgreSQL repositories are scoped; a
shared Npgsql data source supplies connections. The repositories persist
application entities in PostgreSQL.

Razor renders the initial page and form posts return redirects. JavaScript
handles chat history, SignalR events, attention indicators, sorting preferences,
and modal behavior. Bootstrap and the SignalR browser client are loaded from a
CDN, so those features depend on the corresponding client scripts being reachable.

## 3. Example class diagram: send a message through the layers

The diagram focuses on an ordinary message, not the `/deadline` branch.
Arrows show dependencies or use, rather than ownership.

```mermaid
classDiagram
    direction LR
    class DealDetailsView {
        +POST SendMessage(dealId, requirementId, messageText)
    }
    class HomeController {
        +SendMessage(dealId, requirementId, messageText) Task~IActionResult~
    }
    class IMessageService {
        <<interface>>
        +SendMessage(requirementId, author, text) MessageResponseDto
    }
    class MessageService {
        +SendMessage(requirementId, author, text) MessageResponseDto
    }
    class Message {
        +Create(requirementId, author, text) Message
    }
    class IMessageRepository {
        <<interface>>
        +Add(message)
    }
    class MessageRepository {
        +Add(message)
    }
    class MessageResponseDto
    class MessageHub
    class HubContext {
        <<SignalR>>
        +Clients.Group(groupName).SendAsync(event, message)
    }
    DealDetailsView --> HomeController : form POST
    HomeController --> IMessageService : sends
    IMessageService <|.. MessageService
    MessageService --> Message : creates
    MessageService --> IMessageRepository : adds
    IMessageRepository <|.. MessageRepository
    MessageService --> MessageResponseDto : returns
    HomeController --> HubContext : broadcasts
    HubContext ..> MessageHub : hub type
```

1. The requirement view posts `dealId`, `requirementId`, and message text to
   `HomeController.SendMessage`, with an antiforgery token.
2. The controller checks that the deal and requirement exist and belong together.
   It derives the author from the signed-in identity. Empty text redirects
   without sending; commands are validated separately.
3. `IMessageService.SendMessage` creates a `Message`, adds it via
   `IMessageRepository`, and returns a DTO.
4. The controller broadcasts `MessageReceived` to the requirement's SignalR
   group, then redirects to the requirement page. The client renders the received
   message using DOM text nodes rather than interpreting message text as HTML.

See [HomeController.cs](../Presentation/Controllers/HomeController.cs),
[MessageService.cs](../Application/Services/MessageService.cs), and
[MessageRepository.cs](../Infrastructure/Repositories/MessageRepository.cs).

## 4. Application-layer class diagram

This diagram summarizes the application layer's main types and dependencies;
only representative operations are shown. IDs represent associations rather
than object navigation properties.

```mermaid
classDiagram
    class Deal {
        +Guid Id
        +string Title
        +string Customer
        +string Description
        +DateOnly EstimatedDeadline
        +EDealStatus Status
        +DateTime CreatedAt
        +ChangeStatus(status)
        +UpdateDetails(...)
    }
    class Requirement {
        +Guid Id
        +Guid DealId
        +string Title
        +string Description
        +ERequirementType Type
        +ERequirementPriority Priority
        +IReadOnlyList~Guid~ ModuleIds
        +DateOnly? Deadline
        +UpdateDetails(...)
        +UpdateModules(moduleIds)
        +UpdateDeadline(deadline)
    }
    class Message {
        +Guid Id
        +Guid RequirementId
        +string Author
        +string Text
        +DateTime SentAt
        +DateOnly? RequestedDeadline
        +bool DeadlineAdapted
        +Create(...)
        +CreateDeadlineRequest(...)
        +AdaptDeadline()
    }
    class Module {
        +Guid Id
        +string Name
        +EIntegrationComplexity Complexity
        +Update(...)
    }
    class IDealService
    <<interface>> IDealService
    class IMessageService
    <<interface>> IMessageService
    class IRequirementService
    <<interface>> IRequirementService
    class DealService
    class MessageService
    class RequirementService
    class ModuleService
    class IDealRepository
    <<interface>> IDealRepository
    class IMessageRepository
    <<interface>> IMessageRepository
    class IRequirementRepository
    <<interface>> IRequirementRepository
    class IModuleRepository
    <<interface>> IModuleRepository
    class DealResponseDto
    class MessageResponseDto
    class MessagePageResponseDto
    class RequirementResponseDto

    IDealService <|.. DealService
    IMessageService <|.. MessageService
    IRequirementService <|.. RequirementService
    DealService --> IDealRepository
    MessageService --> IMessageRepository
    RequirementService --> IRequirementRepository
    RequirementService --> IModuleRepository
    ModuleService --> IModuleRepository
    ModuleService --> IRequirementRepository
    IDealRepository ..> Deal
    IMessageRepository ..> Message
    IRequirementRepository ..> Requirement
    IModuleRepository ..> Module
    DealService ..> DealResponseDto
    MessageService ..> MessageResponseDto
    MessageService ..> MessagePageResponseDto
    RequirementService ..> RequirementResponseDto
    Deal "1" <-- "0..*" Requirement : DealId
    Requirement "1" <-- "0..*" Message : RequirementId
    Requirement "0..*" ..> "0..*" Module : ModuleIds
```

`ModuleService` is a concrete service rather than an interface-based service.
The associations shown are represented by foreign keys and a join table in
PostgreSQL.

## 5. Important behavior

### Deals and requirements

`DealService` manages deals via `IDealRepository`. The status dropdown submits
an enum value to `HomeController.ChangeStatus`; the controller checks that the
status is defined and the deal exists. `Deal.ChangeStatus` also validates the
enum. Any defined status may currently be selected directly. Updating deal
details is rejected when the deal is `Completed`.

Sales-only controller actions create, update, and delete deals and requirements.
`RequirementService` maps requirements and their module IDs into response DTOs.
Module selections are deduplicated and validated against the module repository.

### Chat, history, and deadlines

- `MessageHub` is authorized and joins a connection to a group named for an
  existing requirement. The controller broadcasts sends, deletions, and deadline
  adaptations to that group.
- The initial chat retrieves up to 20 messages. Older pages are fetched through
  `LoadOlderMessages` using `(SentAt, Id)` as a descending cursor. The service
  requests one extra record to determine `HasMore`; the browser prepends older
  records while preserving scroll position.
- Deadline commands require the Developer role and a current or future date.
  Adaptation requires Sales, a pending request, and a deal that is not completed.
  It updates the deal deadline, requirement deadline, and request state.
- The browser client attempts automatic reconnection. Events missed while
  disconnected are not explicitly replayed; reloading retrieves current state.

### Modules and attention

`ModulesController` requires the Developer role and searches, sorts, filters and
paginates the module list in pages of 12. The sort and complexity filter are
saved in cookies. A newly created module is temporarily shown first, regardless
of the saved filter. `ModuleService` validates names and complexity, rejects
duplicate module names, and prevents
deleting a module referenced by a requirement. The database also prevents
deleting a referenced module.

Attention indicators use the latest incoming message ID per requirement and a
pending deadline flag. Read state and filters are stored in browser local
storage, with a cookie used for the selected sort. They are not shared across
devices.

## 6. Security, persistence, and deployment

- Cookie authentication currently accepts the selected Sales or Developer role
  without a password. It is a mock and must be replaced before production.
- MVC actions use authorization attributes and state-changing forms use
  antiforgery validation. A real user and access-control model is still needed.
- `docker-compose.yml` starts the web application in Production mode and
  PostgreSQL, and supplies a connection string. `docker-compose.dev.yml`
  overrides the application environment to Development. Compose credentials
  are for development only and must be replaced for deployment.
- Startup applies ordered SQL migrations transactionally with an advisory lock
  and records checksums per schema. Development uses `development` and seeds
  sample data on first creation; other environments use `public` without
  sample data. The database must exist and the connection string must be
  configured before startup.
- PostgreSQL data persists across restarts. Deleting a deal cascades to its
  requirements, messages, and module links; deleting a requirement cascades to
  its messages and module links.
- Deadline adaptation updates the deal, requirement, and message through
  separate repository calls and is not atomic across those changes.
- The xUnit test project includes PostgreSQL integration tests that run by
  default and require a configured test server. See the [README](../README.md)
  for configuration, build, startup, and test commands.

## 7. Source references

- [Program.cs](../Presentation/Program.cs) and
  [dependency registration](../Infrastructure/DependencyInjection.cs)
- [HomeController.cs](../Presentation/Controllers/HomeController.cs),
  [ModulesController.cs](../Presentation/Controllers/ModulesController.cs),
  and [MessageHub.cs](../Presentation/Hubs/MessageHub.cs)
- [Application entities](../Application/Entities) and
  [services](../Application/Services)
- [Infrastructure repositories](../Infrastructure/Repositories),
  [migrations](../Infrastructure/Migrations), and
  [database migrator](../Infrastructure/Data/DatabaseMigrator.cs)
- [Chat client](../Presentation/wwwroot/js/message-chat.js) and
  [attention client](../Presentation/wwwroot/js/deals-attention.js)
