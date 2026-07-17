# Product Management API

## Overview

This project is a RESTful Web API developed using ASP.NET Core 8 following Clean Architecture principles. It provides CRUD operations for Products and Items with JWT Authentication, Repository Pattern, Unit of Work, Validation, Logging, and Unit Testing.

---

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- SQL Server
- Entity Framework Core
- JWT Authentication
- AutoMapper
- FluentValidation
- Serilog
- Swagger/OpenAPI
- xUnit
- Moq
- Docker

---

## Features

- User Registration
- User Login
- JWT Authentication
- Refresh Token
- Product CRUD Operations
- Item CRUD Operations
- Repository Pattern
- Unit of Work
- Global Exception Handling
- FluentValidation
- Structured Logging using Serilog
- Swagger Documentation
- Unit Testing

---

## Project Structure

ProductManagementAPI.API

ProductManagementAPI.Application

ProductManagementAPI.Domain

ProductManagementAPI.Infrastructure

ProductManagementAPI.Tests

---

## Run the Project

1. Clone the repository

2. Update the SQL Server connection string in appsettings.json

3. Apply migrations

```
Update-Database
```

4. Run the project

5. Open Swagger

```
https://localhost:{port}/swagger
```

---

## Docker

Docker configuration files are included.

- Dockerfile
- docker-compose.yml

Build command:

```
docker-compose up --build
```

---

## Testing

Frameworks used:

- xUnit
- Moq

Run tests:

```
dotnet test
```

---

## Author

Rucha Pathak
