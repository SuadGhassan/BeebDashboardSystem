# Dashboard System

Simple dashboard built with **ASP.NET Core MVC** and a **RESTful API**.

Users can register, log in, log out, and view basic registration statistics on a protected dashboard.

## Live Demo

**Live URL:** https://beeb-users-dashboard-b0aahya7ahbeatd0.switzerlandnorth-01.azurewebsites.net

## Features

- Register a new user (`username`, `password`, `gender`)
- Login / Logout
- Protected dashboard showing:
  - Total registered users
  - Users count by gender (Male / Female)
- Passwords are stored as hashes (not plain text)

## Tech Stack

- ASP.NET Core 9 (MVC)
- Entity Framework Core + SQLite
- Cookie Authentication
- Bootstrap

## Run Locally

Requirements:
- [.NET 9 SDK](https://dotnet.microsoft.com/download)

```bash
cd DashboardSystem
dotnet restore
dotnet run
```

Open: `http://localhost:5080`  
(or the URL shown in the terminal)

### Quick test flow

1. Go to **Register** and create a user
2. **Login** with the same username and password
3. Open **Dashboard** to see the stats
4. Click **Logout**

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| `POST` | `/api/auth/register` | No | Create a new user |
| `POST` | `/api/auth/login` | No | Login and create auth cookie |
| `POST` | `/api/auth/logout` | No | Logout |
| `GET` | `/api/stats` | Yes | Get dashboard statistics |

### Example requests

**Register**
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "ahmad",
  "password": "1234",
  "gender": "Male"
}
```

**Login**
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "ahmad",
  "password": "1234"
}
```

**Stats**
```http
GET /api/stats
```

Example response:
```json
{
  "totalUsers": 2,
  "byGender": {
    "male": 1,
    "female": 1
  }
}
```

## Project Structure

```
DashboardSystem/
├── Controllers/        # MVC + API controllers
│   └── Api/
├── Data/               # EF Core DbContext
├── Models/
├── ViewModels/
├── Views/              # Login, Register, Dashboard
└── wwwroot/            # CSS / JS
```

## Notes

- Gender is an enum; accepted values: `Male` or `Female`
- API validation returns `{ message, errors }` on invalid requests
- Dashboard page and `/api/stats` require authentication
- SQLite database file is created automatically on first run
