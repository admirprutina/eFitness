eFitness is a full-stack fitness management application developed as a team project.
The system supports three roles: Admin, Trainer and Member.

Main features of the application:

Member shop with product browsing, orders and Stripe-based memberships
Real-time communication between trainers and members
Notification system with Firebase push notifications
Support ticket system with status tracking and replies
Admin panel for user management, product management and trainer assignments
Trainer features for creating meal plans and training plans for assigned members

Technologies used:

Angular (frontend)
.NET (backend)
REST API
SQL database
The project follows clean architecture and CQRS pattern.
It uses JWT authentication with refresh tokens, validation, pagination and filtering across modules.
Developed in collaboration with another developer using Azure DevOps (feature branches, pull requests).
The application is in a near-final stage, with the remaining work dependent on finalizing the remaining features by the other team member.

My contribution:

Authentication and security:

Implemented login/logout with JWT and refresh tokens
Integrated Google reCAPTCHA
Added rate limiting middleware for API protection

Shop and products:

Developed member shop with infinite scroll
Implemented product details with image gallery and zoom
Built admin product management (CRUD)
Added image upload for products
Implemented filtering, validation and pagination

Training plans:

Implemented CRUD for training plans
Enabled trainers to create plans for assigned members
Added training sessions (with seeding)
Implemented filtering, validation and pagination

Trainer-member system and chat:

Implemented trainer-member assignment
Built real-time chat using SignalR
Added contact list for assigned members
Implemented typing indicator

Notifications:

Integrated Firebase on backend
Built notification center on frontend
Enabled viewing and managing notifications

Support system:

Implemented support requests for members and trainers
Enabled admin to manage requests and change status
Added replies from all roles
Implemented audit trail for status changes and messages

Profile and UI:

Implemented profile editing with role-based fields
Added custom toast notifications
Added confirmation dialogs

Backend:

Clean architecture (Domain, Application, Infrastructure, API)
CQRS pattern
FluentValidation
Pagination and filtering
Unit and integration tests
EF Fluent API configuration and data seeding
Async/await with cancellation tokens

Frontend:

Angular components and modules
Lazy loading
Structured modular architecture