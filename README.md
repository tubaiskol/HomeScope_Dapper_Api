# HomeScope

**Real estate listings, built with ASP.NET Core and Dapper.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![Dapper](https://img.shields.io/badge/Data_Access-Dapper-2563EB?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?style=flat-square)
![Status](https://img.shields.io/badge/Status-In_Development-FF9828?style=flat-square)

HomeScope is a real estate application with a separate Web API and MVC frontend. It brings property listings and homepage content from SQL Server into a responsive interface using Dapper, HTTP clients, and Razor View Components.

The project is being developed as a hands-on exercise in backend development, SQL queries, and API integration.

## Current Features

- **Property listings:** display sale and rental listings with images, prices, addresses, and category labels.
- **Property categories:** support villas, apartments, detached houses, vacation homes, and offices through database records.
- **Explore cities:** load city names and cover images from the API.
- **About and services:** populate the “Who We Are” section and service list from the database.
- **Homepage cards:** load icons, titles, descriptions, button labels, and links dynamically.
- **Content management endpoints:** create, read, update, and delete categories and “Who We Are” content.
- **API documentation:** explore and call endpoints through Swagger UI.

> **Development status:** the homepage mixes database-driven sections with template content. Search and filtering, property detail navigation, and city listing counts are not yet connected to complete application flows. City cards currently display a placeholder listing count.

## Technology Stack

| Area | Technologies |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Frontend | ASP.NET Core MVC, Razor Views, View Components |
| Data access | Dapper, Microsoft.Data.SqlClient |
| Database | SQL Server |
| UI | Bootstrap, Font Awesome, HTML, CSS |
| API integration | IHttpClientFactory, System.Text.Json |
| Documentation | Swagger / OpenAPI |

## Project Structure

| Project | Responsibility |
| --- | --- |
| `HomeScope_Dapper_Api` | API controllers, DTOs, repository interfaces and implementations, SQL queries, and database connections |
| `HomeScope_Dapper_UI` | MVC controllers, Razor views, reusable View Components, API consumption, and static assets |

The MVC application requests data from the API. Repository implementations in the API execute SQL queries through Dapper and map results to DTOs.

## API Overview

| Resource | Route | Available operations |
| --- | --- | --- |
| Products | `/api/Products` | List products and retrieve a product by ID |
| Products with categories | `/api/Products/with-category` | List products with category names |
| Categories | `/api/Categories` | Create, list, retrieve, update, and delete |
| About content | `/api/WhoWeAre` | Create, list, retrieve, update, and delete |
| Services | `/api/Service` | List |
| Homepage cards | `/api/BottomGrid` | List |
| Popular locations | `/api/PopularLocation` | List |

See Swagger UI for request models and individual endpoint routes.

## Running Locally

### 1. Prerequisites

- .NET 10 SDK
- SQL Server and a database management tool such as SQL Server Management Studio
- Visual Studio with ASP.NET development support for the IIS Express setup below

### 2. Clone the repository

```bash
git clone https://github.com/tubaiskol/HomeScope_Dapper_Api.git
cd HomeScope_Dapper_Api
```

Open `HomeScope_Dapper_Api.slnx` in Visual Studio.

### 3. Prepare the database

The current development database is named `DbDapperHomeScope`.

**Database creation and seed scripts are not included yet.** The database tables and sample records must currently be prepared manually to match the repository queries before running the application.

Configure `ConnectionStrings:connection` in the API project's development settings or .NET User Secrets. For a local SQL Server instance using Windows authentication:

```json
{
  "ConnectionStrings": {
    "connection": "Server=YOUR_SERVER;Database=DbDapperHomeScope;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

### 4. Start both projects

Set the API and UI as startup projects and use their **IIS Express** profiles.

| Application | Local address |
| --- | --- |
| API / Swagger | `https://localhost:44311/swagger` |
| MVC frontend | `https://localhost:44395` |

The UI currently calls `https://localhost:44311` directly from its homepage View Components. If you use another launch profile or API port, update those request URLs to match.

## Next Steps

- Complete property detail pages and search/filter interactions.
- Calculate city listing counts from property records.
- Extend the management interface.
- Add database setup scripts and improve configuration and error handling.

## Acknowledgements

Developed by [Tuba İşkol](https://github.com/tubaiskol), following Murat Yücedağ's real estate API and Dapper course, with HomeScope branding and project-specific changes.

The public interface uses the **Estate Sale** template by W3layouts. **Dashmin** assets by HTML Codex are included for the administration interface. Third-party templates and assets retain their respective terms.
