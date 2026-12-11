# HomeScope

**A real estate platform with role-based access and live updates.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![Dapper](https://img.shields.io/badge/Data_Access-Dapper-2563EB?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?style=flat-square)
![Status](https://img.shields.io/badge/Status-In_Development-FF9828?style=flat-square)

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
| **Public site & Members** | Browse sale and rental properties, view listing details, register, and access a personal profile. |
| **Admin panel** | Manage listings, categories, employees, and site content; review statistics and messages; organize work on a drag-and-drop task board. |
| **Agent area** | Sign in through a dedicated portal and view only listings assigned to the agent's own account. |

## Engineering Highlights

- **Access control:** JWT authentication, hashed passwords, server-side role checks, and ownership checks protect personal and agent data.
- **Live updates:** SignalR events trigger AJAX updates to relevant page sections, keeping listings, messages, and tasks current without a full reload.
- **API integration:** Shared HTTP clients connect the MVC application to the API; repositories use parameterized SQL with Dapper.
- **Figma-based UI:** Shared Razor components bring a warm terracotta palette, dark navigation, responsive tables, and consistent forms to Admin and Agent panels. Four dedicated authentication screens use the same visual identity.
- **Useful reporting:** The dashboard separates average sale prices from monthly rents and summarizes listing activity.

## Built With

**C# · .NET 10 · ASP.NET Core Web API & MVC · Dapper · SQL Server · SignalR · JWT · Bootstrap · JavaScript · Swagger**

## Run Locally

Requires **.NET 10 SDK**, **SQL Server**, and Visual Studio for the IIS Express configuration.

See the [technical guide](docs/TECHNICAL_GUIDE.md) for database setup, account provisioning, configuration, API routes, and local URLs.

## About

Developed by [Tuba İşkol](https://github.com/tubaiskol), following Murat Yücedağ's real estate API and Dapper course, with project-specific authentication, data isolation, live updates, and interface work.

The project is actively developed. Search, filtering, and Member favorites are planned.

Public and admin interfaces build on Estate Sale by W3layouts and Dashmin by HTML Codex, with authentication and panel layouts adapted from the project's [Figma references](design-reference/admin-agent/). Manrope retains its [SIL Open Font License](HomeScope_Dapper_UI/wwwroot/fonts/auth/OFL.txt).
