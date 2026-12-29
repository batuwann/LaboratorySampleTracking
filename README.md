# Laboratory Sample Analysis and Result Tracking System

A web application for managing laboratory sample requests, tracking analysis progress, and viewing results in real time.

## Technologies

- Backend: .NET 10, PostgreSQL, Entity Framework Core
- Frontend: React, Vite, Axios
- Authentication: JWT, BCrypt
- Real-time: SignalR
- Deployment: Docker, Nginx

## Features

- Company registration and login
- Laboratory expert login
- Create and track sample analysis requests
- Manage analysis statuses
- Add laboratory measurements and results
- Role-based access and request ownership
- Pagination and automatic database migrations
- Real-time updates without refreshing the page

## How to Run

**Requirements:** Git and Docker Desktop.

Clone the repository:

```bash
git clone https://github.com/batuwann/LaboratorySampleTracking.git
cd LaboratorySampleTracking
```

Build and start the application:

```bash
docker compose up --build
```

Open the application:

- Frontend: http://localhost:8080
- API: http://localhost:5113
- Scalar: http://localhost:5113/scalar

## How to Use

1. Log in as a Company or register a new company account.
2. Company users create a sample analysis request.
3. Log in as a Laboratory Expert to view incoming requests.
4. Accept a request and start the analysis.
5. Add measurement results while the analysis is in progress.
6. Complete the analysis. Company users can view updated statuses and results without refreshing the page.

## Demo Accounts

| Role | Email | Password |
|---|---|---|
| Laboratory Expert | expert@lab.com | Expert123! |
| Company | company@test.com | Company123! |

## Architecture

The backend uses a layered architecture:

**Controller → Service → Generic Repository → Data**

The database contains one-to-many relationships between Users and Analysis Requests, and between Analysis Requests and Analysis Updates.

## Project Structure

- `LaboratorySampleTracking.Api` – Backend
- `LaboratorySampleTracking-web` – Frontend
- `docker-compose.yml` – Application services

GitHub: https://github.com/batuwann/LaboratorySampleTracking