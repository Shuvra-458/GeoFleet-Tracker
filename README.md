# 🚚 Logistics & Fleet Tracker API

An enterprise-grade Logistics and Fleet Management API built with **.NET 9**, **Clean Architecture**, and **PostgreSQL (PostGIS)**. This project demonstrates how to build scalable, maintainable systems using Domain-Driven Design (DDD), CQRS, and advanced geospatial database queries.

---

## 🏗️ Architecture

This project strictly follows **Clean Architecture (Onion Architecture)** to ensure separation of concerns. Dependencies always point inward toward the Domain.

*   **Domain Layer:** Core business entities, enums, and value objects. Contains zero external dependencies. Encapsulates business rules (e.g., state machines, capacity checks).
*   **Application Layer:** Use cases orchestrated via CQRS (MediatR). Contains DTOs, FluentValidation rules, and interfaces for infrastructure.
*   **Infrastructure Layer:** Implementation of external concerns. Entity Framework Core 9, PostgreSQL/PostGIS configurations, Repositories, and JWT/Password hashing utilities.
*   **API Layer:** Entry point. Controllers, Global Exception Handling Middleware, and Swagger/OpenAPI documentation.

## ✨ Key Features

*   **CQRS Pattern:** Strict separation of Reads (Queries) and Writes (Commands) using MediatR.
*   **PostGIS Geospatial Queries:** Store truck locations as `geometry(Point)` and perform native database radius searches (`ST_DWithin`) to find nearby available trucks.
*   **JWT Authentication & RBAC:** Secure endpoints using Bearer tokens with Role-Based Access Control (e.g., only `Admins` can assign orders).
*   **Domain Encapsulation:** Entities have private setters and exposed methods to prevent invalid state transitions (e.g., an order cannot skip from `Pending` directly to `Delivered`).
*   **Soft Deletes:** Implemented globally via EF Core Query Filters (`IsDeleted` flag) to retain data history without exposing it in queries.
*   **Global Exception Handling:** Custom middleware to catch `DomainExceptions` and return standardized, clean JSON error responses.

## 🛠️ Tech Stack

*   **Framework:** .NET 9 Web API
*   **Database:** PostgreSQL 16 + PostGIS 3.4 (Dockerized)
*   **ORM:** Entity Framework Core 9
*   **Architecture:** Clean Architecture + CQRS (MediatR)
*   **Validation:** FluentValidation
*   **Authentication:** JWT Bearer Tokens + BCrypt Password Hashing
*   **Documentation:** Swagger / OpenAPI

## Folder Structure
```bash
├───src
│   ├───FleetTracker.Api
│   │   ├───bin
│   │   │   └───Debug
│   │   │       └───net9.0
│   │   │           ├───cs
│   │   │           ├───de
│   │   │           ├───es
│   │   │           ├───fr
│   │   │           ├───it
│   │   │           ├───ja
│   │   │           ├───ko
│   │   │           ├───pl
│   │   │           ├───pt-BR
│   │   │           ├───ru
│   │   │           ├───runtimes
│   │   │           │   ├───browser
│   │   │           │   │   └───lib
│   │   │           │   │       └───net8.0
│   │   │           │   └───win
│   │   │           │       └───lib
│   │   │           │           └───net9.0
│   │   │           ├───tr
│   │   │           ├───zh-Hans
│   │   │           └───zh-Hant
│   │   ├───Controllers
│   │   ├───Middleware
│   │   ├───obj
│   │   │   └───Debug
│   │   │       └───net9.0
│   │   │           ├───ref
│   │   │           ├───refint
│   │   │           └───staticwebassets
│   │   └───Properties
│   ├───FleetTracker.Application
│   │   ├───bin
│   │   │   └───Debug
│   │   │       └───net9.0
│   │   ├───DTOs
│   │   ├───Exceptions
│   │   ├───Features
│   │   │   ├───Auth
│   │   │   ├───Drivers
│   │   │   │   └───Commands
│   │   │   │       └───CreateDriver
│   │   │   ├───Orders
│   │   │   │   └───Commands
│   │   │   │       ├───AssignDriverToTruck
│   │   │   │       └───CreateOrder
│   │   │   └───Trucks
│   │   │       ├───Commands
│   │   │       │   ├───CreateTruck
│   │   │       │   └───UpdateTruckLocation
│   │   │       └───Queries
│   │   │           └───GetNearbyTrucks
│   │   ├───Interfaces
│   │   └───obj
│   │       └───Debug
│   │           └───net9.0
│   │               ├───ref
│   │               └───refint
│   ├───FleetTracker.Domain
│   │   ├───bin
│   │   │   └───Debug
│   │   │       └───net9.0
│   │   ├───Common
│   │   ├───Entities
│   │   ├───Enums
│   │   ├───Exceptions
│   │   └───obj
│   │       └───Debug
│   │           └───net9.0
│   │               ├───ref
│   │               └───refint
│   └───FleetTracker.Infrastructure
│       ├───Authentication
│       ├───bin
│       │   └───Debug
│       │       └───net9.0
│       ├───obj
│       │   └───Debug
│       │       └───net9.0
│       │           ├───ref
│       │           └───refint
│       ├───Persistence
│       │   ├───Configurations
│       │   └───Migrations
│       └───Repositories
└───tests
    └───FleetTracker.Tests
        ├───bin
        │   └───Debug
        │       └───net9.0
        │           ├───cs
        │           ├───de
        │           ├───es
        │           ├───fr
        │           ├───it
        │           ├───ja
        │           ├───ko
        │           ├───pl
        │           ├───pt-BR
        │           ├───ru
        │           ├───runtimes
        │           │   └───win
        │           │       └───lib
        │           │           └───net6.0
        │           ├───tr
        │           ├───zh-Hans
        │           └───zh-Hant
        └───obj
            └───Debug
                └───net9.0
                    ├───ref
                    └───refint
```

