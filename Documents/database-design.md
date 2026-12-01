# Proposed Database Design: Code for Good Sales to Dev

## 1. Status and scope

This is a proposed relational design based on the current
[application entities](../Application/Entities). It is **not implemented**:
the application currently registers mock repositories and does not connect to
the PostgreSQL container in Docker Compose. Names, constraints, delete behavior,
and migrations need agreement before implementation.

## 2. Entity-relationship diagram

```mermaid
erDiagram
    DEAL ||--o{ REQUIREMENT : contains
    REQUIREMENT ||--o{ MESSAGE : has
    REQUIREMENT ||--o{ REQUIREMENT_MODULE : references
    MODULE ||--o{ REQUIREMENT_MODULE : referenced_by

    DEAL {
        uuid id PK
        text title
        text customer
        text description
        date estimated_deadline
        text status
        timestamp created_at
    }
    REQUIREMENT {
        uuid id PK
        uuid deal_id FK
        text title
        text description
        text type
        text priority
        date deadline "nullable"
    }
    MESSAGE {
        uuid id PK
        uuid requirement_id FK
        text author
        text text
        timestamptz sent_at
        date requested_deadline "nullable"
        boolean deadline_adapted
    }
    MODULE {
        uuid id PK
        varchar name
        text complexity
    }
    REQUIREMENT_MODULE {
        uuid requirement_id PK, FK
        uuid module_id PK, FK
    }
```

One deal has zero or more requirements; each requirement belongs to one deal.
A requirement has zero or more messages; each message belongs to one
requirement. Requirements and modules have a many-to-many association. The
proposed join table represents `Requirement.ModuleIds` and prevents duplicate
pairs.

## 3. Proposed tables

Unless stated otherwise, columns are required. Types below use PostgreSQL names.
Text lengths and additional constraints should be agreed before creating migrations.

| Table | Columns and purpose |
| --- | --- |
| `deal` | `id` UUID primary key; `title`, `customer`, `description` text; `estimated_deadline` date; `status` text; `created_at` timestamp. |
| `requirement` | `id` UUID primary key; `deal_id` UUID foreign key to `deal`; `title`, `description`, `type`, `priority` text; nullable `deadline` date. |
| `message` | `id` UUID primary key; `requirement_id` UUID foreign key to `requirement`; `author`, `text` text; `sent_at` timestamp with time zone; nullable `requested_deadline` date; `deadline_adapted` boolean. |
| `module` | `id` UUID primary key; `name` varchar(100); `complexity` text. The 100-character limit follows the current module input validation. |
| `requirement_module` | Composite primary key (`requirement_id`, `module_id`), each also a foreign key to its parent table. |

Suggested enum values are the exact C# enum names:

| Column | Values |
| --- | --- |
| `deal.status` | `TalkingStage`, `DiscussionStage`, `OpenForDevelopment`, `InDevelopment`, `AwaitingApproval`, `Completed`, `Archived` |
| `requirement.type` | `Functional`, `Technical`, `NonFunctional` |
| `requirement.priority` | `Low`, `Medium`, `High` |
| `module.complexity` | `PlugAndPlay`, `ConfigurationNeeded`, `CustomIntegration` |

Storing enum names is a proposal; the implementation should define stable
mapping and constraints rather than rely on display labels. Message authors are
currently strings, not user entities. User accounts and foreign keys for authors
are outside this entity-derived design and need a separate authentication design.

## 4. Constraints and indexing

- Foreign keys should prevent orphan requirements, messages, and module links.
  Decide explicitly whether deleting a deal or requirement cascades to its
  children, is restricted, or uses soft deletion; current mock repositories do
  not establish a database policy.
- Restrict deleting a referenced module to match the service's current rule.
- Consider a check ensuring `deadline_adapted` cannot be true without a
  `requested_deadline`. The application validates pending requests before
  adapting them.
- Index `requirement(deal_id)` for deal detail pages and
  `message(requirement_id, sent_at DESC, id DESC)` for chat history and latest
  message queries. Index `requirement_module(module_id)` for reference checks.
- Message pagination uses both time and ID. Verify that database UUID ordering
  and cursor comparison match the repository implementation, especially when
  timestamps are equal; otherwise update both sides to use one consistent order.
- `Message.SentAt` is created in UTC, while `Deal.CreatedAt` currently uses
  local `DateTime.Now`. Agree on a UTC migration and handling of existing
  timestamps before standardizing storage.

## 5. Implementation considerations

1. Choose a persistence library and map entities, enum values, and the join table.
2. Define migrations, foreign-key deletion rules, indexes, and data retention.
3. Replace mock repository registrations and configure a secure database
   connection; do not use development credentials in production.
4. Make deadline adaptation transactional across the deal, requirement, and
   message, and define concurrency behavior.
5. Add integration tests for constraints, pagination boundaries, concurrent
   updates, and persistence across restarts.
