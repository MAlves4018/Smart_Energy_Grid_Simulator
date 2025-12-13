# **Energy Meter Simulation – Distributed Grid Simulation**

This project implements a distributed smart-grid simulation composed of multiple independent services that communicate through **RabbitMQ**.
The system simulates energy meters, aggregates their data, coordinates global simulation time, and supports advanced testing scenarios such as scaling, failure recovery, and load testing.



## System Architecture Overview

The system follows a distributed microservice architecture composed of independent .NET services communicating asynchronously via RabbitMQ.

**Main components:**

* **ClockService** – Centralized simulation time coordination
* **Simulator(s)** – Energy producers and consumers
* **Aggregator** – Grid balance computation and publication
* **RabbitMQ** – Message broker for decoupled communication

Each service runs independently and can be scaled, restarted, or replaced without affecting the others.



## Message Flow

1. ClockService publishes `TimeTickMessage` every simulated interval (15 minutes).
2. Simulators receive time ticks and generate `EnergyReadingMessage`.
3. Energy readings are published to RabbitMQ.
4. Aggregator consumes energy readings, aggregates production and consumption, and publishes `GridBalanceMessage`.
5. Grid balance messages can be observed or consumed by external systems.

All communication is asynchronous and event-driven.



## Testing Strategy and Code Coverage (Assignment 03 – Part C)

### Overview

This phase focuses on **comprehensive unit testing of critical business logic**, with a target of **≥ 80% code coverage on important components**, as required by the assignment.

Coverage is evaluated **qualitatively**, not only numerically:

* Core simulation and aggregation logic must be well covered.
* Infrastructure and hosting code is intentionally excluded or documented as non-critical.



### Test Projects

The solution includes a dedicated test project per service:

* **Shared.Tests**

  * Message contracts
  * JSON serialization / deserialization
* **Simulator.Tests**

  * Energy meter logic (producers & consumers)
  * Weather and scenario-dependent behavior
* **Aggregator.Tests**

  * Grid aggregation logic
  * Per-tick balance calculation
  * Edge cases (deficit, reset, unknown meters)
* **ClockService.Tests**

  * Time coordination
  * RabbitMQ publish/subscribe behavior (mocked)



### Test Categories Covered

* Energy meter production and consumption rules
* Message serialization round-trip consistency
* Aggregator balance calculation correctness
* RabbitMQ publishing and subscription logic (via mocks)
* Error and edge-case handling (invalid messages, handler failures)

Tests follow:

* **AAA pattern (Arrange–Act–Assert)**
* **Full isolation**
* **Deterministic behavior**
* **FluentAssertions for readable assertions**



## Code Coverage Measurement

### Tools Used

* **XPlat Code Coverage** (built-in .NET collector)
* **Coverlet (Cobertura format)**
* **ReportGenerator** (HTML + TextSummary)



### Commands Used

#### Clean previous results

```powershell
Get-ChildItem -Recurse -Directory -Filter TestResults | Remove-Item -Recurse -Force
Remove-Item -Recurse -Force .\coveragereport_core -ErrorAction SilentlyContinue
```

#### Run tests with coverage

```powershell
dotnet test ".\Energy Meter Simulation.sln" `
  --collect:"XPlat Code Coverage" `
  --settings .\coverage.runsettings
```

#### Generate HTML coverage report

```powershell
$reports = (Get-ChildItem -Recurse -Filter "coverage.cobertura.xml").FullName -join ";"

reportgenerator `
  -reports:"$reports" `
  -targetdir:"coveragereport_core" `
  -reporttypes:"Html;TextSummary" `
  -assemblyfilters:"+Shared;+Aggregator;+Energy Meter Simulation;-ClockService;-SimulatorHost;-*.Tests" `
  -filefilters:"-**\Program.cs;-**\*HostedService*.cs;-**\*Worker*.cs;-**\*BackgroundService*.cs;-**\*ChannelAdapter*.cs;-**\Presentation\**;-**\Engine\Realtime\Observers\**;-**\*ServiceCollectionExtensions*.cs;-**\*TelemetryStream*.cs;-**\Shared\*Configuration*.cs;-**\Shared\RabbitMqTopology.cs"
