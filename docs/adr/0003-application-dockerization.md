# ADR 0003: Application Dockerization

## Status

* Status: accepted

## Standardize Local Development Environment using Docker Compose

* Deciders: Development Team
* Date: 2026-08-06

Technical Story: Dockerize Frontend, Backend, and Database

## Context and Problem Statement

The FitTrack application consists of an Angular 21 frontend, a .NET 9 Web API
backend, and a SQL Server database. Previously, running the application locally
required developers to manually start the frontend via `ng serve`, start the
backend via Visual Studio or `dotnet run`, and rely on a locally installed
instance of SQL Server LocalDB. This manual setup increased onboarding time,
caused inconsistencies across different developers' machines (e.g., mismatched
Node.js versions), and led to "works on my machine" issues. We needed a
unified, reproducible, and isolated environment for running the entire stack
locally.

## Decision Drivers

* **Developer Experience**: Reduce the onboarding time and complexity for new
  developers setting up the project.
* **Consistency**: Ensure the exact same environment (OS, dependencies,
  database engine) is used across all development machines.
* **Simplicity**: Provide a single-command startup process for the entire
  application stack.
* **Parity**: Bring the local development environment closer to a potential
  production deployment architecture (containerization).

## Considered Options

* **Option 1: Status Quo (Manual Local Setup)**: Continue running `ng serve`
  for the frontend, native IIS Express / Kestrel for the backend, and LocalDB.
* **Option 2: Partial Dockerization**: Dockerize the SQL Server database and
  Backend API, but keep the Angular frontend running natively on the host
  machine for easier hot-reloading.
* **Option 3: Full Dockerization via Docker Compose**: Dockerize the Frontend
  (Node/Nginx), Backend (.NET SDK/Runtime), and Database (SQL Server 2022) and
  orchestrate them together using Docker Compose.

## Decision Outcome

Chosen option: **Option 3 (Full Dockerization via Docker Compose)**, because it
fully eliminates local dependency requirements (other than Docker itself) and
provides the ultimate single-command startup experience
(`docker-compose up --build`). It ensures the highest level of consistency and
prepares the application architecture for future cloud-native deployments.

### Positive Consequences

* **Single Command Startup**: Developers can start the DB, Backend, and
  Frontend simultaneously with one command.
* **Zero Host Dependencies**: Developers do not need to install Node.js, the
  .NET 9 SDK, or SQL Server directly on their host operating systems.
* **Centralized Configuration**: All environment variables and secrets (like JWT
  keys and Gemini API keys) are now managed cleanly through a single `.env` file
  injected via `docker-compose.yml`.
* **Database Standardization**: Moved away from Windows-only LocalDB to a
  standard `mcr.microsoft.com/mssql/server:2022-latest` Linux container,
  ensuring cross-platform compatibility.

### Negative Consequences

* **Resource Consumption**: Docker Desktop (especially on Windows) requires
  significant CPU and RAM allocation compared to running lightweight native
  processes.
* **Debugging Complexity**: Attaching a debugger to the C# backend running
  inside a Linux container is slightly more complex than the traditional native
  Visual Studio F5 experience.
* **Build Times**: Rebuilding the Docker images (especially `npm ci` for the
  frontend and `dotnet restore` for the backend) takes longer than native
  incremental builds.

## Pros and Cons of the Options

### Option 1: Status Quo (Manual Local Setup)

* Good, because it requires zero architectural changes and developers are
  already familiar with it.
* Good, because hot-reloading and debugging work flawlessly out of the box.
* Bad, because it requires installing and managing multiple SDKs (Node, .NET)
  and database engines on the host machine.
* Bad, because environment variables and secrets are scattered across
  `appsettings.json`, `.NET User Secrets`, and Angular environments.

### Option 2: Partial Dockerization

* Good, because it containerizes the most complex infrastructure (Database and
  API).
* Good, because keeping Angular native preserves lightning-fast frontend
  hot-reloading (`ng serve`).
* Bad, because developers still need to install Node.js locally.
* Bad, because it requires running two separate commands to start the
  application (one for docker-compose, one for npm).

### Option 3: Full Dockerization via Docker Compose

* Good, because it guarantees absolute consistency across all environments
  (Windows, Mac, Linux).
* Good, because it forces the application to be completely decoupled and
  configurable via standard environment variables.
* Bad, because the current implementation builds the Angular frontend into a
  static Nginx container, which means frontend changes require a full Docker
  image rebuild to be visible (hot-reloading is disabled in this mode).