## 🚀 Getting Started

### Prerequisites
*   .NET 9 SDK
*   Docker Desktop

### 1. Clone the repository
```bash
git clone https://github.com/Shuvra-458/GeoFleet-Tracker.git
cd GeoFleet-Tracker
```

### 2. Start the Database
Start PostgreSQL and pgAdmin using Docker Compose:
```bash
docker compose up -d postgres pgadmin
```

### 3. Run the API
Run the API using the .NET CLI. The API is configured to automatically apply EF Core migrations and seed default users (Admin/Driver) on startup.
```bash
dotnet run --project src/FleetTracker.Api
```

### 4. Explore in Swagger
Open your browser to `https://localhost:5001/swagger` (or the port shown in your console).

### 5. Directly start all the containers in Dockerized environment
```bash
docker compose up --build -d
```

## 🔑 Default Credentials
The database is automatically seeded with two users for testing:
*   **Admin:** Username: `admin` / Password: `Admin@123`
*   **Driver:** Username: `driver1` / Password: `Driver@123`

## 📂 API Endpoints

*   `POST /api/Auth/login` - Authenticate and receive a JWT token.
*   `POST /api/Trucks` - Create a new truck (Admin only).
*   `POST /api/Trucks/{id}/location` - Update truck geolocation.
*   `GET /api/Trucks/nearby` - Find available trucks within X km of a coordinate.
*   `POST /api/Orders` - Create a new logistics order.
*   `POST /api/Orders/{id}/assign` - Assign a truck and driver to an order (triggers domain validation).
    
## 🔄 Phase 2 Updates: Security & Bulletproof Testing

The application has been upgraded with enterprise-level security and automated integration testing to ensure production readiness.

### 🔐 JWT Authentication & Role-Based Access Control (RBAC)
*   **Secure Authentication:** Implemented `LoginCommand` and `AuthController` to issue JWT Bearer tokens upon successful login.
*   **Password Hashing:** Abstracted password hashing behind `IPasswordHasher` (using BCrypt) to keep the Application layer decoupled from infrastructure specifics.
*   **Role-Based Authorization:** Endpoints are now secured using `[Authorize]` attributes. For example, only users with the `Admin` role can create trucks and assign orders.
*   **Database Seeding:** The API automatically seeds default `Admin` and `Driver` users on startup for easy testing.
*   **Swagger Integration:** Swagger UI is configured with a "Bearer" token input, allowing you to authenticate and test protected endpoints directly from the browser.

### 🧪 Enterprise Integration Testing with Testcontainers
*   **Real Database Testing:** Moved beyond in-memory mocks. The test suite uses `Testcontainers.PostgreSql` to dynamically spin up a real, isolated PostgreSQL Docker container (with PostGIS) for every test run.
*   **End-to-End Validation:** Tests execute real HTTP requests against the booted-in-memory API, which then executes EF Core migrations, applies business logic, and verifies the actual database state.
*   **Test Auth Bypass:** Implemented a custom `TestAuthHandler` to bypass JWT validation during tests, allowing integration tests to hit protected endpoints without needing real tokens.
*   **Result:** 4/4 tests passing, proving the entire pipeline (HTTP -> MediatR -> Domain Logic -> EF Core -> PostgreSQL) works flawlessly together.

### 🏗️ Architecture Refinements
*   Enforced strict Clean Architecture dependency rules by abstracting JWT and Password Hashing implementations behind interfaces in the `Application` layer, implemented in the `Infrastructure` layer.


## 📡 Phase 3 Updates: Real-Time Tracking & Geospatial Simulation

The system now supports live, real-time fleet tracking. By integrating SignalR, Background Services, and OpenStreetMap's Nominatim API, the application can simulate and broadcast a truck's journey from origin to destination on a live map.

### 🗺️ Real-Time Map Dashboard
*   **Live UI:** Added a lightweight, dependency-free HTML/JS dashboard (`wwwroot/index.html`) served directly from the API.
*   **Leaflet.js Integration:** The dashboard uses Leaflet.js and OpenStreetMap tiles to render a map, plotting the truck's marker and automatically panning to follow its movement.
*   **SignalR Client:** The frontend connects to the API's SignalR hub, receiving location payloads every second and updating the UI instantly without requiring page refreshes.

### 🛰️ Geocoding Service
*   **Address to Coordinates:** Implemented `IGeocodingService` in the Application layer, with `NominatimGeocodingService` in the Infrastructure layer.
*   **OpenStreetMap API:** When a trip starts, the service calls the Nominatim API to convert string addresses (e.g., "MG Road, Bangalore") into precise Latitude and Longitude coordinates.
*   **HttpClientFactory:** The geocoding service is registered using `AddHttpClient`, ensuring proper lifecycle management and header configuration (User-Agent).

### ⏱️ Asynchronous Background Processing
*   **Channel Queue Pattern:** Implemented `System.Threading.Channels` (`ITripQueue`) to safely queue trip requests. When an Admin starts a trip, the details are pushed to the channel, allowing the API to return a `200 OK` immediately without blocking.
*   **Hosted Service (`TripSimulatorService`):** A background worker reads from the channel, calculates the interpolated route between the origin and destination coordinates, and broadcasts the truck's progress to the SignalR hub every second.
*   **Fire-and-Forget Execution:** Trip simulations run concurrently in the background, allowing multiple trucks to be tracked simultaneously without degrading API performance.

### 📨 CQRS Expansions
*   Added `StartTripCommand` to handle the state transition (`Assigned` -> `InTransit`) via MediatR.
*   Added `GetOrderDetailsQuery` to fetch origin/destination strings cleanly without violating Clean Architecture dependencies in the controller.

