# HomeScope

**Real estate listings, built with ASP.NET Core and Dapper.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![Dapper](https://img.shields.io/badge/Data_Access-Dapper-2563EB?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?style=flat-square)
![Status](https://img.shields.io/badge/Status-In_Development-FF9828?style=flat-square)

HomeScope is a real estate application with a public listing site and an admin panel. An ASP.NET Core MVC frontend calls a separate Web API, which reads and writes data in SQL Server through Dapper.

The project is being developed as a hands-on exercise in backend development, SQL queries, and API integration.

## Current Features

### Public site

- Browse sale and rental listings with photos, prices, locations, and category labels. Today's Property Deals highlights featured listings.
- Explore popular cities and view services, about content, homepage cards, and client testimonials loaded from the API. City cards currently display placeholder listing counts.

### Admin panel

- **Dashboard.** Preview the four newest tasks, the four newest contact messages, and client testimonials. The dashboard also shows listing and category totals, average sale price, average monthly rent, and the five newest listings.
- **Listings and content.** Manage listings, categories, employees, popular locations, services, and homepage content. The listing table displays the advert date. SQL Server assigns it when a listing is created, and it is read-only in the admin panel.
- **Statistics.** View listing counts by category and type, the top category's share, and separate averages for sale prices and monthly rents.
- **To-do board.** Create, edit, and delete tasks. Drag a task between Pending and Completed or use its checkbox to change its status.
- **Messages and testimonials.** Open Received Messages or Testimonials from the dashboard or the sidebar to see the full lists.
- **Form feedback.** Delete actions use an in-page confirmation dialog. The admin forms display validation errors and preserve entered values when a submission fails.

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

The MVC admin controllers use the shared `AdminApiClient` to call the API and handle request errors. API repositories execute SQL queries through Dapper and map results to DTOs.

### Authentication

The API validates JWT bearer tokens, including the signature, issuer, audience, and expiration. Registration and login use `POST /api/Login/register` and `POST /api/Login/login`. Passwords are stored as hashes in `AppUser.PasswordHash`; registration assigns the Member role.

The MVC UI keeps the access token in its protected authentication cookie and sends it to the API through `ApiBearerTokenHandler`. Admin users land on the dashboard, Agents on `/EstateAgent/AgentDashboard`, and Members on the public homepage.

Administrative writes, statistics, received messages, and tasks require the Admin role. Public listing and content reads, login, registration, and contact submission remain anonymous. SignalR task and message subscriptions also require Admin authentication; public listing subscriptions remain available without signing in.

In Swagger, call the login endpoint, copy the returned token, and paste it into **Authorize**. Enter the token alone; Swagger adds the `Bearer` prefix. Missing or invalid tokens return `401`; an authenticated user without the required role receives `403`.

## API Overview

| Resource | Route | Available operations |
| --- | --- | --- |
| Listings | `/api/Products` | List, retrieve by ID, create, update, and delete |
| Listings with categories | `GET /api/Products/with-category` | List properties with category names and advert dates |
| Latest listings | `GET /api/Products/last-5-product-list` | Get up to five listings by descending product ID |
| Reference data | `/api/Categories`, `/api/Employees` | List, retrieve by ID, create, update, and delete |
| Homepage content | `/api/WhoWeAre`, `/api/Service`, `/api/BottomGrid`, `/api/PopularLocation` | List, retrieve by ID, create, update, and delete |
| Statistics | `/api/Statistics` | Get the summary, counts by category and listing type, and recent listings |
| Contact messages | `/api/Contact` | List, retrieve by ID, create, and delete |
| Latest contact messages | `GET /api/Contact/last-4-contacts` | Get up to four messages ordered by send date |
| Testimonials | `GET /api/Testimonials` | List testimonials |
| Tasks | `/api/ToDoList` | List, retrieve by ID, create, partially update with `PATCH`, and delete |
| Latest tasks | `GET /api/ToDoList/last-4-contacts` | Get up to four tasks by descending task ID. This is the route used by the dashboard. |

Open Swagger UI locally to inspect request bodies and try the endpoints. The dashboard loads its listing totals and separate price averages from `GET /api/Statistics/summary`.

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

Create the tables and seed sample records manually using the queries in [`HomeScope_Dapper_Api/Repositories`](HomeScope_Dapper_Api/Repositories) as a schema reference. For the admin dashboard, include `Product.DealOfTheDay` and `Product.AdvertDate`, plus the `Contact`, `Testimonial`, and `ToDoList` tables. Use a system-date default such as `CONVERT(date, GETDATE())` for `Product.AdvertDate` so new listings receive their date automatically.

Configure `ConnectionStrings:connection` in `HomeScope_Dapper_Api/appsettings.Development.json` or set the `ConnectionStrings__connection` environment variable. For a local SQL Server instance using Windows authentication, the development settings can look like this.

```json
{
  "ConnectionStrings": {
    "connection": "Server=YOUR_SERVER;Database=DbDapperHomeScope;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

### 4. Configure the JWT signing key

Create `HomeScope_Dapper_Api/appsettings.Local.json`, which is excluded from Git and loaded only in Development. Set `Jwt:SigningKey` to your private, randomly generated key of at least 32 UTF-8 bytes. Keep this key out of source control.

For other environments, set the `Jwt__SigningKey` environment variable. The API refuses to start if the key is missing or too short. Token generation and validation use the same configured key.

### 5. Start both projects

In Visual Studio, open the solution's startup project settings, select **Multiple startup projects**, and set both `HomeScope_Dapper_Api` and `HomeScope_Dapper_UI` to **Start**. Use the **IIS Express** launch profiles for these addresses.

| Application | Local address |
| --- | --- |
| Swagger UI | [https://localhost:44311/swagger](https://localhost:44311/swagger) |
| Public site | [https://localhost:44395/](https://localhost:44395/) |
| Admin dashboard | [https://localhost:44395/Admin](https://localhost:44395/Admin) |

The admin panel reads `AdminApi:BaseUrl` from the UI configuration. Its default is `https://localhost:44311/api/`. If you change the API port, update this value or set `AdminApi__BaseUrl` with the new URL, including `/api/`. Update the hard-coded API URLs in the homepage View Components when using a different port for the public site.

## Next Steps

- Explore real-time updates with SignalR in the next course module.
- Complete property detail pages, search, and filtering.
- Calculate city listing counts from property records.
- Add database schema and seed scripts for local setup.

## Acknowledgements

Developed by [Tuba İşkol](https://github.com/tubaiskol), following Murat Yücedağ's real estate API and Dapper course, with HomeScope branding and project-specific changes.

The public interface uses the **Estate Sale** template by W3layouts. **Dashmin** assets by HTML Codex are included for the administration interface. Third-party templates and assets retain their respective terms.