```

Open report:

```powershell
start .\coveragereport_core\index.html
```



### Coverage Results (Critical Components)

```
Line coverage:     90.2%
Branch coverage:   85.6%
Method coverage:   96.8%
Full method cov.:  92.6%
```

**Assemblies evaluated:** 3
**Classes:** 35
**Files:** 31

#### Per-module highlights:

* **Shared**: 100%

  * All message contracts fully covered
* **Energy Meter Simulation (Domain & Engine)**: ~97%

  * All meter types at or near 100%
  * Simulation engine >94%
* **Aggregator**

  * Core logic fully tested
  * Remaining uncovered code is infrastructure-bound and documented

A detailed **coverage scope and exclusion rationale** is included in the documentation to justify exclusions (bootstrap, hosting, infinite loops, adapters).



### Coverage Philosophy

The ≥80% requirement is met **where it matters**:

* Deterministic business logic
* Simulation correctness
* Message integrity
* Aggregation rules

Infrastructure code (e.g., `Program.cs`, hosted services, wiring) is:

* Not meaningful to unit test
* Either excluded from coverage or documented as non-critical

This aligns with the assignment’s intent and professional testing practices.



## Prerequisites & Setup

### Required software

* **.NET SDK 9.0 or later**
* **Docker Desktop / Docker Engine**
* **RabbitMQ** (via Docker)
* **Git Bash / WSL**
* **PowerShell**

Verify .NET:

```bash
dotnet --version
```



## Verifying System Functionality (Reproducibility Guide)

To validate that the system is correctly configured, fully functional, and compliant with the assignment requirements, the following commands can be executed **in order** from the project root.

This procedure allows an evaluator to confirm:

* Successful compilation
* Passing unit tests
* Correct Docker containerization
* Proper service orchestration
* RabbitMQ connectivity
* End-to-end message flow between services



### 1) Verify prerequisites

```powershell
dotnet --version
docker --version
docker compose version
```

Expected:

* .NET SDK 9.0.x
* Docker Engine and Docker Compose available



### 2) Validate .NET solution (without Docker)

Clean, restore, build, and test the solution:

```powershell
dotnet clean
dotnet restore
dotnet build
dotnet test
```

Expected:

* Build succeeds
* All unit tests pass

This confirms that the codebase is consistent and the business logic is correct before containerization.



### 3) Validate Docker Compose configuration

```powershell
docker compose config
```

Expected:

* Expanded configuration without errors
* Services, networks, and environment variables correctly resolved



### 4) Build and start the distributed system

```powershell
docker compose up -d --build
```

Expected:

* All services start successfully
* RabbitMQ reports `healthy`
* No container enters a restart loop



### 5) Check running services

```powershell
docker compose ps
```

Expected:

* All services in `Up` state:

  * rabbitmq
  * clock
  * aggregator
  * simulators



### 6) Inspect service logs

Clock service:

```powershell
docker compose logs -f clock
```

Aggregator:

```powershell
docker compose logs -f aggregator
```

Expected:

* Clock publishes simulated time ticks
* Aggregator connects to RabbitMQ, consumes readings, and publishes grid balances



### 7) Verify environment variable injection (critical)

```powershell
docker exec -it energy-aggregator printenv | findstr RabbitMQ
```

Expected output includes:

```
RabbitMQ__Host=rabbitmq
RabbitMQ__Port=5672
RabbitMQ__Username=admin
RabbitMQ__Password=admin123
```

This confirms that configuration is correctly injected via Docker Compose and consumed by the application.



### 8) Dynamic scaling test (orchestration requirement)

```powershell
docker compose up -d --scale solar-001=3
```

Expected:

* Additional simulator containers are started
* Aggregator continues to process readings without interruption



### 9) Shutdown and cleanup

Stop services:

```powershell
docker compose down
```

Optional full cleanup (including volumes):

```powershell
docker compose down -v
```



### Interpretation

If all steps complete successfully, the following is confirmed:

* The solution builds and runs correctly
* Unit tests validate critical business logic
* Services are fully containerized
* Docker Compose orchestration is functional
* RabbitMQ communication works end-to-end
* The system supports scaling and fault isolation

This procedure demonstrates full compliance with **Assignment 03 functional and architectural requirements**.

## RabbitMQ Configuration

Start RabbitMQ using Docker.

### Bash

```bash
Scripts/rabbitmq/bash-rabbitmq-up.sh
```

### PowerShell

```powershell
.\Scripts\rabbitmq\powerShell-rabbitmq-up.ps1
```

RabbitMQ endpoints:

* AMQP: `amqp://guest:guest@localhost:5672`
* Management UI: [http://localhost:15672](http://localhost:15672)



## Running the System

### A) Parameterized Simulation

```bash
Scripts/parameters/bash-start-all.sh 5 hydro
```

### B) Demo Mode

```bash
Scripts/demo/bash-start-all.sh
```

### C) Load Testing

```bash
Scripts/tests/load/bash-run-load-tests.sh hydro 120
```

### D) Failure Scenarios

```bash
Scripts/tests/failures/bash-restart-clock.sh
```

### E) Dynamic Scaling

```bash
Scripts/tests/scaling/bash-add-simulator.sh hydro
```



## Troubleshooting

Includes:

* RabbitMQ startup issues
* Script path problems
* Stale processes
* Missing queues
* Load test resource limits

(unchanged from previous version)



## Summary

This project provides:

* Fully containerized distributed simulation
* Deterministic and testable business logic
* Comprehensive unit test suite
* ≥80% coverage on critical components
* Documented exclusions and rationale
* Production-ready testing and documentation
