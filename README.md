# Library Management System

A full-stack library administration web application built with **ASP.NET Core MVC** and **Entity Framework Core**. It digitizes core library operations by managing books, magazines, newspapers, members, librarians, categories, and borrow/return transactions through a secure and user-friendly administrative dashboard.

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 10)
- **Programming Language:** C#
- **ORM:** Entity Framework Core (Code-First Migrations)
- **Database:** Microsoft SQL Server Express (`SQLEXPRESS`)
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap 5
- **Icons:** Bootstrap Icons
- **Authentication:** Session-based Authentication
- **External API:** Open Library Covers API (Book Cover Thumbnails)
- **IDE:** Visual Studio Code with C# Dev Kit
- **Version Control:** Git & GitHub

## Features / Modules

The application provides complete **Create, Read, Update, and Delete (CRUD)** functionality across all major modules.

| Module | Description |
|--------|-------------|
| **Dashboard** | Displays live statistics of catalog items, members, and recent borrow/return activity |
| **Books** | Manage books with dynamic cover thumbnails fetched using ISBN from the Open Library Covers API |
| **Magazines** | Manage magazine records including publisher, ISSN, publication date, and availability |
| **Newspapers** | Manage newspaper records with publication details and availability |
| **Members** | Manage library member information |
| **Librarians** | Manage librarian records |
| **Categories** | Organize catalog items into categories |
| **Transactions** | Borrow and return workflow with automatic synchronization of book availability |
| **Login / Logout** | Session-based authentication secured using a custom `[RequireLogin]` action filter |
| **About Us** | Provides an overview of the application and its modules |

## Key Highlights

- Secure administrator authentication using session management.
- Modular architecture following the ASP.NET Core MVC design pattern.
- Entity Framework Core Code-First approach for database management.
- Automatic updating of book availability during borrow and return operations.
- Dynamic book cover integration using the Open Library Covers API.
- Responsive user interface built with Bootstrap 5.
- Clean, maintainable, and scalable project structure.

## Project Flow / Architecture

```mermaid
flowchart TD
    A[User Opens Browser] --> B[Login Page]
    B -->|Valid Credentials| C[Session Created]
    B -->|Invalid Credentials| B
    C --> D[Dashboard]

    D --> E[Books Module]
    D --> F[Magazines Module]
    D --> G[Newspapers Module]
    D --> H[Members Module]
    D --> I[Librarians Module]
    D --> J[Categories Module]
    D --> K[Transactions Module]

    E -->|CRUD Operations| L[(SQL Server<br/>LibraryManagementDB)]
    F -->|CRUD Operations| L
    G -->|CRUD Operations| L
    H -->|CRUD Operations| L
    I -->|CRUD Operations| L
    J -->|CRUD Operations| L

    K -->|Borrow| M{Book Available?}
    M -->|Yes| N[Create BorrowRecord<br/>Update Availability = False]
    M -->|No| O[Display Error]
    N --> L

    K -->|Return| P[Update Return Date<br/>Update Availability = True]
    P --> L

    E -->|Fetch Cover by ISBN| Q[Open Library Covers API]

    D -->|Retrieve Statistics| L
```

The diagram above illustrates the application's workflow. After successful authentication, administrators access the Dashboard, which provides navigation to all functional modules. Each module performs CRUD operations on the SQL Server database, while the Transactions module manages the borrowing and returning process by automatically updating book availability. The Books module also integrates with the Open Library Covers API to retrieve book cover images dynamically using ISBN numbers.

## Project Structure

```text
LibraryManagement/
├── Controllers/          # MVC controllers for each module
├── Models/               # Entity Framework Core entity classes
├── ViewModels/           # View-specific models
├── Views/                # Razor Views organized by controller
├── Filters/              # Custom action filters (RequireLogin)
├── wwwroot/              # Static assets (CSS, JS, Images)
├── Migrations/           # Entity Framework Core migration history
└── LibraryContext.cs     # Entity Framework Core DbContext
```

## Database

The application uses **Microsoft SQL Server Express** as its backend database, with **Entity Framework Core Code-First Migrations** managing schema creation and updates. The database is designed to efficiently store library resources, administrator credentials, member information, and borrowing records while maintaining relationships between entities.

The primary database tables include:

- `Books` – Stores book details, ISBN, and availability status.
- `Magazines` – Stores magazine information including ISSN and publication details.
- `Newspapers` – Maintains newspaper records.
- `Students` (Members) – Stores member information used during borrowing transactions.
- `Librarians` – Maintains librarian records.
- `Categories` – Organizes library resources into categories.
- `BorrowRecords` – Tracks book borrow and return transactions.
- `LoginUsers` – Stores administrator login credentials for authentication.

## Setup Instructions

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server Express (`SQLEXPRESS`)
- Visual Studio Code with C# Dev Kit (or Visual Studio)

### Installation

1. Clone the repository

```bash
git clone <your-repository-url>
cd LibraryManagement
```

2. Restore project dependencies

```bash
dotnet restore
```

3. Build the project

```bash
dotnet build
```

4. Configure the database connection

Update the connection string in **appsettings.json**:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

5. Apply Entity Framework Core migrations

```bash
dotnet ef database update
```

6. Run the application

```bash
dotnet run
```

7. Open the URL displayed in the terminal (for example, `http://localhost:5227`) and log in using an administrator account.

## Additional Notes

- The application uses **session-based authentication** with a custom **`RequireLogin`** action filter to secure protected routes.
- Book cover images are retrieved dynamically from the **Open Library Covers API** using ISBN numbers.
- The project follows the **ASP.NET Core MVC** architectural pattern, promoting modularity, maintainability, and separation of concerns.
- Entity Framework Core simplifies database management through the Code-First approach and migration support.

## Future Enhancements

- Role-based authentication and authorization.
- Barcode and QR code integration.
- Email notifications for overdue books.
- Online book reservation system.
- Fine calculation and payment management.
- Advanced search and filtering.
- Report generation in PDF and Excel formats.
- Cloud deployment using Microsoft Azure or AWS.

## Author

Developed by **Meshwa Verma** as a full-stack web application project using **ASP.NET Core MVC** and **Entity Framework Core**. This project demonstrates the practical implementation of modern web development, database management, authentication, and software engineering principles through a scalable and user-friendly Library Management System.