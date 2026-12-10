# Technical Guide

[Back to HomeScope](../README.md)

## Project Structure

| Project | Responsibility |
| --- | --- |
| `HomeScope_Dapper_Api` | API controllers, DTOs, repository interfaces and implementations, SQL queries, and database connections |
| `HomeScope_Dapper_UI` | MVC controllers, Razor views, reusable View Components, API consumption, and static assets |
| `tools/PanelAccountSetup` | Local password initialization for existing Admin and Agent accounts |
| `design-reference` | Original authentication Figma file, screen references, SVG symbol, and photographs |

The MVC admin controllers use the shared `AdminApiClient` to call the API and handle request errors. API repositories execute SQL queries through Dapper and map results to DTOs.

Authentication views share `_AuthLayout.cshtml` and partials for the card heading, feedback, password visibility control, and submit button. Their styles and JavaScript are scoped to `wwwroot/css/auth.css` and `wwwroot/js/auth.js`. The supplied photographs and SVG are in `wwwroot/images/auth`; the local Manrope font and its license are in `wwwroot/fonts/auth`. These screens use the existing login controller and API authentication flow.

### Authentication

The API validates JWT bearer tokens, including the signature, issuer, audience, and expiration. Registration and login use `POST /api/Login/register` and `POST /api/Login/login`. Passwords are stored as hashes in `AppUser.PasswordHash`; registration assigns the Member role.

The MVC UI keeps the access token in its protected authentication cookie and sends it to the API through `ApiBearerTokenHandler`. Admin users land on the dashboard, Agents on `/EstateAgent/AgentDashboard`, and Members on the public homepage.

Member sign-in uses `/Login`, Admin sign-in uses `/Admin/Login`, and Agent sign-in uses `/EstateAgent/Login`. Each form verifies that the authenticated database role matches its portal before creating a session; another role receives `403`. An existing session for the same portal redirects to that role's landing page. Admin and Agent login forms contain no registration link. `/Register` creates Member accounts only, and signed-in Admin/Agent accounts cannot use that UI form. Admin and Agent accounts require separately provisioned credentials and roles in the database; choosing a login URL never changes an account's role.

Each application registers `ICurrentUserService` / `CurrentUserService` with a scoped lifetime. Controllers read `currentUser.UserId`; JWT and cookie authentication callbacks pass their own principal to `GetUserId(principal)`. The service accepts a single positive numeric `NameIdentifier` from an authenticated identity and returns `null` otherwise. It reads the current request without caching a user ID or querying the database; role validation and SQL ownership filters remain separate checks.

Both applications deny access by default. Public endpoints are explicitly anonymous; private endpoints require a role. JWT validation checks the current database account and role, and the MVC cookie is revalidated against the API. A deleted account or changed role invalidates its existing session. Protected UI routes and API endpoints return `401` without a valid session and `403` for a disallowed role or owner.

Site administration is shared between Admin accounts. Personal profiles are private to their owner, including between two Admins. `GET /api/Account/me` reads the identity from the token; `GET /api/Account/{userId}` rejects any other user's ID. `/Profile` displays that account using the appropriate public, Admin, or Agent layout.

Agent listings are linked through `Employee.UserID`, a nullable foreign key to `AppUser.UserID` with a unique filtered index. In **Admin → Employees → Create/Update**, select the employee's **Agent login account**. Only Agent accounts can be linked; an account cannot belong to two employees. Existing employees are never matched automatically by ID, name, or email. Unlinked or inactive employees cannot load private agent listings.

The Agent page requests `GET /api/Products/mine`. The SQL query restricts results to the authenticated user's employee record. The older `by-employee/{employeeId}` route also checks ownership; changing a route or query ID cannot select another agent's records. Public published listing reads remain available to everyone. The legacy token creation endpoint can only reissue its authenticated Admin's own identity.

Administrative writes, statistics, received messages, and tasks require the Admin role. Public listing and content reads, login, registration, and contact submission remain anonymous. SignalR task and message subscriptions also require Admin authentication; public listing subscriptions remain available without signing in.

In Swagger, call the login endpoint, copy the returned token, and paste it into **Authorize**. Enter the token alone; Swagger adds the `Bearer` prefix. Missing or invalid tokens return `401`; an authenticated user without the required role receives `403`.

## API Overview

| Resource | Route | Available operations |
| --- | --- | --- |
| Listings | `/api/Products` | List, retrieve by ID, create, update, and delete |
| Listings with categories | `GET /api/Products/with-category` | List properties with category names and advert dates |
| Latest listings | `GET /api/Products/last-5-product-list` | Get up to five listings by descending product ID |
| Agent listings | `GET /api/Products/mine` | Get the signed-in Agent's listings through their active employee record |
| Own account | `GET /api/Account/me` | Get the signed-in user's profile |
| Agent login accounts | `GET /api/Employees/agent-accounts` | Let an Admin select an Agent account when creating or updating an employee |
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

