# 🎮 Game Store RESTful API

A robust, fully functional REST API for managing a video game store catalog. Built with modern C# standards, minimal APIs, and asynchronous programming.

## 🚀 Tech Stack
* **Framework:** .NET 8 / ASP.NET Core
* **Language:** C#
* **Database:** SQLite
* **ORM:** Entity Framework Core (EF Core)
* **Architecture:** DTO Pattern, Dependency Injection

## 💡 Key Features
* **CRUD Operations:** Full Create, Read, Update, and Delete functionality for games.
* **Asynchronous Data Access:** All database queries utilize `async/await` and EF Core's async methods (`ToListAsync`, `SaveChangesAsync`, etc.) for maximum performance and thread safety.
* **Optimized Reads:** Implemented `.AsNoTracking()` for GET endpoints to reduce memory overhead and improve response times.
* **Data Transfer Objects (DTOs):** Strict separation between database entities and client-facing models to prevent over-fetching and secure sensitive data.
* **Pattern Matching:** Utilized modern C# 12 features (e.g., Declaration patterns) for cleaner and more readable code.

## 🛠️ How to Run Locally
1. Clone the repository.
2. Open the terminal in the project directory.
3. Apply database migrations to create the SQLite database:
   `dotnet ef database update`
4. Run the application:
   `dotnet run`
