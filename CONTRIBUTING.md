# Contributing Guide

Thank you for considering contributing to the Scalable Project Seed! This guide will help you understand the project structure and development workflow.

## 📋 Table of Contents
- [Code of Conduct](#code-of-conduct)
- [Getting Started](#getting-started)
- [Development Workflow](#development-workflow)
- [Architecture Guidelines](#architecture-guidelines)
- [Coding Standards](#coding-standards)
- [Testing Guidelines](#testing-guidelines)
- [Pull Request Process](#pull-request-process)

## 🤝 Code of Conduct

- Be respectful and inclusive
- Focus on constructive feedback
- Welcome newcomers
- Follow professional communication standards

## 🚀 Getting Started

### 1. Fork and Clone
```bash
# Fork the repository on GitHub
git clone https://github.com/YOUR_USERNAME/scalable-project-seed.git
cd scalable-project-seed
```

### 2. Set Up Development Environment
```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test
```

### 3. Create a Branch
```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/your-bug-fix
```

## 🔄 Development Workflow

### Branch Naming Convention
- `feature/feature-name` - New features
- `fix/bug-description` - Bug fixes
- `docs/update-description` - Documentation updates
- `refactor/what-changed` - Code refactoring
- `test/test-description` - Adding tests

### Commit Messages
Follow the conventional commits format:

```
type(scope): subject

body (optional)

footer (optional)
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting, etc.)
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

**Examples:**
```bash
git commit -m "feat(api): add user authentication endpoint"
git commit -m "fix(validation): correct email validation regex"
git commit -m "docs(readme): update installation instructions"
```

## 🏗️ Architecture Guidelines

### Clean Architecture Layers

#### 1. Core Layer (Domain)
**Location**: `src/Core/`

- Contains domain entities, interfaces, and exceptions
- **NO dependencies** on other layers or external libraries
- Pure business logic only

**Rules:**
- ✅ Domain entities inherit from `BaseEntity`
- ✅ Keep entities focused and cohesive
- ✅ Use value objects for complex types
- ✅ Define repository interfaces here
- ❌ NO references to Infrastructure or Application
- ❌ NO database or framework-specific code

**Example:**
```csharp
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    
    // Business logic methods
    public bool IsInStock() => Stock > 0;
}
```

#### 2. Application Layer
**Location**: `src/Application/`

- Business logic orchestration
- DTOs for data transfer
- Service interfaces and implementations
- FluentValidation validators

**Rules:**
- ✅ Depends on Core layer only
- ✅ Define service interfaces
- ✅ Use DTOs for all external communication
- ✅ Implement validators for all input DTOs
- ✅ Return `Result<T>` wrapper for service responses
- ❌ NO direct database access
- ❌ NO HTTP or framework-specific code

**Example:**
```csharp
public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IValidator<CreateUserDto> _validator;
    
    public async Task<Result<UserDto>> CreateUserAsync(CreateUserDto dto)
    {
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return Result<UserDto>.Failure(validation.Errors);
            
        // Business logic here...
    }
}
```

#### 3. Infrastructure Layer
**Location**: `src/Infrastructure/`

- EF Core DbContext and configurations
- Repository implementations
- External service integrations

**Rules:**
- ✅ Depends on Application and Core layers
- ✅ Implement repository interfaces from Core
- ✅ Use EF Core fluent API for entity configuration
- ✅ Keep configurations separate (one file per entity)
- ❌ NO business logic here
- ❌ Don't expose EF Core types to upper layers

**Example:**
```csharp
public class UserRepository : Repository<User>, IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}
```

#### 4. API Layer (Presentation)
**Location**: `src/API/`

- Minimal API endpoints
- Middleware
- Startup configuration

**Rules:**
- ✅ Use Minimal APIs for endpoints
- ✅ Group related endpoints in static classes
- ✅ Handle HTTP concerns only (routing, status codes)
- ✅ Delegate to services for business logic
- ❌ NO business logic in endpoints
- ❌ NO direct repository access

**Example:**
```csharp
public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");
        
        group.MapGet("/", GetAllUsers);
        group.MapPost("/", CreateUser);
        
        return app;
    }
    
    private static async Task<IResult> GetAllUsers(IUserService service)
    {
        var result = await service.GetAllUsersAsync();
        return result.IsSuccess ? Results.Ok(result.Data) : Results.BadRequest();
    }
}
```

## 💻 Coding Standards

### General Principles

1. **SOLID Principles**
   - Single Responsibility: One class, one purpose
   - Open/Closed: Open for extension, closed for modification
   - Liskov Substitution: Subtypes must be substitutable
   - Interface Segregation: Many specific interfaces over one general
   - Dependency Inversion: Depend on abstractions

2. **DRY (Don't Repeat Yourself)**
   - Extract common code into base classes or helpers
   - Use generic patterns where appropriate
   - Create reusable services and utilities

3. **YAGNI (You Aren't Gonna Need It)**
   - Don't add functionality until it's needed
   - Keep it simple and focused

### C# Style Guidelines

```csharp
// ✅ Good: Descriptive names, clear intent
public async Task<Result<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken)
{
    var validationResult = await _validator.ValidateAsync(dto, cancellationToken);
    if (!validationResult.IsValid)
    {
        return Result<UserDto>.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
    }
    
    // Business logic...
}

// ❌ Bad: Abbreviated names, unclear intent
public async Task<Result<UserDto>> Create(CreateUserDto d)
{
    var vr = await _v.ValidateAsync(d);
    if (!vr.IsValid) return Result<UserDto>.Failure(vr.Errors.Select(e => e.ErrorMessage).ToList());
    // ...
}
```

### Code Style Rules

- Use **PascalCase** for classes, methods, properties
- Use **camelCase** for local variables, parameters
- Prefix interfaces with **I** (e.g., `IUserService`)
- Use **async/await** for all I/O operations
- Always use **explicit types** for declarations (no `var` abuse)
- Add **XML documentation** for public APIs
- Keep methods **small** (max 20-30 lines)
- One class per file
- Follow the `.editorconfig` settings

### Naming Conventions

```csharp
// Interfaces
public interface IUserService { }

// Classes
public class UserService : IUserService { }

// Methods - verb-based, descriptive
public async Task<User> GetUserByIdAsync(Guid id) { }
public async Task<bool> DeleteUserAsync(Guid id) { }

// Properties
public string FirstName { get; set; }
public DateTime CreatedAt { get; set; }

// Private fields - underscore prefix
private readonly IUserRepository _userRepository;
private readonly IValidator<CreateUserDto> _validator;

// Constants - PascalCase
public const int MaximumUsersPerPage = 50;

// Local variables
var user = await _repository.GetByIdAsync(id);
var isValid = await ValidateUserAsync(user);
```

## 🧪 Testing Guidelines

### Test Structure
```
tests/
├── Unit/
│   ├── Core.Tests/
│   ├── Application.Tests/
│   └── Infrastructure.Tests/
└── Integration/
    └── API.Tests/
```

### Unit Test Example
```csharp
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<IValidator<CreateUserDto>> _mockValidator;
    private readonly UserService _sut; // System Under Test
    
    public UserServiceTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockValidator = new Mock<IValidator<CreateUserDto>>();
        _sut = new UserService(_mockRepository.Object, _mockValidator.Object);
    }
    
    [Fact]
    public async Task CreateUserAsync_WithValidDto_ReturnsSuccess()
    {
        // Arrange
        var dto = new CreateUserDto { /* ... */ };
        _mockValidator.Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(new ValidationResult());
        
        // Act
        var result = await _sut.CreateUserAsync(dto);
        
        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
    }
}
```

### Testing Best Practices
- Follow **AAA pattern** (Arrange, Act, Assert)
- One assertion per test (when possible)
- Use **descriptive test names** (Method_Scenario_ExpectedResult)
- Mock external dependencies
- Test edge cases and error conditions
- Aim for **>80% code coverage** for critical paths

## 📝 Documentation

### XML Documentation
Add XML comments for all public APIs:

```csharp
/// <summary>
/// Creates a new user in the system.
/// </summary>
/// <param name="dto">The user creation data.</param>
/// <param name="cancellationToken">Cancellation token.</param>
/// <returns>A result containing the created user or error messages.</returns>
public async Task<Result<UserDto>> CreateUserAsync(
    CreateUserDto dto, 
    CancellationToken cancellationToken = default)
{
    // Implementation...
}
```

### Code Comments
- Use comments to explain **WHY**, not **WHAT**
- Self-documenting code is preferred
- Complex algorithms should have explanatory comments

```csharp
// ✅ Good: Explains reasoning
// Hash password with BCrypt for security compliance
var passwordHash = BCrypt.HashPassword(password, workFactor: 12);

