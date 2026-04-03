# eFitness Frontend

Angular frontend for the eFitness full-stack application.

---

## Overview

The frontend provides a modern user interface for interacting with the eFitness system.

It is built using Angular with a modular architecture and supports role-based views for different user types.

---

## Tech Stack

- Angular
- RxJS
- TypeScript
- Modular architecture

---

## Roles

- Admin
- Trainer
- Member

Each role has a dedicated UI and permissions.

---

## Features

- Authentication (login/logout)
- Role-based UI navigation
- Product management (CRUD, filtering, pagination)
- Training plan management
- Support request system
- Notification center (read/unread management)
- Real-time messaging using SignalR
- Infinite scroll loading

---

## Notifications

- Integrated notification center
- Real-time updates
- Firebase push notification support

---

## Real-Time Communication

- SignalR-based messaging
- Trainer ↔ Member chat
- Typing indicator support

---

## Setup

### 1. Install dependencies

npm install

---

### 2. Run application

ng serve

---

### 3. Open in browser

http://localhost:4200

---

## Project Structure

- Feature-based modules
- Shared module for reusable components
- Layout module for application structure
- Lazy-loaded modules

---

## Status

Project is actively under development.

---

