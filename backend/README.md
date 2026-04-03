# eFitness Backend

ASP.NET Core backend for the eFitness full-stack application.

---

## Overview

The backend is responsible for handling business logic, data persistence, authentication, and real-time communication.

It is built using Clean Architecture principles and follows the CQRS pattern for better separation of concerns and scalability.

---

## Tech Stack

- ASP.NET Core
- Entity Framework Core
- MediatR (CQRS pattern)
- FluentValidation
- SQL Server
- SignalR (real-time communication)
- Firebase (push notifications)

---

## Architecture

The project follows Clean Architecture:

- Domain Layer → Entities and core business rules  
- Application Layer → CQRS, handlers, validation  
- Infrastructure Layer → Database and external services  
- API Layer → Controllers and endpoints  

---

## Authentication & Security

- JWT Authentication
- Refresh Tokens
- Role-based authorization (Admin, Trainer, Member)
- CAPTCHA protection
- API rate limiting middleware

---

## Features

- Product management (CRUD, filtering, pagination)
- Training plan management
- Support request system with threaded replies
- Notification system with Firebase integration
- Real-time communication using SignalR
- Audit trail tracking for support system actions

---

## Setup

### 1. Configure database connection

Update connection string in appsettings.json

---

### 2. Apply migrations

dotnet ef database update

---

### 3. Run the API

dotnet run

---

## 🗄️ Database

- SQL Server
- Entity Framework Core migrations

---

## Notifications

- Firebase push notifications
- Notification center integration
- Read / unread state support

---

## Real-Time Communication

- SignalR integration
- Trainer ↔ Member messaging
- Typing indicator support

---

## Status

Project is actively under development.

---
