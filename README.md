# FitTrack

## 📖 About

**FitTrack** is a modern fitness tracking platform designed to give users a complete toolbox for managing their health journey. From building custom weekly workout plans to logging daily calorie intake and chatting with an AI fitness assistant, FitTrack brings everything together in a clean, responsive interface.

Built during a Nagarro apprenticeship program, it follows a clean architecture approach with a .NET 9 REST API backend and an Angular 21 frontend, containerized with Docker for zero-dependency local setup.

---

## ✨ Features

- 🔐 **Authentication & Authorization** — Secure JWT-based login and registration with email confirmation and password reset
- 🏋️ **Workout Plan Management** — Create, browse, and add to favorite public workout plans
- 📊 **Calorie Tracking** — Log daily meals and track progress against a dynamically computed TDEE (Total Daily Energy Expenditure) using the Mifflin-St Jeor formula
- 🎯 **Goal Management** — Set active fitness goals (Weight Loss, Muscle Gain, etc.) and track achievement history with stats
- 🤖 **AI Fitness Assistant** — Integrated chatbot powered by Microsoft Semantic Kernel, supporting **Google Gemini** (cloud) and **Ollama** (local LLM, currently active with `llama3.1:8b`) for personalized fitness advice
- 📈 **Progress Charts** — Interactive Chart.js visualizations for calorie history and body weight trends
- 👤 **User Profile** — Manage personal data, body stats, and profile picture uploads
- 🐳 **One-Command Docker Setup** — Run the entire stack (frontend, backend, database) with a single `docker-compose up` command
- 📝 **Structured Logging** — Serilog-powered logging with compact JSON formatting
- 🛡️ **Rate Limiting** — Per-endpoint rate limit policies (e.g., `CaloriesPolicy`, `ChatPolicy`) to prevent API abuse

---

## 🏗️ Tech Stack

| Layer | Technology | Version |
|---|---|---|
| **Frontend** | Angular | 21 |
| **UI Charting** | Chart.js + ng2-charts | 4.x / 10.x |
| **Backend** | ASP.NET Core Web API | .NET 9 |
| **ORM** | Entity Framework Core | 9.x |
| **Database** | Microsoft SQL Server | 2022 |
| **Authentication** | JWT Bearer | ASP.NET Identity |
| **AI Integration** | Microsoft Semantic Kernel | - |
| **Logging** | Serilog | 10.x |
| **API Documentation** | Swagger / OpenAPI | Swashbuckle 10.x |
| **Containerization** | Docker + Docker Compose | - |
| **Code Quality** | Prettier (Frontend) | - |

---

## 📁 Project Structure

```
Nagarro-Project/
├── Backend/
│   └── FitTrack/                        # ASP.NET Core 9 Solution
│       ├── FitTrack.Web/                # Entry point: Controllers, Middleware, Program.cs
│       ├── FitTrack.Business/           # DTOs, Request/Response models, validators
│       ├── FitTrack.Services/           # Application services & interfaces
│       ├── FitTrack.DataAccess/         # EF Core DbContext, Repositories, Migrations
│       ├── FitTrack.Domain/             # Domain entities, enums, shared models
│       ├── FitTrack.Common/             # Shared utilities & cross-cutting concerns
│       ├── FitTrack.Tests.Unit/         # Unit tests
│       └── FitTrack.Tests.Integration/  # Integration tests
├── Frontend/
│   └── web-client/                      # Angular 21 SPA
│       └── src/
├── Diagrams/
│   └── ERD/                             # Entity Relationship Diagram
├── docs/
│   └── adr/                             # Architecture Decision Records
├── .github/                             # GitHub Actions CI/CD workflows
├── .pre-commit-config.yaml              # Pre-commit hooks configuration
└── docker-compose.yml                   # Full-stack orchestration
```

---

## 🚀 Getting Started

### Prerequisites

Choose your preferred setup method:

**Option A — Docker (Recommended):**
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (v4.x or later)

