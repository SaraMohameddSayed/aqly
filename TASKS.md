# Aqly — "My Second Brain" — Build Roadmap

Delivery model: one feature at a time. Each feature = architecture note → backend → frontend → wiring → verification. Nothing moves forward until confirmed.

## Phase 0 — Foundation (this delivery)
- [x] Clean Architecture solution skeleton (Domain / Application / Infrastructure / Persistence / Api)
- [x] Cross-cutting primitives: Result pattern, BaseEntity/BaseAuditableEntity, PaginatedList<T>, ApiResponse<T>
- [x] Global exception middleware, Serilog, CORS, rate limiting, secure headers, Swagger scaffolding in Program.cs
- [x] Angular workspace skeleton: standalone bootstrap, core/shared/features structure
- [x] i18n architecture (ngx-translate, instant switch, persisted, RTL/LTR auto-direction) + theme (dark/light) foundation
- [ ] (next turn) Wire actual DB connection string / first migration once Auth entities are approved

## Phase 1 — Identity & Auth
- ApplicationUser (extends IdentityUser<Guid>), roles (User, Admin)
- Register / Login / Logout / Refresh Token endpoints
- JWT (access + rotating refresh token, hashed & stored)
- Angular: auth feature (standalone), auth guard, jwt interceptor, token refresh flow, login/register pages

## Phase 2 — Idea Core Domain
- Idea, Category, Tag, IdeaTag entities + EF configurations + migration
- CRUD: Create / Edit / Delete / Archive / Restore / Favorite / Pin
- Angular: Ideas feature (list, create/edit form, card component)

## Phase 3 — Search, Filter, Sort, Pagination
- Full endpoint: search by title/content/tag/category, sort, paginate
- Indexes on Title, CreatedAt, CategoryId, IsArchived
- Angular: search bar + filter panel with debounced signals

## Phase 4 — Dashboard
- Aggregation endpoint: recent, favorites, pinned, archived count, this-month count, total
- Angular: dashboard widgets

## Phase 5 — Hardening
- Rate limiting policies per endpoint, output caching readiness, response compression
- Full FluentValidation coverage, ProblemDetails everywhere
- Accessibility pass, dark/light polish, RTL visual QA

## Phase 6 — AI-Ready Extension Points (design only, no impl yet)
- `IEmbeddingService`, `IVectorStore` interfaces in Application (no-op impl in Infrastructure)
- `IdeaRelationship` entity placeholder for mind-map
- `IAiSummarizer` interface stub
- Voice note / OCR upload slots in Idea attachment model

---
### Conventions
- Backend: Result<T> returned from Application handlers → mapped to ApiResponse<T>/ProblemDetails at API boundary.
- No entity ever returned directly from an endpoint — DTOs only.
- All new UI text goes into `assets/i18n/en.json` + `ar.json` — never hardcoded.
- Every list endpoint is paginated by default (max page size enforced).
