# Deli API

REST API for an online tool shop: catalogue, warehouses and stock, cart and orders, delivery drivers, coupons, wallets, and Excel/PDF reports.

> Unofficial portfolio demo. Deli is a real tool brand; this project is not affiliated with or endorsed by it. All demo data is made up.

## Live demo

API: https://deli-api.taco5k.site, Swagger at https://deli-api.taco5k.site/swagger (basic auth `demo` / `demo`). The store and admin dashboard live in [Deli-Front](https://github.com/Taco5k/Deli-Front), together with the demo logins.

## Features

- Catalogue: categories, items with English and Arabic text, sales, kits, reviews, "you may like"
- Stock per warehouse, transfers between warehouses
- Cart, coupons, delivery price by governorate, cash on delivery
- Order flow: pending, accepted (with a driver), picked up, on the way, delivered, plus rejected and canceled
- Drivers, vehicles, wallets and transactions
- Roles with per-action permissions checked by an action filter
- Statistics for the dashboard, Excel export and PDF financial reports
- EF Core migrations applied on startup, health check at `/health`

## Architecture

```mermaid
flowchart LR
  Store[Store - Nuxt] --> API
  Admin[Admin - Vue] --> API
  subgraph API[ASP.NET Core 8]
    C[Controllers] --> F[Permission filter]
    C --> S[Services]
    S --> R[Generic repository]
  end
  R --> DB[(PostgreSQL)]
  S --> Files[(Uploads volume)]
```

## Tech stack

.NET 8 (LTS), ASP.NET Core, EF Core 8 with Npgsql, PostgreSQL 16, AutoMapper, Serilog, QuestPDF (Community license), EPPlus 7 (NonCommercial license), Swagger, Docker.

## Where this came from

This was a team project at my first job, started in May 2024. I wrote most of the backend (about 410 of the 517 commits), together with Mohammed Thaier, Mustafa Hassan, Falah Abbas and Abdullah Alwardi. It is published with its original history. Before publishing, I removed committed credentials, logs and build output from the history and made a small set of fixes, each in its own commit dated December 2026:

- secrets moved to environment variables (`.env.example`)
- a hardcoded master OTP removed, OTPs generated with a secure RNG
- login required for uploads, with a file type whitelist
- reset passwords sent in the request body instead of the URL
- CORS origins read from configuration
- migrations applied on startup, Dockerfile, health check and CI

The rest is left as I wrote it as a junior developer on purpose.

## Key decisions and trade-offs

- **Left the junior structure in place.** A generic repository and fat services are not what I would write today, but rewriting them would hide what the project really was. The fixes target security and the ability to run it.
- **Permissions per action, not just roles.** Each endpoint maps to a `controller.action` permission, so a role like "stock manager" can be built from the admin without code changes.
- **Migrations on startup.** Simple for a single instance demo; with several instances I would run them as a separate deploy step.

## Quick start

You need Docker.

```bash
cp .env.example .env    # set POSTGRES_PASSWORD and TokenKey at least
docker compose up --build
```

The API listens on http://localhost:5152 (Swagger at `/swagger`). A super admin `admin@example.com` / `12345678` is seeded on first start. Change it for anything but a local demo. To fill the shop with demo data, run the seed script in [Deli-Front](https://github.com/Taco5k/Deli-Front).

## Tests

There are no automated tests yet. CI builds the project and the Docker image on every push.

## What I would improve next

- Integration tests against real PostgreSQL (Testcontainers) for the order and stock flows
- Transactions and concurrency tokens around stock and wallet updates
- Replace the generic repository with direct `DbContext` queries and DTO projections
- Rate limiting, ProblemDetails errors and pagination limits everywhere