Create the tables and seed sample records manually using the queries in [`HomeScope_Dapper_Api/Repositories`](../HomeScope_Dapper_Api/Repositories) as a schema reference. For the admin dashboard, include `Product.DealOfTheDay` and `Product.AdvertDate`, plus the `Contact`, `Testimonial`, and `ToDoList` tables. Use a system-date default such as `CONVERT(date, GETDATE())` for `Product.AdvertDate` so new listings receive their date automatically.

Configure `ConnectionStrings:connection` in `HomeScope_Dapper_Api/appsettings.Development.json` or set the `ConnectionStrings__connection` environment variable. For a local SQL Server instance using Windows authentication, the development settings can look like this.

```json
{
  "ConnectionStrings": {
    "connection": "Server=YOUR_SERVER;Database=DbDapperHomeScope;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

Authentication requires `AppUser` and `AppRole`, with the `Admin`, `Agent`, and `Member` roles configured. Apply `HomeScope_Dapper_Api/Database/ExpandPasswordHash.sql` and `HomeScope_Dapper_Api/Database/LinkEmployeeToAppUser.sql` to an existing database before starting the updated application. Passwords must be created through the password hasher; plain-text values in `PasswordHash` do not enable login.

`AppUser.UserRole` references `AppRole.RoleID`. `Employee.UserID` references the login account, while `Product.EmployeeID` references the responsible employee. Employee IDs and user IDs are separate identifiers; linking a login account does not require changing existing product assignments. An Admin account does not need an employee link.

For the existing sample employees only, [LinkExistingAgentEmployees.sql](../HomeScope_Dapper_Api/Database/LinkExistingAgentEmployees.sql) creates missing Agent accounts and explicitly links them as follows:

| Employee ID | Expected employee name | Login username | Role ID |
| --- | --- | --- | --- |
| 1 | Emma Reed | `emma.reed` | 2 (Agent) |
| 2 | Daniel Brooks | `daniel.brooks` | 2 (Agent) |
| 3 | Olivia Hayes | `olivia.hayes` | 2 (Agent) |

Run this optional script in SSMS with `DbDapperHomeScope` selected, after applying the employee-link migration. It checks the employee names and requires role IDs 1 = Admin and 2 = Agent. It stops on conflicting accounts or links, preserves existing passwords and product assignments, and can be run again without creating duplicate accounts. Review the mapping before using it with another dataset. New accounts have an empty password hash until initialized below; the script does not create or rename an Admin account.

For an existing Admin or Agent account with an empty `PasswordHash`, initialize its password locally from the repository root:

```powershell
dotnet run --project tools/PanelAccountSetup -- homescope.admin
dotnet run --project tools/PanelAccountSetup -- emma.reed
dotnet run --project tools/PanelAccountSetup -- daniel.brooks
dotnet run --project tools/PanelAccountSetup -- olivia.hayes
```

Use the command for the account you are initializing; skip accounts that already have a password. `homescope.admin` must already exist with the Admin role. The tool reads the API's local database settings, asks for a password of 8-128 characters twice without displaying it, and stores only its hash. It preserves the existing role, rejects Member accounts, and refuses to overwrite an existing password. Public registration remains Member-only. Never pass passwords as command-line arguments.

### 4. Configure the JWT signing key

Create `HomeScope_Dapper_Api/appsettings.Local.json`, which is excluded from Git and loaded only in Development. Set `Jwt:SigningKey` to your private, randomly generated key of at least 32 UTF-8 bytes. Keep this key out of source control.

For other environments, set the `Jwt__SigningKey` environment variable. The API refuses to start if the key is missing or too short. Token generation and validation use the same configured key.

### 5. Start both projects

In Visual Studio, open the solution's startup project settings, select **Multiple startup projects**, and set both `HomeScope_Dapper_Api` and `HomeScope_Dapper_UI` to **Start**. Use the **IIS Express** launch profiles for these addresses.

| Application | Local address |
| --- | --- |
| Swagger UI | [https://localhost:44311/swagger](https://localhost:44311/swagger) |
| Public site | [https://localhost:44395/](https://localhost:44395/) |
| Member sign-in | [https://localhost:44395/Login](https://localhost:44395/Login) |
| Member registration | [https://localhost:44395/Register](https://localhost:44395/Register) |
| Admin sign-in | [https://localhost:44395/Admin/Login](https://localhost:44395/Admin/Login) |
| Agent sign-in | [https://localhost:44395/EstateAgent/Login](https://localhost:44395/EstateAgent/Login) |
| Admin dashboard | [https://localhost:44395/Dashboard](https://localhost:44395/Dashboard) |
| Agent dashboard | [https://localhost:44395/EstateAgent/AgentDashboard](https://localhost:44395/EstateAgent/AgentDashboard) |
| Agent listings | [https://localhost:44395/EstateAgent/MyAdverts](https://localhost:44395/EstateAgent/MyAdverts) |
| Own profile | [https://localhost:44395/Profile](https://localhost:44395/Profile) |

The admin panel reads `AdminApi:BaseUrl` from the UI configuration. Its default is `https://localhost:44311/api/`. If you change the API port, update this value or set `AdminApi__BaseUrl` with the new URL, including `/api/`. Update the hard-coded API URLs in the homepage View Components when using a different port for the public site.
