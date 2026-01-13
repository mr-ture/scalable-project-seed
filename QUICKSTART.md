# Quick Start Guide

## Getting Started in 5 Minutes

### 1. Prerequisites
Ensure you have [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed:
```bash
dotnet --version  # Should show 10.x.x
```

### 2. Build the Solution
```bash
cd /path/to/scalable-project-seed
dotnet restore
dotnet build
```

### 3. Run the API
```bash
cd src/API
dotnet run
```
✅ API running at: `https://localhost:7001`  
✅ Swagger UI: `https://localhost:7001/swagger`

### 4. Run the Blazor Frontend (New Terminal)
```bash
cd src/Web
dotnet run
```
✅ Web app running at: `http://localhost:5000`

### 5. Test the API

**Create a User:**
```bash
curl -X POST https://localhost:7001/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john@example.com",
    "password": "SecurePass123"
  }'
```

**Get All Users:**
```bash
curl https://localhost:7001/api/users
```

**Create a Product:**
```bash
curl -X POST https://localhost:7001/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Sample Product",
    "description": "A great product",
    "price": 29.99,
    "stock": 100,
    "userId": "<user-id-from-previous-request>"
  }'
```

## Project Overview

### Architecture Layers

```
┌─────────────────────────────────────────┐
│           Presentation Layer            │
│  (API - Minimal APIs, Blazor Frontend)  │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│         Application Layer               │
│   (Services, DTOs, Validators)          │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│        Infrastructure Layer             │
│  (EF Core, Repositories, SQLite)        │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│            Core/Domain Layer            │
│    (Entities, Interfaces, Rules)        │
│         NO DEPENDENCIES                 │
└─────────────────────────────────────────┘
```

### Key Technologies
- **.NET 10** - Latest framework version
- **Entity Framework Core 10** - ORM with SQLite
- **Minimal APIs** - Lightweight REST endpoints
- **Blazor WebAssembly** - Modern SPA framework
- **FluentValidation** - Powerful validation
- **Swagger/OpenAPI** - API documentation

### Design Patterns Implemented
✅ **Repository Pattern** - Data access abstraction  
✅ **Unit of Work** - Transaction management  
✅ **Service Layer** - Business logic separation  
✅ **DTO Pattern** - Data transfer contracts  
✅ **Dependency Injection** - Loose coupling  
✅ **SOLID Principles** - Maintainable code  
✅ **Clean Architecture** - Layer separation

## Common Commands

### Database
```bash
# Create new migration
dotnet ef migrations add YourMigrationName \
  --project src/Infrastructure \
  --startup-project src/API

# Apply migrations
dotnet ef database update \
  --project src/Infrastructure \
  --startup-project src/API

# Remove last migration
dotnet ef migrations remove \
  --project src/Infrastructure \
  --startup-project src/API
```

### Development
```bash
# Watch mode (auto-reload on changes)
dotnet watch run --project src/API

# Run with specific environment
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/API

# Clean build
dotnet clean && dotnet build
```

### Testing
```bash
# Run tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## Project Structure

```
scalable-project-seed/
├── src/
│   ├── Core/                    # Domain entities & interfaces
│   │   ├── Entities/            # User, Product, BaseEntity
│   │   ├── Interfaces/          # IRepository, IUnitOfWork
│   │   └── Exceptions/          # Domain exceptions
│   │
│   ├── Application/             # Business logic
│   │   ├── DTOs/                # Request/Response models
│   │   ├── Services/            # UserService, ProductService
│   │   ├── Validators/          # FluentValidation rules
│   │   └── Interfaces/          # IUserService, IProductService
│   │
│   ├── Infrastructure/          # Data access
│   │   ├── Data/
│   │   │   ├── Configurations/  # EF Core configs
│   │   │   ├── Repositories/    # Repository implementations
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── UnitOfWork.cs
│   │   └── Migrations/          # EF Core migrations
│   │
│   ├── API/                     # REST API
│   │   ├── Endpoints/           # Minimal API endpoints
│   │   ├── Middleware/          # Exception handling
│   │   └── Program.cs           # Startup
│   │
│   └── Web/                     # Blazor Frontend
│       ├── Pages/               # Users.razor, Products.razor
│       ├── Services/            # HTTP clients
│       └── Models/              # Frontend DTOs
│
├── tests/                       # Unit & integration tests
├── .editorconfig               # Code style rules
├── .gitignore                  # Git ignore patterns
├── Directory.Build.props       # Shared project properties
├── README.md                   # Full documentation
└── QUICKSTART.md               # This file
```

## Next Steps

1. **Explore the API**: Open `https://localhost:7001/swagger`
2. **Explore the Frontend**: Navigate to `http://localhost:5000`
3. **Read the full README**: See `README.md` for detailed guides
4. **Add your features**: Follow patterns in existing code
5. **Customize**: Update namespaces, add authentication, etc.

## Need Help?

- **API not starting?** Check if port 7001 is available
- **Database errors?** Delete `src/API/app.db` and restart
- **Frontend not connecting?** Verify `ApiBaseUrl` in `src/Web/wwwroot/appsettings.json`
- **Build errors?** Run `dotnet clean && dotnet restore && dotnet build`

## Key Features Checklist

✅ Clean Architecture with layer separation  
✅ SOLID principles implementation  
✅ Repository & Unit of Work patterns  
✅ Dependency Injection throughout  
✅ FluentValidation for input validation  
✅ Global exception handling  
✅ Soft delete support  
✅ Swagger/OpenAPI documentation  
✅ Entity Framework Core with SQLite  
✅ Minimal APIs (.NET 10)  
✅ Blazor WebAssembly frontend  
✅ CORS configured  
✅ Async/await best practices  
✅ Comprehensive error handling  
✅ Scalable folder structure  

---

**You're ready to build! 🚀**
