# API Layer (Presentation)

## 🌟 What is this?
The **API Layer** is the entry point for our backend. It receives HTTP requests (GET, POST, PUT, DELETE) from the web or mobile apps and returns JSON responses.

Think of this as the "Receptionist" or "Counter". It accepts orders (requests), passes them to the Manager (Application Layer), and gives back the result.

## 🔗 Dependencies
- Depends on: **Application**, **Infrastructure**

## 📂 What's inside?

### 1. Endpoints (`/Endpoints`)
We use **Minimal APIs** (a modern .NET feature) instead of old-school Controllers.
- **UserEndpoints**: Defines routes like `GET /api/users` or `POST /api/users`.
- **ProductEndpoints**: Defines routes for products.

### 2. Middleware (`/Middleware`)
Code that runs before or after every request.
- **ExceptionHandlingMiddleware**: Catches crashes and errors, turning them into nice JSON error messages instead of breaking the server.

### 3. Program.cs
The startup file. This is where we:
- Configure Dependency Injection (DI).
- Connect to the Database.
- Set up Swagger (documentation).
- Start the app.

## 👶 For Junior Developers
If you want to expose a new feature to the world:
1. Create a new Endpoint class (or add to an existing one).
2. Map the URL (e.g., `app.MapGet("/api/my-feature")`).
3. Call the Service from the Application layer.
4. Return `Results.Ok()` or `Results.BadRequest()`.
