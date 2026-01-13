# Scalable Project Seed

A **production-ready**, **scalable**, and **modular** full-stack C# application template built with .NET 10, Entity Framework Core, SQLite, Minimal APIs, and Blazor WebAssembly.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
scalable-project-seed/
├── src/
│   ├── Core/                          # Domain layer (no dependencies)
│   │   ├── Entities/                  # Domain entities
│   │   ├── Interfaces/                # Repository & service interfaces
│   │   └── Exceptions/                # Custom domain exceptions
│   │
│   ├── Application/                   # Application layer (business logic)
│   │   ├── DTOs/                      # Data Transfer Objects
│   │   ├── Services/                  # Business logic services
│   │   ├── Validators/                # FluentValidation validators
│   │   └── Interfaces/                # Service interfaces
│   │
│   ├── Infrastructure/                # Infrastructure layer (data access)
│   │   ├── Data/                      # EF Core DbContext, migrations
│   │   │   ├── Configurations/        # Entity configurations
│   │   │   └── Repositories/          # Repository implementations
│   │   └── DependencyInjection.cs     # Infrastructure DI setup
│   │
│   ├── API/                           # Presentation layer (Minimal APIs)
│   │   ├── Endpoints/                 # API endpoint definitions
│   │   ├── Middleware/                # Custom middleware
│   │   └── Program.cs                 # API startup configuration
│   │
│   └── Web/                           # Blazor WebAssembly frontend
│       ├── Pages/                     # Blazor pages/components
│       ├── Services/                  # HTTP services for API calls
│       ├── Models/                    # Frontend DTOs
│       └── wwwroot/                   # Static assets
│
└── tests/                             # Unit and integration tests
```

## ✨ Features

### 🎯 Best Practices
- ✅ **SOLID Principles** - Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- ✅ **DRY (Don't Repeat Yourself)** - Reusable base classes, services, and utilities
- ✅ **Clean Architecture** - Clear separation between domain, application, infrastructure, and presentation layers
- ✅ **Repository Pattern** - Abstraction over data access
- ✅ **Unit of Work Pattern** - Transaction management
- ✅ **Dependency Injection** - Loose coupling and testability
- ✅ **Validation** - FluentValidation for robust input validation
- ✅ **Exception Handling** - Global middleware for consistent error responses
- ✅ **Soft Delete** - Non-destructive data management

### 🛠️ Technology Stack
- **Backend**: .NET 10, C# 13, Minimal APIs
- **Database**: SQLite with Entity Framework Core 10
- **Frontend**: Blazor WebAssembly
- **Validation**: FluentValidation
- **API Documentation**: Swagger/OpenAPI
- **Logging**: Built-in .NET logging with console output

### 🔧 Key Patterns
1. **Clean Architecture**: Domain → Application → Infrastructure → Presentation
2. **CQRS-Ready**: Separation of commands and queries
3. **Repository Pattern**: Generic and specific repositories
4. **Service Layer**: Business logic orchestration
5. **DTO Pattern**: Data transfer and API contracts
6. **Middleware Pipeline**: Global exception handling, CORS, etc.

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- A code editor (VS Code, Visual Studio, Rider)
- Optional: [Entity Framework Core Tools](https://docs.microsoft.com/en-us/ef/core/cli/dotnet)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd scalable-project-seed
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Apply database migrations** (automatic on API startup in development)
   ```bash
   # Or manually:
   dotnet ef database update --project src/Infrastructure --startup-project src/API
   ```

5. **Run the API**
   ```bash
   cd src/API
   dotnet run
   ```
   API will be available at: `https://localhost:7001` (or check console output)

6. **Run the Blazor frontend** (in a new terminal)
   ```bash
   cd src/Web
   dotnet run
   ```
   Web app will be available at: `http://localhost:5000` (or check console output)

7. **Access Swagger UI**
   Navigate to: `https://localhost:7001/swagger`

## 📚 Project Structure Details

### Core Layer (Domain)
**Purpose**: Contains the business domain logic with **zero dependencies** on other layers.

- `Entities/`: Domain entities (User, Product, BaseEntity)
- `Interfaces/`: Contracts for repositories and services
- `Exceptions/`: Custom domain exceptions

**Key Principles**:
- No dependencies on external libraries
- Pure business logic
- Self-contained validation rules

### Application Layer
**Purpose**: Orchestrates business logic and coordinates between presentation and infrastructure.

- `DTOs/`: Data Transfer Objects for API communication
- `Services/`: Business logic implementation
- `Validators/`: FluentValidation validators for request validation
- `Interfaces/`: Service contracts

**Dependencies**: Core layer only

### Infrastructure Layer
**Purpose**: Implements data access and external service integration.

- `Data/`: EF Core DbContext, migrations
- `Configurations/`: Fluent API entity configurations
- `Repositories/`: Repository pattern implementations

**Dependencies**: Core, Application layers

