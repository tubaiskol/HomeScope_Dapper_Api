# HomeScope

**A real estate platform with role-based access and live updates.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![Dapper](https://img.shields.io/badge/Data%20Access-Dapper-2563EB?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=flat-square)
![Status](https://img.shields.io/badge/Status-Active-A64827?style=flat-square)

HomeScope brings property browsing, agency operations, and site administration into one application. A separate ASP.NET Core API serves an MVC frontend, with SQL Server data access handled through Dapper.

## Preview

Screenshots from the running application with demo data.

**Public homepage**

![HomeScope public homepage with property search](docs/screenshots/homepage.jpg)

**Admin dashboard - shared warm palette and dark sidebar**

![HomeScope admin dashboard with tasks, messages, statistics, and recent listings](docs/screenshots/admin-dashboard.jpg)

**Member sign-in**

![HomeScope responsive member login screen](docs/screenshots/login.jpg)

## What It Does

| Area | Experience |
| --- | --- |
| **Public site & Members** | Browse, search, filter, and paginate sale/rental listings, switch light/dark themes, view property details with advisor info, submit inquiries, manage a personal profile, and save favorites. |
| **Admin panel** | Manage listings, categories, employees, and site content; review statistics and messages; organize work on a drag-and-drop task board. |
| **Agent area** | Sign in through a dedicated portal to view, create, edit, and remove only listings owned by the agent's linked employee account. |

## Engineering Highlights

- **Access control & hardening:** JWT authentication, hashed passwords, server-side role and ownership checks, origin-restricted CORS, and rate limiting on auth and public contact endpoints.
- **Live updates:** SignalR events trigger AJAX updates to relevant page sections, keeping deals, listing details, messages, and tasks current without a full reload.
- **SQL search & API integration:** Shared HTTP clients and request-scoped caching connect the MVC frontend to the API; repositories use parameterized Dapper SQL with server-side `OFFSET/FETCH` pagination.
- **Unified design system:** Shared warm terracotta and espresso design tokens power the public storefront (with light/dark mode), authentication screens, and Admin/Agent panels.
- **Automated testing:** An xUnit test suite verifies authorization matrices, account/favorites/agent ownership isolation, search validation, and public contact submission.

## Built With

**C# · .NET 10 · ASP.NET Core Web API & MVC · Dapper · SQL Server · SignalR · JWT · xUnit · Bootstrap · JavaScript · Swagger**

## Run Locally

Requires **.NET 10 SDK**, **SQL Server**, and Visual Studio for the IIS Express configuration.

See the [technical guide](docs/TECHNICAL_GUIDE.md) for database setup, account provisioning, configuration, API routes, and local URLs.

## About

Developed by [Tuba İşkol](https://github.com/tubaiskol), following Murat Yücedağ's real estate API and Dapper course, with project-specific authentication, data isolation, live updates, public search/favorites, automated tests, and custom interface design.

The admin shell builds on Dashmin by HTML Codex, while the public storefront, authentication screens, and panel redesign follow the project's [Figma references](design-reference/admin-agent/). Manrope retains its [SIL Open Font License](HomeScope_Dapper_UI/wwwroot/fonts/auth/OFL.txt).
