# Technical Design: Code for Good Sales to Dev

## 1. Scope and current state

This document describes the current implementation and its principal data flows.
The [database design](database-design.md) is a proposal derived from the
entities, not a description of a deployed database or existing migrations.

## 2. Technology and structure

| Project | Responsibility | Main contents |
| --- | --- | --- |
| [Presentation](../Presentation) | HTTP, rendering, browser interactions, real-time delivery | ASP.NET Core MVC controllers, Razor views, view models, JavaScript, CSS, SignalR hub |
| [Application](../Application) | Business operations and domain data | Entities, enums, DTOs, services, service and repository interfaces |
| [Infrastructure](../Infrastructure) | Repository implementations | Mock repositories and dependency registration |

All three projects target .NET 10. `Presentation` references `Application` and
`Infrastructure`; `Infrastructure` references `Application`. At startup,
`Program.cs` registers MVC, cookie authentication, SignalR, and both layers'
dependencies. Application services are scoped; mock repositories are registered
as singletons. The current repositories do not persist data.

Razor renders the initial page and form posts return redirects. JavaScript
handles chat history, SignalR events, attention indicators, sorting preferences,
and modal behavior. Bootstrap and the SignalR browser client are loaded from a
CDN, so those features depend on the corresponding client scripts being reachable.

## 3. Example class diagram: send a message through the layers

The diagram focuses on an ordinary message, not the `/deadline` branch.
Arrows show dependencies or use; they do not imply ownership or a database.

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
    class MockMessageRepository {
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
    IMessageRepository <|.. MockMessageRepository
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
[MockMessageRepository.cs](../Infrastructure/MockMessageRepository.cs).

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
        +Delete()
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
The entity associations shown are logical relationships; current mock
repositories do not enforce database foreign keys.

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

`ModulesController` requires the Developer role and paginates the sorted module
list in pages of 12. `ModuleService` validates names and complexity and prevents
deleting a module referenced by a requirement. The mock delete implementation
currently clears the module's ID before attempting an update, so deletion should
be verified and corrected when implementing persistent storage.

Attention indicators use the latest incoming message ID per requirement and a
pending deadline flag. Read state and filters are stored in browser local
storage, with a cookie used for the selected sort. They are not shared across
devices.

## 6. Security, persistence, and deployment

- Cookie authentication currently accepts the selected Sales or Developer role
  without a password. It is a mock and must be replaced before production.
- MVC actions use authorization attributes and state-changing forms use
  antiforgery validation. A real user and access-control model is still needed.
- `docker-compose.yml` starts the web application and PostgreSQL, but the
  registered repositories are mocks and the PostgreSQL connection is not used.
  Compose credentials are for development only.
- Current data is process-local and is lost on restart. Multiple application
  instances would not share it. The deadline adaptation updates multiple objects
  without a database transaction; a persistent implementation should make the
  operation atomic.
- No automated test project is currently included. See the [README](../README.md)
  for build and startup commands.

## 7. Source references

- [Program.cs](../Presentation/Program.cs) and
  [dependency registration](../Application/DependencyInjection.cs)
- [HomeController.cs](../Presentation/Controllers/HomeController.cs),
  [ModulesController.cs](../Presentation/Controllers/ModulesController.cs),
  and [MessageHub.cs](../Presentation/Hubs/MessageHub.cs)
- [Application entities](../Application/Entities) and
  [services](../Application/Services)
- [Infrastructure repositories](../Infrastructure)
- [Chat client](../Presentation/wwwroot/js/message-chat.js) and
  [attention client](../Presentation/wwwroot/js/deals-attention.js)
