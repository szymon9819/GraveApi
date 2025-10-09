# GraveApi

**GraveApi** is a backend API built with **.NET**, designed to manage data and services for a cemetery-related domain.
It follows principles of **Vertical Slice Architecture**, where each feature encapsulates its own logic (commands, queries, and models) inside a single project.
This approach improves modularity and maintainability without enforcing the full multi-project structure of Clean Architecture.

---

## Table of Contents

- [Features](#features)
- [Architecture & Technologies](#architecture--technologies)
- [Makefile Commands](#makefile-commands)
- [Git Hooks](#git-hooks)
- [Getting Started](#getting-started)
- [Usage / Endpoints](#usage--endpoints)
- [Testing](#testing)
- [Configuration](#configuration)
- [Contributing](#contributing)
- [License](#license)

---

## Features

- RESTful API endpoints following the **REPR pattern** (Request–Entity–Process–Response)
- **Vertical Slice Architecture** for feature-based modularity
- **Role-based authorization** and **JWT authentication**
- **Dependency Injection** for all services
- **xUnit** integration tests
- Code formatting and build verification automated via **Makefile**
- **Azure Key Vault** integration for secure secrets management
- **Git pre-push hooks** to verify build, formatting, and tests before code is pushed

---

## Architecture & Technologies

| Layer / Component | Technology / Framework    |
|-------------------|---------------------------|
| API / Backend | ASP.NET Core 9            |
| Authentication | JWT (JSON Web Token)      |
| Authorization | Role-based access control |
| ORM / Data Access | Entity Framework Core     |
| Testing | xUnit                     |
| Code Formatting | dotnet-format             |
| Build & Automation | Makefile                  |
| Secrets Management | Azure Key Vault           |
| Version Control | Git (with pre-push hooks) |
| CI/CD Ready | GitHub Actions            |

### Design & Principles

The project uses a **feature-based (vertical slice)** structure where each slice contains its own commands, queries, handlers, and models.
While inspired by **Clean Architecture**, it does **not** enforce separate Domain, Application, and Infrastructure projects.
Instead, it emphasizes:

- **SOLID** principles
- **Encapsulation** of business logic per feature
- **Dependency Injection (DI)** for modularity
- **Constructor property promotion** for cleaner dependency initialization
- **Readonly** fields wherever possible
- Consistent controller design using the **REPR pattern**

---

## Makefile Commands

The `Makefile` automates key development tasks:

| Command | Description |
|----------|-------------|
| `make restore` | Restores NuGet packages and dotnet tools |
| `make build` | Builds the solution with warnings treated as errors |
| `make format-check` | Verifies code formatting using `dotnet-format` |
| `make format-fix` | Automatically fixes code formatting |
| `make verify` | Runs restore, build, and format-check |
| `make run-tests` | Executes all tests in test environment |

---

## Git Hooks

A **pre-push Git hook** is included to ensure code quality before commits reach the remote repository.
It automatically runs:

- `dotnet build` to verify compilation,
- `dotnet format --verify` to ensure consistent code style, and
- `dotnet test` to confirm that all tests pass.

This helps maintain repository integrity and prevents broken builds from being pushed.

---

## Getting Started

### Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/)
- [Make](https://www.gnu.org/software/make/)

### Installation

```bash
git clone https://github.com/szymon9819/GraveApi.git
cd GraveApi
```

### Build & Verify

```bash
make verify
```

To automatically fix formatting:

```bash
make format-fix
```

---

## Usage / Endpoints

All endpoints follow the **REPR** structure:
- **Request** — validated DTO input
- **Entity** — business logic and domain processing
- **Process** — service or handler layer
- **Response** — unified, typed output models

---

## Testing

Run all tests:

```bash
make run-tests
```

or directly:

```bash
ASPNETCORE_ENVIRONMENT=Test dotnet test --no-build --verbosity normal
```

Tests use **xUnit**, and cover integration scenarios —
or, as we like to say, *at least for the parts we actually test* 😄

---

## Configuration

Environment variables or `appsettings.json` keys:

| Key | Description |
|-----|-------------|
| `ConnectionStrings:Default` | Database connection string |
| `Jwt:Issuer` / `Jwt:Key` | JWT authentication configuration |
| `Jwt:Audience` | Expected token audience |
| `Azure:KeyVault:VaultUri` | Azure Key Vault instance URI |
| `Logging:Level` | Logging verbosity level |

Sensitive data such as connection strings, JWT secrets, and API keys are securely stored and managed using **Azure Key Vault**.
The application retrieves secrets at runtime, ensuring no sensitive values are exposed in source code or configuration files.

---

## Contributing

1. Fork the repository
2. Create a new branch (`feature/your-feature-name`)
3. Commit your changes with meaningful messages
4. Push to your fork and open a Pull Request

Follow SOLID principles, write tests for all new functionality — well, *at least for the parts we actually test* — and ensure `make run-tests` passes before submitting.

---

## License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

## Contact

**Author:** [szymon9819](https://github.com/szymon9819)
**Repository:** [GraveApi](https://github.com/szymon9819/GraveApi)
