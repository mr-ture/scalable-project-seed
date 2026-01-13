# Core Layer (Domain)

## 🌟 What is this?
The **Core Layer** is the heart of our application. It represents the "Domain" - the real-world concepts and rules that our software is built around.

Think of this as the dictionary of our project. It defines *what* things are, but not *how* they are stored or displayed.

## 🚫 Rules
- **Zero Dependencies**: This project does not depend on any other project. It doesn't know about databases, APIs, or the web.
- **Pure C#**: It mostly contains plain C# classes and interfaces.

## 📂 What's inside?

### 1. Entities (`/Entities`)
These are the main objects in our system.
- **User**: Represents a person using the system.
- **Product**: Represents an item being sold.
- **BaseEntity**: A parent class that gives every entity an `Id`, `CreatedAt`, and `UpdatedAt` date automatically.

### 2. Interfaces (`/Interfaces`)
These are "contracts" or "promises". They describe what *can* be done, but not *how*.
- **IRepository<T>**: Promises that we can Save, Delete, and Get data.
- **IUnitOfWork**: Promises that we can save multiple changes at once (transaction).
- **IUserService**: Promises that we can handle user logic.

### 3. Exceptions (`/Exceptions`)
Custom error types for our business rules.
- **DomainException**: A general error in our business logic.
- **NotFoundException**: Thrown when we can't find something (like a User with a wrong ID).

## 👶 For Junior Developers
If you are adding a new "thing" to the system (like an `Order` or `Comment`), you start here!
1. Create the class in `Entities`.
2. Create the repository interface in `Interfaces`.
