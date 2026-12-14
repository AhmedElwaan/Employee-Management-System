# Employee Management System

A web-based Employee Management System built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**, following a layered architecture to ensure maintainability, separation of concerns, and organized application development.

## Project Overview

The Employee Management System is designed to simplify employee and department management through a centralized web application.

It provides administrators with the ability to manage employee records, organize departments, assign employees to departments, and control application access through authentication and role-based authorization.

The application follows a layered architecture and uses the Repository and Unit of Work patterns to separate business logic from data access.

## Technologies Used

| Category | Technologies |
|---|---|
| Backend | C#, ASP.NET Core MVC |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Architecture | Layered Architecture |
| Design Patterns | Repository Pattern, Unit of Work |
| Object Mapping | AutoMapper |
| Frontend | Razor Views, HTML, CSS |
| UI Framework | Bootstrap |
| JavaScript | jQuery |
| Validation | Client-Side Validation |
| Database Management | EF Core Migrations |

## Architecture

The application follows a layered architecture to separate responsibilities and improve maintainability.

```text
Employee Management System
│
├── Presentation Layer
│   ├── Controllers
│   ├── Views
│   ├── ViewModels
│   └── wwwroot
│
├── Business Logic Layer
│   ├── Services
│   └── Business Rules
│
├── Data Access Layer
│   ├── Repositories
│   ├── UnitOfWork
│   └── ApplicationDbContext
│
└── Database
    └── SQL Server
```

*Note: Adapt the structure above if your actual solution uses different project or folder names.*

## Key Features

### 1. Employee Management
- Create new employee records.
- View employee details.
- Update employee information.
- Delete employee records.
- Manage employee department assignments.

### 2. Department Management
- Create and manage departments.
- View department information.
- Update department details.
- Delete departments.
- Establish relationships between employees and departments.

### 3. Authentication and Authorization

Integrated ASP.NET Core Identity to manage application users and secure access.

Features include:
- User authentication.
- User management.
- Role-based authorization.
- Secure password management.
- Password recovery functionality.

### 4. Password Recovery and Email Notifications

Implemented password recovery functionality with email notifications to help users regain access to their accounts.

### 5. Database Management

Used Entity Framework Core and SQL Server for database operations.

Implementation includes:
- Code-First approach.
- Entity relationships.
- Database migrations.
- Schema versioning.
- Relational department and employee assignments.

### 6. Repository and Unit of Work Patterns

Applied Repository and Unit of Work patterns to organize database operations.

- Repository Pattern abstracts data access logic.
- Unit of Work coordinates database operations.
- Improves separation of concerns.
- Makes application components easier to maintain and test.

### 7. AutoMapper and View Models

Integrated AutoMapper and strongly typed View Models to improve data handling between application layers.

Benefits include:
- Separation between database entities and presentation models.
- Simplified object mapping.
- Better maintainability.
- Organized data transfer between controllers and views.

### 8. Responsive User Interface

Built responsive web interfaces using Razor Views and Bootstrap.

Frontend features include
