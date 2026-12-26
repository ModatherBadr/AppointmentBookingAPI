# Appointment Booking API

A RESTful Web API for managing appointments between customers and service providers. Built with **ASP.NET Core 8**, **C#**, **SQL Server**, and **ADO.NET**, following a three-tier architecture.

## Features

- User registration and authentication
- JWT access-token authentication and role-based authorization
- Customer and provider management
- Service management and provider-service assignments
- Provider availability and time-off management
- Appointment booking, retrieval, status updates, and cancellation
- Ownership checks for protected resources
- Request model validation
- Global exception handling and application logging

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 / ASP.NET Core Web API
- **Database:** Microsoft SQL Server
- **Data access:** ADO.NET and stored procedures
- **Authentication:** JWT Bearer Authentication
- **API documentation:** Swagger / OpenAPI
- **Architecture:** Three-Tier Architecture

## Architecture

The solution separates responsibilities into three layers:

| Layer | Responsibility |
| --- | --- |
| API Layer | Handles HTTP requests, responses, controllers, and middleware |
| Business Layer | Implements business rules, validation, and application services |
| Data Access Layer | Executes database operations using ADO.NET and SQL Server stored procedures |

### Request Flow

```text
HTTP Request
    |
    v
API Layer
    |
    v
Business Layer
    |
    v
Data Access Layer
    |
    v
SQL Server
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Microsoft SQL Server
- Visual Studio 2022 or another compatible IDE
- SQL Server Management Studio (SSMS), or another SQL client

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/ModatherBadr/AppointmentBookingAPI.git
   cd AppointmentBookingAPI
   ```

2. Open the solution in Visual Studio.

3. Create the database and required tables and stored procedures using the SQL scripts provided in the repository.

4. Configure the database connection string and JWT settings locally using .NET User Secrets. Do not commit credentials or signing keys.

5. Restore dependencies and build the solution:

   ```bash
   dotnet restore
   dotnet build
   ```

6. Run the API and open the Swagger URL shown in the application output, usually:

   ```text
   https://localhost:<port>/swagger
   ```

## Security Notes

- Protected endpoints require a valid JWT.
- Role-based authorization separates customer and provider permissions.
- Ownership checks prevent users from accessing appointments that do not belong to them.
- Store database credentials and JWT signing keys outside source control.

## Author

**Mudathir Badreldin Adam**

- GitHub: [@ModatherBadr](https://github.com/ModatherBadr)
- LinkedIn: [Modathir Badr](https://www.linkedin.com/in/modather-badr-50015b43b/)
