# eFitness

eFitness is a full-stack fitness management application built as a team project.  
The application is designed for fitness centers and supports three user roles: **Admin**, **Trainer**, and **Member**.

The goal of the project was to build a real-world web application with authentication, role-based features, real-time communication, notifications, membership payments, and a modular architecture on both frontend and backend.

## Demo Accounts

Admin: test@efitness.com / Test123!
Trainer: test.trainer@efitness.com / Test123!
Member: test.member@efitness.com / Test123!

## Features

### Authentication and Security
- Login and logout with JWT authentication
- Refresh token support
- Google reCAPTCHA integration
- API rate limiting middleware
- Role-based access control

### Member Features
- Browse products in the shop
- View product details with image gallery and zoom
- Infinite scroll product loading
- Manage membership through Stripe checkout
- View assigned meal plans and training plans
- Communicate with assigned trainer in real time
- Receive and manage notifications
- Submit and track support requests

### Trainer Features
- View assigned members
- Create and manage training plans
- Create and manage meal plans
- Chat with assigned members using SignalR
- Receive notifications
- Submit support requests

### Admin Features
- Manage users
- Manage products
- Upload product images
- Assign trainers to members
- Manage support requests
- Change request statuses and reply to tickets

### Real-Time Communication
- SignalR chat between trainers and members
- Contact list based on trainer-member assignments
- Typing indicator
- Message history

### Notifications
- Firebase backend integration
- Push notification support
- Notification center in the frontend
- Read/unread notification status
- Clear and manage notifications

### Support System
- Support requests for members and trainers
- Admin request management
- Status tracking
- Replies from all roles
- Audit trail for status changes and messages

### Custom Dashboards
- Role-based dashboards
- Customizable dashboard widgets
- User dashboard preferences saved between sessions

## Tech Stack

### Frontend
- Angular
- TypeScript
- RxJS
- SignalR client
- Firebase
- Chart.js
- Lucide icons
- Modular Angular architecture
- Lazy-loaded feature modules

### Backend
- .NET
- ASP.NET Core Web API
- Entity Framework Core
- SQL database
- JWT authentication
- SignalR
- Firebase Admin SDK
- Stripe integration
- FluentValidation
- Serilog
- CQRS pattern
- Clean Architecture

## Architecture

The backend is organized using a layered clean architecture approach:

- Domain – core entities and business rules
- Application – use cases, CQRS handlers, DTOs and validation
- Infrastructure – database, external services and integrations
- API – controllers, middleware, hubs and application entry point
- Tests – unit and integration tests

The frontend is structured using Angular feature modules, shared modules and lazy loading to keep the application maintainable and scalable.

## My Contribution

This project was developed in collaboration with another developer.  
My main responsibilities included:

- Authentication flow with JWT and refresh tokens
- Login/logout functionality
- Google reCAPTCHA integration
- API rate limiting middleware
- Member shop and product browsing
- Infinite scroll product loading
- Product details page with image gallery and zoom
- Admin product management (CRUD)
- Product image upload
- Training plan management
- Trainer-member assignment flow
- SignalR real-time chat
- Typing indicator
- Firebase notification integration
- Notification center with read/unread state
- Support ticket system
- Status tracking and replies
- Audit trail for support requests
- Profile editing with role-based fields
- Custom toast notifications
- Confirmation dialogs
- Customizable user dashboards

## Screenshots

### Landing Page
![Landing](screenshots/landing.png)

### Login
![Login](screenshots/login.png)

### Register
![Register](screenshots/register.png)

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Shop
![Shop](screenshots/shop.png)

### Membership
![Membership](screenshots/membership.png)

### Product Details (Gallery & Zoom)
![Product Details](screenshots/shop.png)

### Chat
![Chat](screenshots/chat.png)

### Real-Time Chat
![Chat Real-time](screenshots/chat-realtime.png)

### Notifications
![Notifications](screenshots/notifications.png)

### Trainer - Members
![Trainer Members](screenshots/trainer-members.png)

### Training Plans
![Training Plan](screenshots/training-plan.png)

### Training Plan CRUD
![Training Plan CRUD](screenshots/training-plan-crud.png)

### Training Plan CRUD (Edit)
![Training Plan CRUD 2](screenshots/training-plan-crud-2.png)

### Admin Support
![Admin Support](screenshots/admin-support.png)

## Development Workflow

The project was developed using Azure DevOps with:

- Feature branches
- Pull requests
- Work item tracking
- Task-based development
- Code reviews before merging

## Project Status

The application is in a near-final stage and contains the main functionality expected from a fitness management platform.  
Some parts of the project may still be improved or extended, especially around deployment configuration, UI polishing and additional testing.

## Running the Project Locally

### Backend

1. Open the backend solution in Visual Studio  
2. Update the connection string in `appsettings.Development.json`  
3. Apply database migrations  
4. Run the API project  

### Frontend

1. Open the frontend folder  
2. Install dependencies:

```bash
npm install
```

3. Start the Angular application:

```bash
npm start
```

The frontend expects the backend API to run on:

```
https://localhost:7260
```

## Environment Configuration

This repository does not include real production secrets.

Before running the project locally, configure:

- Database connection string
- JWT secret
- Firebase project settings
- Stripe keys
- Email settings
- reCAPTCHA keys

Use placeholder values in public configuration files and keep real secrets in local development settings or environment variables.