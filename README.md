# User Onboarding and Approval Platform

This project provides a secure onboarding and approval workflow for users, featuring:
- .NET Core backend API
- React frontend
- PostgreSQL persistence
- RabbitMQ workflow decoupling
- Dockerized, stateless, horizontally scalable architecture

## Structure
- `backend/` - .NET Core REST API
- `frontend/` - React admin/user UI
- `workflow/` - Workflow processor service
- `docker/` - Docker and orchestration files

## Features
- User self-registration (PENDING state)
- Admin approval/rejection
- Secure password hashing
- JWT authentication
- Secrets via environment variables
- Role-based UI

## Getting Started
1. Clone the repo
2. Configure environment variables
3. Build and run with Docker Compose

## Documentation
See each folder for details and configuration.