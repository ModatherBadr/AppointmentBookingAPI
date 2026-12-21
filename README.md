\# Appointment Booking API



A RESTful Web API for managing service appointments between customers and service providers.



The project is built with ASP.NET Core Web API, SQL Server, and ADO.NET using a three-tier architecture.



\## Features



\- User registration and authentication

\- JWT access and refresh tokens

\- Role-based authorization

\- Service and provider management

\- Provider service assignments

\- Availability and time-off management

\- Appointment booking and cancellation

\- Ownership checks for protected resources

\- Model validation and global exception handling



\## Technologies



\- C#

\- .NET 8 / ASP.NET Core Web API

\- SQL Server

\- ADO.NET

\- T-SQL and stored procedures

\- JWT Authentication

\- Swagger / OpenAPI



\## Architecture



The project follows a three-tier architecture:



\- \*\*API Layer:\*\* Handles HTTP requests and responses.

\- \*\*Business Layer:\*\* Implements business rules and validation.

\- \*\*Data Access Layer:\*\* Communicates with SQL Server using ADO.NET and stored procedures.



\## Getting Started



\### Prerequisites



\- .NET 8 SDK

\- SQL Server

\- Visual Studio 2022 or another compatible IDE



\### Installation



1\. Clone the repository:



```bash

git clone https://github.com/ModatherBadr/AppointmentBookingAPI.git

```



2\. Open the solution in Visual Studio.



3\. Set up the SQL Server database and required stored procedures.



4\. Configure the database connection string and JWT settings using .NET User Secrets.



5\. Run the API and use Swagger to explore the available endpoints.



\## Security



Database credentials and JWT signing keys must be configured locally and must not be committed to the repository.

