# Development Progress

## Phase 1 — Foundation and Project Management

- [x] Inspected the ABP layered starter solution and recorded its technology baseline.
- [x] Confirmed SQL Server remains the selected data provider.
- [x] Added project shared enums, error codes, localization keys, and permission definitions.
- [x] Added the `Project` aggregate, `ProjectMember` entity, and `ProjectManager` domain service.
- [x] Added EF Core model mappings, unique project-code/member indexes, and default repositories.
- [x] Added secured project CRUD and project-member application-service contracts.
- [x] Added an authorization-aware Angular Projects route and feature-shell page.
- [x] Generated the `AddProjectManagement` SQL Server migration.
- [ ] Generate Angular API proxies and replace the feature shell with the CRUD screens after a successful backend build.
- [x] Added domain unit coverage for project code/date invariants.
- [ ] Add application authorization and EF Core integration coverage.

## Phase 2 — Activity Management

- [x] Added activity, assignment, duration-unit, status, and completion-rule domain concepts.
- [x] Added project-state validation, unique activity codes, deadline calculation, progress validation, and completion-rule enforcement.
- [x] Added secured activity CRUD, assignment, progress, and completion APIs.
- [x] Added SQL Server persistence mappings and the `AddActivityManagement` migration.
- [x] Added an authorization-aware Angular Activities feature entry point.
- [x] Added durable comment, attachment-metadata, and immutable activity-history entities.
- [x] Added the `AddActivityCollaboration` SQL Server migration.
- [ ] Expose comment, attachment-upload, and timeline APIs/UI after blob-container policy is configured.
- [ ] Replace frontend feature shells with generated API clients and complete CRUD screens.

## Next Phase

SLA management: policy-management API/UI, reminder scheduling, notification outbox, and the idempotent monitoring worker.

## Phase 3 — SLA Foundation

- [x] Added SLA policy, reminder-rule, trigger, recipient, and execution-status domain concepts.
- [x] Added durable execution logs with a unique activity/rule/scheduled-time idempotency constraint.
- [x] Added the `AddSlaManagement` SQL Server migration.
- [ ] Add policy-management application services and UI.
- [ ] Add background monitoring and notification dispatch integration.

## Frontend and dashboard increment

- [x] Replaced the Projects feature shell with API-backed list/create/edit/delete operations.
- [x] Replaced the Activities feature shell with an API-backed list.
- [x] Added the management-dashboard aggregate API.
- [ ] Add dashboard charts, role-specific views, and API-backed activity create/edit/delete screens.