// ❌ Bad: States the obvious
// Set the password hash
var passwordHash = BCrypt.HashPassword(password);
```

## 🔍 Pull Request Process

### Before Submitting

1. **Ensure all tests pass**
   ```bash
   dotnet test
   ```

2. **Run the build**
   ```bash
   dotnet build
   ```

3. **Update documentation** if needed

4. **Follow the code style** (check `.editorconfig`)

### PR Template

When creating a pull request, include:

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
Describe how you tested your changes

## Checklist
- [ ] Code follows style guidelines
- [ ] Self-review completed
- [ ] Comments added for complex code
- [ ] Documentation updated
- [ ] Tests added/updated
- [ ] All tests pass
- [ ] No new warnings
```

### Review Process

1. **Automated checks** must pass
2. **At least one approval** required
3. **Address feedback** from reviewers
4. **Squash commits** before merging (if needed)

## 🐛 Reporting Bugs

### Bug Report Template

```markdown
**Describe the bug**
Clear description of what the bug is

**To Reproduce**
Steps to reproduce:
1. Go to '...'
2. Click on '...'
3. See error

**Expected behavior**
What you expected to happen

**Screenshots**
If applicable

**Environment:**
- OS: [e.g., Windows 11]
- .NET Version: [e.g., 10.0.100]
- Browser: [if applicable]
```

## 💡 Feature Requests

### Feature Request Template

```markdown
**Is your feature request related to a problem?**
Clear description of the problem

**Describe the solution**
What you want to happen

**Describe alternatives**
Alternative solutions considered

**Additional context**
Any other context or screenshots
```

## 🎯 Areas to Contribute

### Good First Issues
- Documentation improvements
- Adding tests
- Code comments
- Bug fixes
- Simple feature additions

### Advanced Contributions
- New architectural patterns
- Performance optimizations
- Security enhancements
- CI/CD improvements
- Complex features

## 📚 Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)
- [.NET Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Minimal APIs in .NET](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)

## 🙏 Thank You!

Your contributions make this project better for everyone. We appreciate your time and effort!

---

**Questions?** Open an issue or start a discussion!
