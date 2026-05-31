---
name: Technical Feedback
description: Technical corrections and gotchas — what to avoid or repeat
type: feedback
---

# Technical Feedback

<!-- Add entries as Claude makes mistakes or patterns are confirmed -->
<!-- Format:
Rule statement here.
**Why:** The reason this matters or what went wrong before.
**How to apply:** When and where this guidance kicks in.
-->

## Backend

<!-- Example:
Always use async/await for database calls — never .Result or .Wait().
**Why:** Synchronous DB calls caused thread pool starvation under load during testing.
**How to apply:** Any new controller action or service method that touches AppDbContext.
-->

## Frontend

<!-- Example:
Never use index as React key in lists that can be reordered or filtered.
**Why:** Caused stale state bugs in the task board when tasks were moved between columns.
**How to apply:** Any .map() rendering in board or list components.
-->

## Infrastructure

<!-- Example:
Always run `docker compose down -v` before `docker compose up --build -d` when changing DB schema.
**Why:** Old volumes retain the previous schema and migrations fail silently.
**How to apply:** Any task that involves Postgres migrations or schema changes.
-->