### API Layer (Presentation)
**Purpose**: Exposes HTTP endpoints using Minimal APIs.

- `Endpoints/`: Minimal API endpoint definitions
- `Middleware/`: Global exception handling
- `Program.cs`: Application startup and DI configuration

**Key Features**:
- RESTful API design
- Swagger/OpenAPI documentation
- CORS configuration
- Global exception handling

### Web Layer (Frontend)
**Purpose**: Blazor WebAssembly SPA for user interface.

- `Pages/`: Blazor components/pages
- `Services/`: HTTP client services for API communication
- `Models/`: Frontend DTOs

## 🔌 API Endpoints

### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `GET /api/users/email/{email}` - Get user by email
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user (soft delete)

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/user/{userId}` - Get products by user
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product (soft delete)

### Health
- `GET /api/health` - Health check endpoint

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

## 📖 Development Guidelines

### Adding a New Entity

1. **Create entity in Core layer**
   ```csharp
   // src/Core/Entities/YourEntity.cs
   public class YourEntity : BaseEntity
   {
       public string Name { get; set; } = string.Empty;
       // Add properties...
   }
   ```

2. **Create repository interface in Core**
   ```csharp
   // src/Core/Interfaces/IYourEntityRepository.cs
   public interface IYourEntityRepository : IRepository<YourEntity>
   {
       // Add custom methods...
   }
   ```

3. **Create EF Core configuration in Infrastructure**
   ```csharp
   // src/Infrastructure/Data/Configurations/YourEntityConfiguration.cs
   public class YourEntityConfiguration : IEntityTypeConfiguration<YourEntity>
   {
       public void Configure(EntityTypeBuilder<YourEntity> builder)
       {
           // Configure entity...
       }
   }
   ```

4. **Implement repository in Infrastructure**
   ```csharp
   // src/Infrastructure/Data/Repositories/YourEntityRepository.cs
   public class YourEntityRepository : Repository<YourEntity>, IYourEntityRepository
   {
       // Implement custom methods...
   }
   ```

5. **Register in DbContext**
   ```csharp
   // src/Infrastructure/Data/ApplicationDbContext.cs
   public DbSet<YourEntity> YourEntities => Set<YourEntity>();
   ```

6. **Create DTOs in Application layer**
   ```csharp
   // src/Application/DTOs/YourEntity/CreateYourEntityDto.cs
   public class CreateYourEntityDto { /* ... */ }
   ```

7. **Create validators**
   ```csharp
   // src/Application/Validators/CreateYourEntityValidator.cs
   public class CreateYourEntityValidator : AbstractValidator<CreateYourEntityDto>
   {
       // Define validation rules...
   }
   ```

8. **Create service in Application**
   ```csharp
   // src/Application/Services/YourEntityService.cs
   public class YourEntityService : IYourEntityService
   {
       // Implement business logic...
   }
   ```

9. **Create API endpoints**
   ```csharp
   // src/API/Endpoints/YourEntityEndpoints.cs
   public static class YourEntityEndpoints
   {
       public static IEndpointRouteBuilder MapYourEntityEndpoints(this IEndpointRouteBuilder app)
       {
           // Map endpoints...
       }
   }
   ```

10. **Create migration**
    ```bash
    dotnet ef migrations add AddYourEntity --project src/Infrastructure --startup-project src/API
    ```

### Code Style
- Follow the `.editorconfig` settings
- Use meaningful names (avoid abbreviations)
- Keep methods small and focused (SRP)
- Add XML documentation comments for public APIs
- Use async/await for I/O operations

### Git Workflow
1. Create a feature branch: `git checkout -b feature/your-feature`
2. Make changes and commit: `git commit -m "Add feature"`
3. Push to remote: `git push origin feature/your-feature`
4. Create a Pull Request

## 🔐 Configuration

### API Configuration (`src/API/appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:5173",
      "https://localhost:5173"
    ]
  }
}
```

### Frontend Configuration (`src/Web/wwwroot/appsettings.json`)
```json
{
  "ApiBaseUrl": "https://localhost:7001"
}
```

## 🐛 Troubleshooting

### Database Issues
```bash
# Drop database and recreate
rm src/API/app.db
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

### Port Conflicts
- Change ports in `src/API/Properties/launchSettings.json`
- Update CORS settings in `appsettings.json`
- Update API base URL in frontend configuration

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

## 📦 Deployment

### API Deployment
```bash
cd src/API
dotnet publish -c Release -o ./publish
```

### Frontend Deployment
```bash
cd src/Web
dotnet publish -c Release -o ./publish
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Follow the coding guidelines
4. Write tests for new features
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 🙏 Acknowledgments

- Built with .NET 10 and Entity Framework Core
- Inspired by Clean Architecture principles
- Follows SOLID design patterns

## 📞 Support

For issues and questions:
- Create an issue in the repository
- Check existing documentation
- Review the code examples

---

**Happy Coding! 🚀**
