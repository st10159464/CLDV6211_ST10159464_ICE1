# MvcMovie (.NET 10 ASP.NET Core MVC Tutorial Project)

This project is a **full working ASP.NET Core MVC application** based on the Microsoft Learn **9-part MVC tutorial** using **.NET 10** and **Visual Studio**.

It demonstrates:
- MVC structure with **Models, Views, and Controllers**
- A **HelloWorldController** for the early tutorial sections
- A **Movie** model with validation attributes
- **Entity Framework Core** with **SQL Server LocalDB**
- Full **CRUD** functionality for movies
- **Search and filter** by title and genre
- A simple seeded database with starter movie records

## Tutorial alignment
This project follows the Microsoft Learn tutorial series that starts with creating an ASP.NET Core MVC app and ends with adding database support, CRUD pages, validation, and search. The tutorial uses **ASP.NET Core MVC**, a `Movie` data model, a `DbContext`, and SQL Server LocalDB in the .NET 10 version.

## Requirements
Install the following before running the project:
- **Visual Studio 2022** with the **ASP.NET and web development** workload
- **.NET 10 SDK**
- **SQL Server Express LocalDB** (installed with Visual Studio in most cases)

The Learn tutorial for the current release specifies creating an **ASP.NET Core Web App (Model-View-Controller)** in Visual Studio and selecting **.NET 10.0 (Standard Term Support)**. The EF Core SQL Server provider package is available for .NET 10.

## How to open in Visual Studio
1. Extract the project zip.
2. Open **MvcMovie.sln** if you create a solution in Visual Studio, or open the **MvcMovie** folder directly.
3. Allow package restore.
4. Build the project.

## NuGet packages used
Add or restore these package references if Visual Studio does not do it automatically:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.0" />
<PackageReference Include="Microsoft.VisualStudio.Web.CodeGeneration.Design" Version="10.0.0" />
```

The SQL Server provider package and the ASP.NET Core code-generation package both have .NET 10 releases available on NuGet.

## Database setup
This project uses the connection string below in `appsettings.json`:

```json
"ConnectionStrings": {
  "MvcMovieContext": "Server=(localdb)\\mssqllocaldb;Database=MvcMovieContext-3f0b31d2;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

The Microsoft Learn tutorial’s database section registers a `DbContext` with `AddDbContext` and uses a connection string from `appsettings.json` for local development with SQL Server LocalDB.

## Create the database in Visual Studio
Use **Package Manager Console**:

```powershell
Add-Migration InitialCreate
Update-Database
```

Or use the terminal:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

After the database is created, run the application. On startup, the `SeedData` class inserts sample movies if the table is empty.

## Run the application
Press **Ctrl + F5** in Visual Studio.

Open these pages:
- `/` → Home page
- `/HelloWorld` → tutorial controller/view example
- `/Movies` → full movie management system

## Main folders and files
- `Controllers/HomeController.cs`
- `Controllers/HelloWorldController.cs`
- `Controllers/MoviesController.cs`
- `Models/Movie.cs`
- `Models/MovieGenreViewModel.cs`
- `Models/SeedData.cs`
- `Data/MvcMovieContext.cs`
- `Views/Movies/*`
- `Program.cs`
- `appsettings.json`

## Features completed from the tutorial
### Part 1: Create the MVC app
Created the ASP.NET Core MVC project structure using .NET 10.

### Part 2: Add a controller
Added `HelloWorldController` with `Index` and `Welcome` actions.

### Part 3: Add a view
Added Razor views for the HelloWorld controller.

### Part 4: Add a model
Added the `Movie` model and a `MovieGenreViewModel`.

### Part 5: Work with SQL
Added `MvcMovieContext`, SQL Server configuration, and connection string support.

### Part 6: Controller methods and views for movies
Added `MoviesController` with full CRUD views.

### Part 7: Search and filter
Added title search and genre filtering.

### Part 8: Validation
Added validation attributes to the `Movie` model.

### Part 9: Final working MVC application
Completed a usable web application with seeded data and navigation.

## GitHub submission steps
1. Create a new repository on GitHub.
2. In Visual Studio, select **Git > Create Git Repository** or use GitHub Desktop.
3. Push the project.
4. Make the repository **public** before submitting.
5. Submit the GitHub URL.

Example:

```text
https://github.com/yourusername/MvcMovie
```

## Notes for your lecturer
This submission was built to match the Microsoft Learn MVC tutorial structure and concepts, but you should still **run it once in Visual Studio**, create the migration, update the database, and push your own copy to GitHub so the final repository belongs to you.
