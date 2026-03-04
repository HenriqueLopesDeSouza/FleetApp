#  🚗  FleetApp
![.NET 8](https://img.shields.io/badge/.NET-8.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)
![Build](https://img.shields.io/badge/build-passing-brightgreen)


### FleetApp is a .NET 8 minimal API designed to manage a fleet of vehicles, It follows Clean Architecture principles with clear separation of layers, robust validation, and full unit and integration test coverage.

### 🧰 Technologies Used

- 🧱 **.NET 8 Minimal API** — lightweight and fast web API framework  
- ✅ **FluentValidation** — for input and business rule validation  
- 🪵 **Serilog** — structured logging (console and file)  
- 📘 **Swagger / Swashbuckle** — OpenAPI documentation  
- 🧩 **xUnit + Moq + FluentAssertions** — testing stack  
- 🐳 **Docker & Docker Compose** — containerization support  
- 🧼 **Clean Architecture** — modular design with clear separation of layers  
- 💾 **In-memory data store** — no database required for running or testing

### 🧱 Project Structure
<img width="256" height="177" alt="image" src="https://github.com/user-attachments/assets/149a24ab-a445-4c7c-802b-371912325b2f" />


### 🖥️  Running Locally (without Docker)

You can run FleetApp locally using the .NET SDK for development and debugging.  
If you prefer to use Docker instead, check the section ** Running with Docker** below.

> **Requirements:**
> - <a href="https://dotnet.microsoft.com/pt-br/download/dotnet/8.0" target="_blank">.NET 8 SDK</a> installed  
> - (Optional) Visual Studio 2022 or VS Code


---

#### Steps

```bash
# 1. Clone the repository
git clone https://github.com/HenriqueLopesDeSouza/FleetApp.git
cd FleetApp            # go to the project root, where FleetApp.sln is located
```
```bash
# 2. Restore and build the entire solution
dotnet restore FleetApp.sln
dotnet build   FleetApp.sln
```
```bash
# 3. (Optional) Trust HTTPS certificate if you want to use HTTPS
dotnet dev-certs https --trust
```

```bash
# 4. Run the API (simplest way - HTTP only)
dotnet run --project src/FleetApp.Api --no-launch-profile --urls http://localhost:8080
```
```bash
# 5. Open your browser at:
# http://localhost:8080/swagger
```

```bash
# 6. (Optional) To run with HTTPS profile
dotnet run --project src/FleetApp.Api
```
```bash
# 7. Run all tests
dotnet test FleetApp.sln
```

### 🐳 Running with Docker

FleetApp includes full Docker support for running the API inside a containerized environment.  
This is the recommended way to run the application, since it does **not require the .NET SDK** to be installed on your machine.

> **Requirements:**  
> - [Docker Desktop](https://www.docker.com/) installed and running

---

####  Steps

```bash
# 1. Clone the repository
git clone https://github.com/HenriqueLopesDeSouza/FleetApp.git
cd FleetApp            # go to the project root, where docker-compose.yml is located
```

```bash
# 2. Build and start the containers
docker-compose up --build
```

```bash
# 3. (Optional) Run in detached mode (background)
docker-compose up -d --build
```
```bash
# 4. Stop the containers
docker-compose down
```

### Access the application

Once Docker finishes building and starts the container, open your browser at:
http://localhost:8080/swagger

---
Developed by **Henrique Lopes de Souza**  
📫 [LinkedIn](https://www.linkedin.com/in/henrique-lopes-de-souza/) • [GitHub](https://github.com/HenriqueLopesDeSouza)


### 🔎 Hiring Readiness

To help recruiters evaluate the project faster, a review checklist is available at:

- `docs/HIRING_READINESS_REVIEW.md`

A CI workflow is also available at:

- `.github/workflows/ci.yml`


### 🧭 Senior-level signals (without overengineering)

This project keeps the scope simple while still exposing production-minded signals:

- `GET /health` for fast liveness checks
- `GET /info` for lightweight service metadata
- CI pipeline for restore/build/test in every push/PR
- Structured logging and standardized error responses

