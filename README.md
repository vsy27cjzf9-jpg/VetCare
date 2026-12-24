# VetCare — Veterinary Clinic Management System

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge)

## Project Overview

VetCare is a veterinary clinic management web application
developed using C#, ASP.NET Core MVC, and Object-Oriented
Programming (OOP).

The application is designed to centralize veterinary clinic
operations, including animal records, pet owners,
veterinarians, and medical consultations.

This academic project demonstrates the practical application
of object-oriented programming, relational databases,
and modern web development architecture.

## Main Features

- Pet owner management
- Animal record management
- Veterinarian management
- Veterinary consultation management
- Consultation status tracking
- Automatic animal age calculation
- Data validation
- Relational database management

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Business logic |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | Object-relational mapping |
| SQL Server LocalDB | Database management |
| Razor | Dynamic web pages |
| Bootstrap 5 | User interface |
| HTML & CSS | Frontend development |
| VS Code | Development environment |
| Git & GitHub | Version control |

## Object-Oriented Programming

VetCare applies fundamental OOP concepts:

- **Encapsulation:** Managing and protecting object data.
- **Inheritance:** Shared properties through the Personne class.
- **Abstraction:** Representing common characteristics
  using an abstract base class.
- **Association:** Relationships between domain entities.
- **Enumeration:** Managing consultation statuses.

### Main Domain Classes

| Class | Responsibility |
|---|---|
| Personne | Abstract base class |
| Proprietaire | Represents a pet owner |
| Veterinaire | Represents a veterinarian |
| Animal | Represents an animal patient |
| Consultation | Represents a veterinary consultation |
| StatutConsultation | Defines consultation statuses |

### Consultation Statuses

- Planifiee — Scheduled
- Terminee — Completed
- Annulee — Cancelled

## Application Architecture

VetCare follows the Model-View-Controller (MVC) pattern.

```mermaid
flowchart TD
    A[User] --> B[Views]
    B --> C[Controllers]
    C --> D[Models]
    C --> E[Entity Framework Core]
    E --> F[(SQL Server Database)]
```

- **Models:** Domain entities and data validation.
- **Views:** User interface and data presentation.
- **Controllers:** Request handling and application logic.
- **Data:** Database context and persistence.

## Project Structure

```text
VetCareApp/
├── Controllers/
├── Data/
├── Models/
├── Views/
├── Properties/
├── wwwroot/
├── Program.cs
├── VetCareApp.csproj
└── README.md
```

## Database

The application uses Entity Framework Core with the
Code First approach.

The database is designed to manage relationships between
owners, animals, veterinarians, and consultations.

Database features include:

- Primary and foreign keys
- Referential integrity
- Unique constraints
- Data validation
- Sample data initialization
- Entity relationships

## Getting Started

### Prerequisites

- Compatible .NET SDK
- SQL Server LocalDB
- Entity Framework Core CLI
- Git
- Visual Studio Code (optional)

### Installation

Clone the repository:

```bash
git clone https://github.com/vsy27cjzf9-jpg/VetCare.git
```

Navigate to the project directory:

```bash
cd VetCare
```

Restore dependencies:

```bash
dotnet restore
```

Configure the database connection string for your local
environment.

If Entity Framework migrations are available, run:

```bash
dotnet ef database update
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Open the localhost URL displayed in the terminal.

## Learning Objectives

- Apply object-oriented programming in C#.
- Understand the MVC architectural pattern.
- Develop a database-driven web application.
- Implement relational database relationships.
- Use Entity Framework Core for data persistence.
- Practice software development and version control.

## Future Improvements

- Secure authentication and authorization
- Role-based access control
- Appointment scheduling calendar
- Medical history management
- Prescription management
- Billing and payment management
- Administrative dashboard
- Automated notifications
- Audit logging
- Advanced security mechanisms

## Author

**Hiba Sabri**

Third-Year IT Engineering Student

Interests: Software Engineering, Cybersecurity,
Web Development and Information Systems.

GitHub: [vsy27cjzf9-jpg](https://github.com/vsy27cjzf9-jpg)

## Project Status

Academic software engineering project.

Developed for educational purposes and practical
experience in C# and Object-Oriented Programming.

---

**VetCare — Connecting technology with veterinary care.**