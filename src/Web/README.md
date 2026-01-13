# Web Layer (Frontend)

## 🌟 What is this?
The **Web Layer** is the user interface (UI). It is built with **Blazor WebAssembly**, which allows us to write C# code that runs in the browser (instead of JavaScript!).

Think of this as the "Storefront". It's what the user actually sees and interacts with.

## 🔗 Dependencies
- No direct project dependencies. It talks to the **API** over HTTP (internet).

## 📂 What's inside?

### 1. Pages (`/Pages`)
These are the screens of our application.
- **Users.razor**: The page that lists users.
- **Products.razor**: The page that lists products.
- **Home.razor**: The landing page.

### 2. Services (`/Services`)
These are C# classes that call our API.
- **UserService**: Uses `HttpClient` to call `GET /api/users`, `POST /api/users`, etc.

### 3. Models (`/Models`)
These are the DTOs (Data Transfer Objects) for the frontend. They usually match the DTOs in the Application layer, but they are separate classes here.

### 4. Layout (`/Layout`)
Shared UI parts like the Navigation Menu (`NavMenu.razor`) and the main wrapper (`MainLayout.razor`).

## 👶 For Junior Developers
If you want to add a new screen:
1. Create a new `.razor` file in `Pages`.
2. Add the `@page "/my-url"` directive at the top.
3. Inject the Service you need (`@inject IMyService Service`).
4. Write HTML for the look and C# (`@code`) for the logic.
