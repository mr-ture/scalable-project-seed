# Infrastructure Layer

## 🌟 What is this?
The **Infrastructure Layer** is responsible for communicating with the outside world, specifically the **Database**. It implements the interfaces defined in the Core layer.

Think of this as the "Plumber" or "Electrician". It connects the beautiful concepts in Core to the messy reality of databases and file systems.

## 🔗 Dependencies
- Depends on: **Core**, **Application**
- Uses: **Entity Framework Core** (EF Core) to talk to the database.

## 📂 What's inside?

### 1. Data (`/Data`)
- **ApplicationDbContext**: The bridge between our code and the database. It represents the database session.
- **UnitOfWork**: Manages transactions (saving multiple things at once).

### 2. Repositories (`/Data/Repositories`)
These classes implement the interfaces from Core. They contain the actual SQL logic (written in LINQ).
- **Repository<T>**: Generic code for Add, Get, Delete.
- **UserRepository**: Specific code for Users (e.g., `GetByEmail`).

### 3. Configurations (`/Data/Configurations`)
This is where we tell EF Core how to build the database tables.
- **UserConfiguration**: "The User name cannot be null", "Email must be unique".

### 4. Migrations (`/Migrations`)
Auto-generated files that keep track of database changes over time.

## 👶 For Junior Developers
If you need to change how data is saved or query the database:
1. If adding a new table: Add a `DbSet` to `ApplicationDbContext`.
2. If adding a specific query (like "Find users over age 18"): Add the method to the Repository.
3. Always run `dotnet ef migrations add ...` after changing Entities.
