# Aqly — My Second Brain

Personal idea vault SaaS. Clean Architecture (.NET 9) + Angular 20.

## Structure
```
backend/   Aqly.sln — Domain / Application / Infrastructure / Persistence / Api
frontend/  Angular 20 standalone workspace — core / shared / features, ngx-translate i18n, RTL-ready
TASKS.md   Full delivery roadmap, phase by phase
```

## Run locally (once you restore packages on your machine)
Backend:
```
cd backend
dotnet restore
dotnet ef migrations add InitialCreate -p src/Persistence -s src/Api
dotnet ef database update -p src/Persistence -s src/Api
dotnet run --project src/Api
```
Set real secrets via `dotnet user-secrets` or environment variables — never commit `Jwt:Secret` or connection strings.

Frontend:
```
cd frontend
npm install
npm start
```

## Status
Phase 0 (this delivery): solution scaffolding, cross-cutting primitives, i18n/theme architecture.
See TASKS.md for what's next (Phase 1: Auth).
