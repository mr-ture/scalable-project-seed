# Application Layer

## 🌟 What is this?
The **Application Layer** contains the "Business Logic". It orchestrates the flow of data and enforces rules. It sits between the outside world (API) and the inside world (Core).

Think of this as the "Manager" of the application. It takes requests, checks if they are valid, and tells the Core and Infrastructure what to do.

## 🔗 Dependencies
- Depends on: **Core**
- Does NOT depend on: **Infrastructure**, **API**, **Web**

## 📂 What's inside?

### 1. DTOs (Data Transfer Objects) (`/DTOs`)
These are simple classes used to move data around. We don't expose our internal `Entities` directly to the API; we use DTOs instead.
- **CreateUserDto**: Data needed to create a user (Name, Email, Password).
- **UserDto**: Data we send back to the client (Name, Email, but NO Password).

### 2. Services (`/Services`)
This is where the work happens.
- **UserService**: Handles logic like "Create a user", "Hash the password", "Check if email exists".
- **ProductService**: Handles logic for products.

### 3. Validators (`/Validators`)
We use a library called **FluentValidation** to check if data is correct.
- **CreateUserValidator**: Checks if the email is valid, password is strong enough, etc.

### 4. Interfaces (`/Interfaces`)
Definitions for the services implemented in this layer.

## 👶 For Junior Developers
If you need to add logic (like "Users cannot buy more than 5 products"), you do it here!
1. Create a DTO for the input data.
2. Create a Validator to check the data.
3. Write the logic in a Service.
