# CryptoCop - Vefþjónustur Final Assignment

A comprehensive .NET Core web application demonstrating modern software architecture patterns and technologies taught in the Vefþjónustur course at Reykjavík University, winter 2025. This project showcases the implementation of clean architecture, microservices communication, and enterprise-level development practices.

This final assignment project served as a practical demonstration of key concepts covered in the Vefþjónustur course, including:

- **Clean Architecture** principles with layered separation of concerns
- **Repository Pattern** for data access abstraction
- **Dependency Injection** for service management
- **JWT Authentication** and security best practices
- **Message Queuing** with RabbitMQ for asynchronous processing
- **Container Orchestration** with Docker and Docker Compose
- **Entity Framework Core** migrations and database design
- **RESTful API** design and implementation

## Running the Application

I am not including setup and running instructions, as the assignment relied on a mock API for Messari data, which is not available anymore.

## Technology Stack

### Core Technologies
- **C# / .NET 6+** - ASP.NET Core Web API framework
- **Entity Framework Core** - Object-Relational Mapping with PostgreSQL
- **RabbitMQ** - Message broker for inter-service communication
- **Docker & Docker Compose** - Containerization and service orchestration
- **PostgreSQL** - Relational database management

### Supporting Technologies
- **JWT Bearer Tokens** - Authentication and authorization
- **HttpClient** - External API integration
- **SendGrid** - Email service integration
- **Swagger/OpenAPI** - API documentation

## Architecture Overview

The project implements **Clean Architecture** with four distinct layers:

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│         (API Controllers)           │
├─────────────────────────────────────┤
│         Service Layer               │
│         (Business Logic)            │
├─────────────────────────────────────┤
│         Repository Layer            │
│         (Data Access)               │
├─────────────────────────────────────┤
│         Domain Layer                │
│         (Models & Entities)         │
└─────────────────────────────────────┘
```

### Layer Responsibilities

- **API Layer** (`Cryptocop.Software.API`): REST endpoints, middleware, and request handling
- **Service Layer** (`Cryptocop.Software.API.Services`): Business logic, external integrations, and validation
- **Repository Layer** (`Cryptocop.Software.API.Repositories`): Data persistence and database operations
- **Model Layer** (`Cryptocop.Software.API.Models`): Data transfer objects, entities, and contracts

### Design Patterns Demonstrated

- **Repository Pattern**: Abstracts data access operations
- **Service Pattern**: Encapsulates business logic
- **Dependency Injection**: Loose coupling and testability
- **Background Worker Pattern**: Asynchronous processing with hosted services
- **Message Queue Pattern**: Decoupled inter-service communication

## License

This project is developed as part of a university assignment and is not licensed for commercial use, redistribution, or modification.
