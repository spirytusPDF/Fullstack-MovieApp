# MoviesWeb API
A full-stack movie catalog and review platform. 
Built with **ASP.NET Core Web API**.

See https://gitdiagram.com/spirytuspdf/fullstack-movieapp 

## Key Features
* **Authentication & Authorization:** All implemented using Identity core, role seeding and JWT token standard.
* **Subscription Plans:** Stripe API / Stripe Webhooks.
* **Dynamic Filtering & Search:** Multi-criteria querying powered by custom LINQ Expression Trees.
* **Pagination & Sorting:** Server-side paging and sorting for large movie and review datasets.
* **Clean Architecture & Mapping:** The project is built with a strict structure to completely avoid antipatterns and uses SOLID principles.

---
## Tech Stack

* **Framework:** .NET 10 / ASP.NET Core Web API
* **Database & ORM:** Entity Framework Core (SQL Server / PostgreSQL / SQLite)
* **Authentication:** ASP.NET Core Identity, JWT
* **Documentation:** Swashbuckle (Swagger UI)

P.S. Angular frontend was 50/50 made by hands. I established base and added specific structure, copilot did the rest :)

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/spirytusPDF/Fullstack-MovieApp.git
   cd Fullstack-MovieApp

2.Configure environment variables / appsettings.json
"Jwt": {
  **"Key": ""**,
  "Issuer": "MovieAppApi",
  "Audience": "MovieAppClient",
  "ExpirationTime": 30
},
{
  "Name": "Seq",
  "Args": {
    "serverUrl": "http://localhost:5341",
    **"apiKey": ""**
  }

},
 "Tmdb": {
   **"BearerToken": ""**
 }

3. Apply database migrations
   ```bash
   dotnet ef database update

4. Make sure both server and client are running as the startup projects.


   ### Local Setup for Stripe
To test payments and webhooks locally:
1. Add your Stripe credentials to `appsettings.Development.json` or User Secrets:
   ```json
   "Stripe": {
     "SecretKey": "sk_test_...",
     "WebhookSecret": "whsec_..."
   }
Forward webhook events to your local API using the Stripe CLI:
 ```bash
stripe listen --forward-to https://localhost:<PORT>/api/subscriptions/webhook

   
