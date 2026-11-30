# Technical Decisions

## SQL Server is retained

The supplied ABP solution uses `Volo.Abp.EntityFrameworkCore.SqlServer`, `UseSqlServer()`, and SQL Server/LocalDB connection strings. Per the project owner’s instruction, this foundation is retained rather than moving to PostgreSQL. Future migrations must target SQL Server.

## Project aggregate boundary

`Project` is the first aggregate root. Membership is a separate entity so user membership can be indexed and queried without embedding identity data in the aggregate. Activity, SLA, notification, and reporting entities will be introduced in their dedicated phases.

## Domain-driven enforcement

Project-code uniqueness and schedule validation are enforced in `ProjectManager`/`Project`, not Angular or controllers. The database unique index is the final concurrency safeguard for project codes.

## Notifications and SLA processing

These remain deferred to their dedicated phases. They will use durable records/background processing and idempotency keys; no email dispatch will occur inside HTTP request transactions.

## Frontend strategy

The project keeps the starter’s Angular 22 and ABP Angular 10.6.1 versions because the existing project is authoritative and no package changes were authorized. Feature routes use ABP authorization guards; backend application services remain the authority for access and business rules.

## Initial working-day calculation

Until configurable calendars and holiday records are introduced with SLA configuration, `WorkingDays` treats Friday and Saturday as weekend days. The calculation is intentionally centralized in `ProjectActivity`; it will be replaced by a calendar service without moving business logic to the frontend.

## Activity collaboration storage

Comments, attachment metadata, and history are independent activity-owned records. Attachment binary data will use the installed ABP database blob provider behind an authorization-checked API; only blob metadata is part of the activity schema.

## SLA idempotency

The SLA execution log has a database-level unique key for activity, reminder rule, and scheduled time. This is the final protection against duplicate dispatch when a monitoring worker is retried or multiple instances run concurrently.
