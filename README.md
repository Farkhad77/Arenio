# Arenio (Topla) — Football Pitch Booking Platform

A full-stack football pitch rental and booking platform built with ASP.NET Core 8, React, and PostgreSQL. The platform connects football players with stadium owners, allowing users to discover available football pitches, manage reservations, and handle stadium operations through a centralized system.

**Repository:** [github.com/Farkhad77/Arenio](https://github.com/Farkhad77/Arenio)

## Overview

Arenio (Topla) is designed to simplify the football pitch rental process by providing a digital marketplace where users can explore stadiums, check availability, and book time slots.

The application includes a backend API built with ASP.NET Core 8, a React frontend, and supporting infrastructure for caching, asynchronous messaging, authentication, and deployment.

## Key Features

### Authentication & Authorization
- JWT-based authentication.
- Role-based access control.
- Email verification using OTP.
- Password reset functionality.
- Refresh token management.
- User account blocking and access control.
- Stadium owner registration and approval workflow.

### Stadium Management
- Create and manage football stadium listings.
- Support for different pitch sizes (5v5, 7v7, 11v11).
- Stadium information including location, pricing, surface type, and operating hours.
- Stadium image upload and persistent file storage.
- Stadium verification and activation workflow.

### Booking System
- Stadium reservation management.
- Time-slot availability handling.
- Redis-based booking locks to reduce concurrent booking conflicts.
- Booking cancellation restrictions.
- Dynamic pricing based on peak hours.
- Configurable booking durations.

### Backend Infrastructure
- Redis caching and temporary data management.
- RabbitMQ integration for asynchronous messaging.
- Background processing and Outbox pattern.
- PostgreSQL database with Entity Framework Core.
- Separation of concerns through Clean Architecture.

## Technology Stack

| Category | Technology |
|---|---|
| Language | C# |
| Backend | ASP.NET Core 8 Web API |
| Architecture | Clean Architecture / Onion Architecture |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| Authentication | JWT |
| Caching | Redis |
| Message Broker | RabbitMQ |
| Frontend | React, JavaScript, Vite |
| Containerization | Docker |
| Orchestration | Docker Compose |
| Web Server | Nginx |

## Architecture

The backend follows a layered architecture to separate business logic, application workflows, infrastructure concerns, and API presentation.

```text
Arenio
│
├── src
│   ├── Core
│   │   ├── Arenio.Domain
│   │   └── Arenio.Application
│   │
│   ├── Infrastructure
│   │   ├── Arenio.Infrastructure
│   │   └── Arenio.Persistence
│   │
│   └── Presentation
│       └── Arenio.WebAPI
│
├── topla-web
│
├── deploy
│
├── Dockerfile
├── docker-compose.yml
└── Arenio.sln
```

### Architectural Responsibilities

- **Domain:** Core business entities, rules, and domain logic.
- **Application:** Application use cases, business workflows, and abstractions.
- **Infrastructure:** External integrations and infrastructure implementations.
- **Persistence:** Database configuration, Entity Framework Core, and data access.
- **WebAPI:** HTTP endpoints, authentication, authorization, and API presentation.
- **Frontend:** React-based user interface.

## Infrastructure & Engineering Decisions

### Redis
Redis is used for caching and temporary application data. It also supports time-sensitive operations such as booking locks and authentication workflows.

### RabbitMQ
RabbitMQ provides asynchronous messaging capabilities, helping decouple background operations from HTTP request processing.

### Booking Concurrency
Redis-based distributed locks are used to reduce the risk of conflicting reservations when multiple users attempt to book the same stadium time slot.

### Database
PostgreSQL is used as the primary relational database, with Entity Framework Core managing persistence and database migrations.

### Docker
The application uses Docker Compose to coordinate its services:

- ASP.NET Core API
- PostgreSQL
- Redis
- RabbitMQ
- React frontend served through Nginx

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker Desktop
- Docker Compose
- Node.js (for local frontend development)

### Run with Docker

1. Clone the repository:

```bash
git clone https://github.com/Farkhad77/Arenio.git
cd Arenio
```

2. Configure your environment variables using the provided deployment environment example.

3. Start the application:

```bash
docker compose --env-file deploy/.env up --build -d
```

4. Check running containers:

```bash
docker compose ps
```

The Docker configuration exposes the frontend through port `80` and the backend API internally on port `5077`.

**Important:** Configure your database, JWT, SMTP, and RabbitMQ credentials before starting the application. Never commit production secrets to source control.

## Deployment

The project includes Docker-based deployment configuration designed for a Linux VPS environment.

The deployment setup includes:

- Multi-stage Docker builds for the .NET API.
- PostgreSQL persistent storage.
- Redis and RabbitMQ services.
- Persistent stadium image storage.
- Nginx frontend serving.
- Environment-based configuration.

## Project Goals

The primary goal of Arenio is to demonstrate how a real-world booking platform can be developed using modern backend engineering practices, scalable application architecture, and containerized infrastructure.

## Author

**Farhad Ramazanov**

Computer Engineering Student | Junior .NET Backend Developer

- GitHub: [@Farkhad77](https://github.com/Farkhad77)
- Project: [Arenio / Topla](https://github.com/Farkhad77/Arenio)

**Core Interests:** Backend Development, Distributed Systems, Software Architecture, and Database Engineering.
