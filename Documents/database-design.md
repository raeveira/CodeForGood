# Database Design: Code for Good Sales to Dev

## 1. Scope

The application persists deals, requirements, modules, and messages in
PostgreSQL. The schema is defined by the
[initial SQL migration](../Infrastructure/Migrations/001_initial.sql);
the [application entities](../Application/Entities) are mapped by the
[infrastructure repositories](../Infrastructure/Repositories).

## 2. Entity-relationship diagram

```mermaid
erDiagram
    DEAL_STATUSES ||--o{ DEALS : status
    DEALS ||--o{ REQUIREMENTS : contains
    REQUIREMENT_TYPES ||--o{ REQUIREMENTS : type
    REQUIREMENT_PRIORITIES ||--o{ REQUIREMENTS : priority
    REQUIREMENTS ||--o{ MESSAGES : has
    REQUIREMENTS ||--o{ MODULES_REQUIREMENTS : references
    MODULES ||--o{ MODULES_REQUIREMENTS : referenced_by
    MODULE_COMPLEXITIES ||--o{ MODULES : complexity

    DEALS {
        uuid id PK
        varchar title
        varchar customer
        text description
        date estimated_deadline
        integer status FK
        timestamptz created_at
    }
    REQUIREMENTS {
        uuid id PK
        uuid deal_id FK
        varchar title
        text description
        integer type FK
        integer priority FK
        date deadline "nullable"
    }
    MESSAGES {
        uuid id PK
        uuid requirement_id FK
        varchar author
        text text
        timestamptz send_at
        date requested_deadline "nullable"
        boolean deadline_adapted
    }
    MODULES {
        uuid id PK
        varchar name
        integer complexity FK
    }
    MODULES_REQUIREMENTS {
        uuid module_id PK, FK
        uuid requirement_id PK, FK
    }
    DEAL_STATUSES {
        integer id PK
        varchar status
    }
    REQUIREMENT_TYPES {
        integer id PK
        varchar type
    }
    REQUIREMENT_PRIORITIES {
        integer id PK
        varchar priority
    }
    MODULE_COMPLEXITIES {
        integer id PK
        varchar complexity
    }
```

Each requirement belongs to one deal, and each message belongs to one
requirement. Requirements and modules have a many-to-many association through
`modules_requirements`, which represents `Requirement.ModuleIds` and prevents
duplicate pairs.

## 3. Tables and values

All columns are required unless noted. `varchar` columns below have a maximum
length of 255. Entity UUIDs default to `gen_random_uuid()` when not supplied.

| Table | Columns and purpose |
| --- | --- |
| `deals` | `id` UUID primary key; `title`, `customer` varchar; `description` text; `estimated_deadline` date; `status` integer foreign key to `deal_statuses`; `created_at` timestamptz, defaulting to `now()`. |
| `requirements` | `id` UUID primary key; `deal_id` UUID foreign key to `deals`; `title` varchar; `description` text; `type` and `priority` integer foreign keys to their lookup tables; nullable `deadline` date. |
| `messages` | `id` UUID primary key; `requirement_id` UUID foreign key to `requirements`; `author` varchar; `text` text; `send_at` timestamptz, defaulting to `now()`; nullable `requested_deadline` date; `deadline_adapted` boolean, defaulting to `false`. |
| `modules` | `id` UUID primary key; unique `name` varchar; `complexity` integer foreign key to `module_complexities`. |
| `modules_requirements` | Composite primary key (`module_id`, `requirement_id`); each column is also a foreign key to its parent. |
| `deal_statuses`, `requirement_types`, `requirement_priorities`, `module_complexities` | Integer primary keys and unique varchar names for the corresponding enum values. |
| `schema_migrations` | Migration `name` text primary key and `checksum` text, maintained separately in each schema by the migrator. |

Lookup IDs and names are inserted by the initial migration:

| Lookup table | IDs and values |
| --- | --- |
| `deal_statuses` | 1 `TalkingStage`, 2 `DiscussionStage`, 3 `OpenForDevelopment`, 4 `InDevelopment`, 5 `AwaitingApproval`, 6 `Completed`, 7 `Archived` |
| `requirement_types` | 1 `Functional`, 2 `Technical`, 3 `NonFunctional` |
| `requirement_priorities` | 1 `Low`, 2 `Medium`, 3 `High` |
| `module_complexities` | 1 `PlugAndPlay`, 2 `ConfigurationNeeded`, 3 `CustomIntegration` |

Deal status, requirement type, and priority enums are zero-based in C#; their
repositories add one when writing and subtract one when reading. Module
complexity values already match their database IDs. Authors are strings, not
foreign keys to user accounts.

## 4. Constraints and indexing

- Deleting a deal cascades to its requirements, their messages, and module
  links. Deleting a requirement cascades to its messages and module links.
- A module referenced by a requirement cannot be deleted; `ModuleService` also
  checks for references before deletion.
- The `messages_requirement_sent_idx` index covers
  (`requirement_id`, `send_at DESC`, `id DESC`). Chat pagination orders and
  compares both timestamp and UUID, including when timestamps are equal.
- Deal creation and message timestamps use UTC. Messages are created with
  microsecond precision to match PostgreSQL timestamps and pagination cursors.
- The database does not currently enforce a relationship between
  `requested_deadline` and `deadline_adapted`; pending request validation is
  handled by the application.

## 5. Migrations and environments

Startup applies embedded, numbered SQL migrations in order, within a
transaction and under an advisory lock. The migrator records names and
checksums in `schema_migrations` and fails on changed, missing, or incompatible
history. Add a new numbered migration rather than editing one already applied.

Development uses the `development` schema and runs
[seed_data.sql](../Infrastructure/Migrations/seed_data.sql) only when that
schema's migration history is first created. Seed chat authors are Sales or
Developer. Other environments, including production, use `public` without
sample data. Each schema has its own migration history; existing tables without
that history are not automatically adopted. The database and appropriate
permissions must exist before startup.

Deadline adaptation currently updates the deal, requirement, and message
through separate repository calls; it is not one database transaction.
See the [technical design](technical-design.md) and [README](../README.md)
for application flows and configuration.
