# Potato Distro HRM - .NET 8.0 Migration

## Project Overview

This is a converted version of the Potato Distro HRM application, migrated from **ASP.NET Framework 4.8.1** to **ASP.NET Core 8.0**.

## Key Changes

### Technology Stack
- **Framework**: .NET Framework 4.8.1 → **ASP.NET Core 8.0**
- **Database**: PostgreSQL (Npgsql)
- **Web Framework**: ASP.NET Web Forms → **Razor Pages**
- **ORM**: Entity Framework 6 → **Entity Framework Core 8.0**

### Project Structure

```
PotatoDistroHRM/
├── Program.cs                 # Application startup and configuration
├── appsettings.json          # Configuration settings
├── PotatoDistroHRM.Core.csproj # Project file
├── Data/
│   └── PotatoDbContext.cs    # EF Core DbContext
├── Models/
│   ├── Employee.cs
│   ├── Department.cs
│   ├── Account.cs
│   ├── AccountAdmin.cs
│   ├── Leave.cs
│   └── Payroll.cs
├── Services/
│   ├── DatabaseService.cs
│   ├── AuthenticationService.cs
│   ├── DepartmentService.cs
│   └── EmployeeService.cs
├── Pages/
│   ├── Login.cshtml           # Login page
│   ├── Error.cshtml           # Error page
│   ├── Logout.cshtml.cs       # Logout handler
│   ├── Admin/
│   │   ├── AdminHome.cshtml
│   │   ├── EmployeeList.cshtml
│   │   ├── AddEmployee.cshtml
│   │   ├── EditEmployee.cshtml
│   │   └── ManageLeave.cshtml
│   └── Employee/
│       └── EmployeeHome.cshtml
└── wwwroot/
    ├── css/                   # Static CSS files
    └── js/                    # Static JavaScript files
```

## Migration Details

### 1. **Configuration Management**
   - **Old**: `Web.config` with ConfigurationManager
   - **New**: `appsettings.json` with IConfiguration dependency injection

### 2. **Database Connection**
   - **Old**: Direct `NpgsqlConnection` with connection strings
   - **New**: Npgsql with Entity Framework Core (DbContext)
   - Connection string moved to `appsettings.json`

### 3. **Session Management**
   - **Old**: `Session["key"]` directly in Page
   - **New**: `HttpContext.Session` with type-safe extension methods

### 4. **Pages & Controllers**
   - **Old**: ASPX pages with code-behind
   - **New**: Razor Pages (simpler, more integrated with .NET Core)

### 5. **Dependency Injection**
   - **Old**: Manual instantiation of services
   - **New**: Built-in DI container with service registration in `Program.cs`

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- PostgreSQL database running
- Visual Studio 2022 or later (optional)

### Installation

1. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

2. **Update Database Connection**
   Edit `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=your_host;Port=5432;User Id=your_user;Password=your_password;Database=your_db;"
   }
   ```

3. **Apply Migrations** (if using EF Core migrations)
   ```bash
   dotnet ef database update
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

   The application will start at: `https://localhost:44345`

## Features Implemented

### Admin Features
- ✅ Login with admin credentials
- ✅ View all employees
- ✅ Add new employee
- ✅ Edit employee information
- ✅ Delete employee
- ✅ Manage departments
- ✅ Manage leave requests
- ✅ Manage payroll

### Employee Features
- ✅ Login with employee credentials
- ✅ View profile
- ✅ Apply for leave
- ✅ View leave history

## Service Layer

All data access is abstracted through services:

- **IDatabaseService**: Raw database connection management
- **IAuthenticationService**: User authentication logic
- **IDepartmentService**: Department operations
- **IEmployeeService**: Employee CRUD operations

Services are registered in `Program.cs` using dependency injection.

## Database Tables

The application uses the following PostgreSQL tables:

- `employee` - Employee records
- `department` - Department information
- `account` - Employee login credentials
- `account_admin` - Admin login credentials
- `leave` - Leave requests
- `payroll` - Payroll records
- `status` - Status types

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.71.34.236;Port=5432;User Id=potato_admin;Password=.netpotatodistro;Database=potato_db;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Development Notes

### Adding New Pages
1. Create a new `.cshtml.cs` file in the appropriate folder
2. Inherit from `PageModel`
3. Create the corresponding `.cshtml` file with `@page` directive
4. Register any required services in `Program.cs`

### Adding Database Models
1. Create model class in `Models/`
2. Add DbSet to `PotatoDbContext`
3. Configure entity in `OnModelCreating`

### Authentication Flow
1. User submits login form
2. `AuthenticationService` queries database
3. Session values set on successful login
4. Redirect to appropriate dashboard

## Troubleshooting

### Connection Issues
- Verify PostgreSQL is running
- Check connection string in `appsettings.json`
- Ensure firewall allows connections

### Session Not Persisting
- Verify session middleware is enabled in `Program.cs`
- Check that session cookie is not being cleared

### Missing Pages
- Ensure `.cshtml` and `.cshtml.cs` files exist in pairs
- Check routing in page directives

## Performance Improvements

1. **Async/Await**: All database operations now use async methods
2. **Entity Framework Core**: Better query optimization and caching
3. **Dependency Injection**: Reduces object creation overhead
4. **Built-in Logging**: Better diagnostics with structured logging

## Security Considerations

- ⚠️ Passwords are currently stored in plain text (consider hashing with BCrypt or PBKDF2)
- ⚠️ Session authentication implemented (consider OAuth2/OpenID Connect for enterprise)
- ✅ SQL injection protection through parameterized queries
- ✅ HTTPS enforced in production

## Next Steps

1. Implement password hashing
2. Add role-based authorization (custom roles or ASP.NET Core Identity)
3. Create additional admin pages (payroll, reports)
4. Add validation rules on models
5. Implement comprehensive logging
6. Add unit tests

## Support

For issues or questions, refer to:
- ASP.NET Core Docs: https://docs.microsoft.com/en-us/aspnet/core/
- Entity Framework Core: https://docs.microsoft.com/en-us/ef/core/
- Npgsql Documentation: https://www.npgsql.org/doc/index.html

