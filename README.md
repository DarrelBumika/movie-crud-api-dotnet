# Movie API

A RESTful CRUD API for managing movies, built with ASP.NET Core and Entity Framework Core.

## Overview

This project is a simple Movie API that allows you to perform CRUD (Create, Read, Update, Delete) operations on movie records. It uses SQL Server as the database and Entity Framework Core as the ORM.

## Technologies

- **.NET 10.0** - Target framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core 10.0** - ORM for database operations
- **SQL Server** - Database
- **Scalar** - Interactive API documentation

## Project Structure

```
MovieAPI/
├── Controllers/
│   └── MovieController.cs    # API endpoints
├── Data/
│   └── MovieDbContext.cs     # Database context
├── Dtos/
│   ├── CreateMovieRequest.cs # DTO for creating movies
│   ├── UpdateMovieRequest.cs # DTO for updating movies
│   └── MovieResponse.cs      # DTO for movie responses
├── Models/
│   └── Movie.cs              # Movie entity model
├── Services/
│   ├── IMovieService.cs      # Service interface
│   └── MovieService.cs       # Service implementation
├── Migrations/               # EF Core migrations
├── Program.cs                # Application entry point
└── appsettings.json          # Configuration
```

## Movie Model

| Property    | Type      | Required | Description              |
|-------------|-----------|----------|--------------------------|
| Id          | int       | Yes      | Unique identifier        |
| Title       | string    | Yes      | Movie title              |
| Director    | string    | Yes      | Director name            |
| ReleaseYear | int?      | No       | Year of release          |
| Genre       | string?   | No       | Movie genre              |
| Rating      | decimal?  | No       | Movie rating             |

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB or full instance)
- IDE (Visual Studio, VS Code, or JetBrains Rider)

## Configuration

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=MoviesDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## Getting Started

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MovieAPI
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Apply database migrations**
   ```bash
   dotnet ef database update --project MovieAPI
   ```

4. **Run the application**
   ```bash
   dotnet run --project MovieAPI
   ```

5. **Access the API**
   - API Base URL: `https://localhost:<port>`
   - Scalar API Docs: `https://localhost:<port>/scalar/v1`

## API Endpoints

| Method | Endpoint       | Description          |
|--------|----------------|----------------------|
| GET    | /Movie         | Get all movies       |
| GET    | /Movie/{id}    | Get movie by ID      |
| POST   | /Movie         | Create a new movie   |
| PUT    | /Movie/{id}    | Update a movie       |
| DELETE | /Movie/{id}    | Delete a movie       |

### Example Requests

#### Create a Movie (POST /Movie)
```json
{
  "title": "Inception",
  "director": "Christopher Nolan",
  "releaseYear": 2010,
  "genre": "Sci-Fi",
  "rating": 8.8
}
```

#### Update a Movie (PUT /Movie/{id})
```json
{
  "title": "Inception",
  "director": "Christopher Nolan",
  "releaseYear": 2010,
  "genre": "Science Fiction",
  "rating": 9.0
}
```

## NuGet Packages

- `Microsoft.AspNetCore.OpenApi` - OpenAPI support
- `Microsoft.EntityFrameworkCore` - EF Core
- `Microsoft.EntityFrameworkCore.SqlServer` - SQL Server provider
- `Microsoft.EntityFrameworkCore.Tools` - EF Core CLI tools
- `Scalar.AspNetCore` - API documentation UI

## License

This project is for learning purposes.