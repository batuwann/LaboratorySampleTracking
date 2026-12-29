# Laboratory Sample Analysis and Result Tracking System

A web application for managing laboratory sample analysis requests. Companies can submit food, water, and soil samples, while laboratory experts manage the analysis process and publish results.

## Technologies

- **Backend:** .NET 10 Web API, Entity Framework Core, PostgreSQL
- **Frontend:** React, Vite, Axios
- **Authentication:** JWT, BCrypt
- **Other:** SignalR, FluentValidation, Serilog, Scalar
- **Deployment:** Docker, Docker Compose, Nginx

## Features

- Company registration and login
- Role-based access (Company and LabExpert)
- Create and track sample analysis requests
- Laboratory status and measurement updates
- Request ownership and authorization checks
- Paginated request listing
- Real-time updates with SignalR

## Architecture

```text
Controller → Service → Generic Repository → Data
```

The application uses a one-to-many relationship between `AnalysisRequest` and `AnalysisUpdate`.

## How to Run

**Requirements:** Docker Desktop and Git.

1. Clone the repository:

```bash
git clone https://github.com/batuwann/LaboratorySampleTracking.git
cd LaboratorySampleTracking
```

2. Build and start all services:

```bash
docker compose up --build
```

3. Open the application:

- Frontend: http://localhost:8080
- API: http://localhost:5113
- API Documentation (Scalar): http://localhost:5113/scalar

To stop the application, press `Ctrl + C`.

To stop and remove containers:

```bash
docker compose down
```

## Demo Accounts

| Role | Email | Password |
|---|---|---|
| LabExpert | expert@lab.com | Expert123! |
| Company | company@test.com | Company123! |

## How to Use

- **Company:** Register or log in, create a sample request, and follow its analysis progress.
- **LabExpert:** Log in, manage requests, update statuses, and add measurement results.

Companies can only access their own requests. Analysis updates are available in real time through SignalR.

---

**GitHub:** https://github.com/batuwann/LaboratorySampleTracking