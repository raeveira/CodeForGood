# Design Document: Code for Good Sales to Dev

## 1. Purpose and scope

Code for Good Sales to Dev is a shared workspace where Sales and Developers can
organize customer deals, describe requirements, and discuss implementation.
Keeping the conversation attached to a requirement helps both roles find the
context behind a decision.

This document describes the current user-facing design. The screenshots were
captured from a local development instance with generated sample data; names,
dates, and message content can differ between runs.

## 2. Users and responsibilities

| User | Current responsibilities |
| --- | --- |
| Sales | Create, update, and delete deals and requirements; change deal status; participate in chats; adapt deadline requests. |
| Developer | View deals and requirements; change deal status; participate in chats and request deadlines; manage modules and associate them with requirements. |

Both roles can view deals and requirement conversations. The current login is a
role selector, not production authentication.

## 3. Screens and interactions

### 3.1 Sign in

![Sign-in screen with Sales and Developer roles](images/login.png)

The user selects Sales or Developer and chooses **Log In**. The password field
is disabled; no password is checked. The selected role controls the available
navigation and actions.

### 3.2 Deals and requirements

![Sales deal list, requirement cards, and deal information](images/deal-requirements.png)

- The left sidebar displays deal cards, their customer, status, estimated
  deadline, and any attention indicator. Users can sort and filter deals and
  resize the sidebar. Sales can create a deal.
- Selecting a deal displays its requirement cards in the center. Each card
  shows a title, description, type, priority, associated modules, and attention
  indicator. Sales can add, update, or delete requirements.
- **Deal Information** on the right shows the status, deadline, customer, and
  description. Both roles can select a status and choose **Change status**;
  Sales can also update or delete the deal. Status colors supplement the text.

### 3.3 Requirement chat

![Requirement conversation and information](images/requirement-chat.png)

Selecting a requirement opens its conversation. The header identifies the
requirement, its type, and its priority; the right panel shows the deal and
requirement information, including associated modules. The message composer
is at the bottom. New messages are delivered to connected viewers of the same
requirement; older messages are fetched when scrolling upward.

Developers can enter `/deadline YYYY-MM-DD`, or select the command suggestion
and use the date field, to request a deadline. Sales can use **Adapt** on a
pending request to update the deal's estimated deadline and the requirement's
deadline. Message deletion is restricted by author in the service.

### 3.4 Module library

![Developer module library](images/modules.png)

The Developer-only **Modules** page lists reusable modules as cards with their
integration complexity. It offers creation, editing, and deletion controls.
The complexity choices are **Plug and play**, **Configuration needed**, and
**Custom integration**. A module referenced by a requirement cannot be deleted
through the service. Developers can add and remove associated modules in a
requirement's information panel. The module list displays up to 12 items per page.

## 4. Main workflows

1. **Start a deal:** Sales signs in, creates a deal, and adds requirements.
2. **Discuss a requirement:** either role selects the deal and requirement,
   reads its messages, and sends a response.
3. **Request a deadline:** a Developer sends a deadline request; Sales reviews
   it and can adapt it. The request remains pending until adapted.
4. **Manage modules:** a Developer maintains the library and associates
   relevant modules with each requirement.
5. **Track progress:** either role changes the deal status using the dropdown.

## 5. Design conventions and constraints

- The layout uses a persistent header, a deal sidebar, central content, and an
  information panel. Cards, labels, and colored badges make summaries scannable.
- Status names remain visible alongside color; color is not the only indicator.
- Attention read state is saved per username in the browser. Opening a deal marks
  the deal as seen; opening a requirement marks its current events as seen.
  Pending deadline requests remain highlighted for Sales. Indicators are
  recalculated on navigation or reload.
- Sort and status-filter preferences are stored in the browser; a cookie mirrors
  the sort choice for server rendering.
- The project uses development data, which resets on application restart.
  Screenshot examples are not real customer data.

For implementation details, see the [technical design](technical-design.md).
