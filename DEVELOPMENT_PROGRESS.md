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

## Next Phase

Activity management: activities, assignments, duration/deadline calculation, comments, history, and attachments.
