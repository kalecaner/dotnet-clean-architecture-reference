<h1 align="center">.NET Clean Architecture Reference</h1>

<p align="center">
  <b>A minimal, original reference implementation of Clean / Onion Architecture in ASP.NET Core</b><br>
  <sub>CQRS (MediatR) · FluentValidation · EF Core · xUnit</sub>
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="C#" src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white">
  <img alt="License" src="https://img.shields.io/badge/License-MIT-green">
</p>

---

## 📖 Overview
This repository is a compact, original reference for structuring an ASP.NET Core backend with **Clean (Onion) Architecture**. It demonstrates how to keep business rules independent of frameworks and infrastructure, using **CQRS** for use cases, **FluentValidation** for input rules, and **EF Core** for persistence behind an interface.

It is intentionally small — one vertical slice (`Products`) — so the structure is easy to read end to end.

> **Note:** This is an original, sanitized reference of patterns I use in enterprise projects. It contains no proprietary code or confidential data.

## 🏗️ Architecture

```mermaid
flowchart TD
    WebApi --> Application
    Infrastructure --> Application
    Application --> Domain
```

The dependency rule points inward: **Domain** has no dependencies; **Application** depends only on Domain; **Infrastructure** and **WebApi** depend on Application. The database is reached only through the `IApplicationDbContext` abstraction defined in Application.

## 🧱 Layers
| Layer | Responsibility |
|---|---|
| **Domain** | Entities and core types — no external dependencies |
| **Application** | Use cases as CQRS commands/queries (MediatR), validation, abstractions |
| **Infrastructure** | EF Core `DbContext`, persistence, dependency injection |
| **WebApi** | Controllers and the composition root |

## 🧰 Tech Stack
`.NET 8` · `ASP.NET Core` · `MediatR` · `FluentValidation` · `Entity Framework Core (InMemory)` · `xUnit`

## 🚀 Getting Started
```bash
git clone https://github.com/kalecaner/dotnet-clean-architecture-reference.git
cd dotnet-clean-architecture-reference
dotnet build
dotnet test
dotnet run --project src/WebApi
```
Then open `https://localhost:5001/swagger`.

**Endpoints**
| Method | Route | Description |
|---|---|---|
| `GET` | `/api/products` | List products |
| `POST` | `/api/products` | Create a product (validated) |

## 📁 Project Structure
```
src/
  Domain/          # entities, base types
  Application/     # CQRS handlers, validators, interfaces
  Infrastructure/  # EF Core persistence + DI
  WebApi/          # controllers + composition root
tests/
  Application.UnitTests/   # validator unit tests (xUnit)
```

## 🎯 Patterns Demonstrated
- **Clean / Onion Architecture** with an enforced inward dependency rule
- **CQRS** — commands and queries handled via MediatR
- **Dependency inversion** — persistence behind `IApplicationDbContext`
- **Validation** decoupled with FluentValidation
- **Unit testing** of business rules with xUnit

## 📝 License
MIT — see [LICENSE](LICENSE).

---
<sub>🇹🇷 ASP.NET Core'da Clean/Onion Architecture'ın küçük ve orijinal bir referans uygulaması: CQRS (MediatR), FluentValidation, EF Core ve xUnit ile. Gizli veri/kod içermez.</sub>
