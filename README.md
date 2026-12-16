# Cinema Booking System

A backend application for browsing movies, checking showtimes and booking cinema seats, while preventing the same seat from being booked twice.

## Features

- Browse movies and their details
- View available showtimes
- View available seats for a showtime
- Book and cancel tickets
- User registration and login
- Admin management of movies, halls and showtimes

## Tech Stack

- C# / ASP.NET Core Web API
- Entity Framework Core
- SQL Server

## Getting Started

### Prerequisites

- .NET SDK
- SQL Server
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Installation

1. Clone the repository
   ```bash
   git clone https://github.com/muhammad0523027-dotcom/REPO-NAME.git
   cd REPO-NAME
   ```
2. Set your connection string in `appsettings.json`
3. Apply the database migrations
   ```bash
   dotnet ef database update
   ```
4. Run the application
   ```bash
   dotnet run
   ```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Log in |
| GET | `/api/movies` | List all movies |
| GET | `/api/movies/{id}` | Get movie details |
| GET | `/api/showtimes` | List showtimes |
| GET | `/api/showtimes/{id}/seats` | Get available seats |
| POST | `/api/bookings` | Create a booking |
| DELETE | `/api/bookings/{id}` | Cancel a booking |

## Author

**Mohamed Kareem**

- [GitHub](https://github.com/muhammad0523027-dotcom)
- [LinkedIn](https://www.linkedin.com/in/muhamed-kareem-23b5802a7/)