**Option B — Local Development:**
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 22+](https://nodejs.org/) and npm 11+
- [SQL Server 2022](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or LocalDB

---

### ⚡ Option A: Run with Docker (Recommended)

This is the fastest way to get the full stack running with **zero local dependencies** (other than Docker).

**1. Clone the repository**
```bash
git clone https://github.com/Fl0r1np/Nagarro-Project.git
cd Nagarro-Project
```

**2. Create your environment file**

Create a `.env` file in the project root and fill in your values.
See the [Environment Variables](#env-vars) section below for the full template.

**3. Start the entire stack**
```bash
docker-compose up --build
```

**4. Access the application**

| Service | URL |
|---|---|
| Frontend (Angular) | http://localhost:4200 |
| Backend API | http://localhost:8080 |
| Swagger UI | http://localhost:8080/swagger |
| SQL Server | `localhost,1433` |

> **Note:** The first build may take a few minutes as Docker downloads images and installs dependencies.

---

### 🛠️ Option B: Run Locally (without Docker)

#### Backend (.NET 9)

**Step 1 — Set up .NET User Secrets**

The backend uses [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) to manage sensitive configuration locally (instead of hardcoding values in `appsettings.json`).

Run the following commands from the `Backend/FitTrack/FitTrack.Web` directory to initialize and populate your secrets:

```bash
cd Backend/FitTrack/FitTrack.Web

# Initialize user secrets for the project (only needed once)
dotnet user-secrets init

# Set each secret individually
dotnet user-secrets set "JwtSettings:Secret" "SuperSecretFitTrackDevelopmentKeyThatIsVeryLongAndSecure123!"
dotnet user-secrets set "JwtSettings:Issuer" "FitTrackApi"
dotnet user-secrets set "JwtSettings:ExpiryMinutes" "120"
dotnet user-secrets set "JwtSettings:Audience" "FitTrackFrontend"
dotnet user-secrets set "EmailSettings:SenderName" "FitTrack App"
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@gmail.com"
dotnet user-secrets set "EmailSettings:Password" "YOUR_EMAIL_PASSWORD"
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

> **Note:** User Secrets are stored securely on your local machine and are **never committed to source control**. The `UserSecretsId` is already configured in `FitTrack.Web.csproj`.

**Step 2 — Restore, migrate and run**

```bash
cd Backend/FitTrack

# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update --project FitTrack.DataAccess --startup-project FitTrack.Web

# Run the API
dotnet run --project FitTrack.Web
```

The API will be available at `https://localhost:7xxx` (check the terminal output for the exact port).

#### Frontend (Angular)

```bash
cd Frontend/web-client

# Install dependencies
npm install

# Start the development server
ng serve
```

The frontend will be available at `http://localhost:4200` with hot-reloading enabled.

---

<a id="env-vars"></a>

## ⚙️ Environment Variables

The application is configured via a `.env` file in the project root (used by Docker Compose).

Create a `.env` file based on the following template:

```env
# =============================================================
# FitTrack - Environment Variables Template
# =============================================================
# Copy this file to .env and fill in your actual values:
#   cp .env.example .env
# NEVER commit your real .env file to version control!
# =============================================================

# -----------------------------------------------
# JWT Configuration
# -----------------------------------------------
Jwt__Key=YOUR_SUPER_SECRET_JWT_KEY_AT_LEAST_32_CHARS_LONG
Jwt__Issuer=FitTrackApi
Jwt__Audience=FitTrackClient

# -----------------------------------------------
# AI Backend — uncomment and configure ONE option
# -----------------------------------------------

# Option A: Google Gemini (cloud)
# To activate: uncomment the line in Program.cs (AddGoogleAIGeminiChatCompletion)
# Gemini__ApiKey=YOUR_GOOGLE_GEMINI_API_KEY

# Option B: Ollama (local LLM) — active by default
# Ensure Ollama is running with: ollama run llama3.1:8b
# No API key required. Docker connects via host.docker.internal:11434

# -----------------------------------------------
# Email Service (SMTP — for confirmation & password reset)
# -----------------------------------------------
EmailSettings__SmtpHost=smtp.example.com
EmailSettings__SmtpPort=587
EmailSettings__SenderEmail=no-reply@fittrack.com
EmailSettings__SenderPassword=YOUR_EMAIL_PASSWORD
```

> **⚠️ Never commit your `.env` file to version control.** It is already listed in `.gitignore`.

---

## 🧪 Running Tests

#### Backend Tests

```bash
cd Backend/FitTrack

# Run all tests (unit + integration)
dotnet test

# Run unit tests only
dotnet test FitTrack.Tests.Unit

# Run integration tests only
dotnet test FitTrack.Tests.Integration
```

#### Frontend Tests

```bash
cd Frontend/web-client

# Run tests with Vitest
npm test
```

---

## 📐 API Overview

The backend exposes a RESTful API documented via Swagger at `/swagger` when running locally or in development mode.

| Resource | Base Route | Description |
|---|---|---|
| Authentication | `POST /api/auth/...` | Register, login, email confirmation, password reset |
| Users | `GET/PUT /api/users/...` | Profile management, body weight logs |
| Workout Plans | `/api/workoutplans/...` | CRUD, search, favorites, current plan |
| Calories | `/api/calories/...` | Log entries, daily summaries |
| User Goals | `/api/users/{id}/goals/...` | Create, track, and achieve fitness goals |
| Exercises | `GET /api/exercises` | Browse the exercise library |
| AI Chat | `POST /api/chat/message` | AI fitness assistant (Gemini-powered) |

---

## 🏛️ Architecture

FitTrack follows a **Clean Architecture / Layered Architecture** pattern:

```
┌─────────────────────────────────┐
│         FitTrack.Web            │  ← HTTP Controllers, Middleware
├─────────────────────────────────┤
│       FitTrack.Services         │  ← Application logic, Interfaces
├─────────────────────────────────┤
│       FitTrack.Business         │  ← DTOs, Validators, Mappers
├─────────────────────────────────┤
│      FitTrack.DataAccess        │  ← EF Core, Repositories, Migrations
├─────────────────────────────────┤
│       FitTrack.Domain           │  ← Entities, Enums (no dependencies)
└─────────────────────────────────┘
           FitTrack.Common        ← Shared utilities (cross-cutting)
```

### Architecture Decision Records (ADRs)

Key architectural decisions are documented in [`/docs/adr`](./docs/adr):

### Entity Relationship Diagram

![ERD](./Diagrams/ERD/Nagarro-Project-ERD-2026-07-16T14_43_20.606Z.png)

---

## 🤝 Contributing

Contributions are welcome! Please follow the steps below:

1. **Fork** the repository
2. **Create a feature branch**: `git checkout -b feature/your-feature-name`
3. **Commit your changes**: `git commit -m 'feat: add some features'`
4. **Push to the branch**: `git push origin feature/your-feature-name`
5. **Open a Pull Request** targeting the `main` branch

### Code Style

- **Backend (.NET):** Follow standard C# conventions and the existing project structure
- **Frontend (Angular):** Code is formatted with [Prettier](https://prettier.io/) — configuration is defined in [`package.json`](./Frontend/web-client/package.json) (single quotes, 100-char print width, Angular HTML parser). Pre-commit hooks enforce formatting automatically.
- **Pre-commit hooks** are configured via `.pre-commit-config.yaml` to enforce formatting automatically

### Commit Convention

Follow [Conventional Commits](https://www.conventionalcommits.org/):
- `feat:` — new feature
- `fix:` — bug fix
- `docs:` — documentation changes
- `refactor:` — code refactoring without feature changes
- `test:` — adding or updating tests
- `chore:` — build process or tooling changes

---

## 📄 License

This project was developed as part of a **Nagarro apprenticeship program** and is intended for educational purposes.

---

<div align="center">
  <p>Built with ❤️ during the Nagarro Apprenticeship Program</p>
</div>
