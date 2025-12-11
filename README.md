# **Energy Meter Simulation – Distributed Grid Simulation**

This project implements a distributed smart-grid simulation composed of multiple independent services that communicate through **RabbitMQ**.
The system simulates energy meters, aggregates their data, coordinates global simulation time, and supports advanced testing scenarios such as scaling, failure recovery, and load testing.

---

## 1. Prerequisites & Setup

Before running the system, make sure you have the following installed:

### **Required software**

* **.NET SDK 9.0 or later**
  Verify with:

  ```bash
  dotnet --version
  ```
* **Docker Desktop** (Windows/macOS) or Docker Engine (Linux)
* **RabbitMQ** (run via Docker, instructions below)
* **Git Bash** or WSL (for bash scripts)
* **Windows PowerShell** (for PowerShell scripts)

### **Clone the repository or downloading the ZIP**

```bash
git clone <your-repo-url>
cd "Energy Meter Simulation"
```

### **Build the entire solution**

```bash
dotnet restore
dotnet clean
dotnet build
```

---

## 2. RabbitMQ Configuration

RabbitMQ is required for message passing between simulators, aggregator, and the clock service.
Use Docker to start the RabbitMQ service.

###  Start RabbitMQ (Bash)

```bash
Scripts/rabbitmq/bash-rabbitmq-up.sh
```

###  Start RabbitMQ (PowerShell)

```powershell
.\Scripts\rabbitmq\powerShell-rabbitmq-up.ps1
```

RabbitMQ will start with:

* **AMQP** broker: `amqp://guest:guest@localhost:5672`
* **Management UI**: [http://localhost:15672](http://localhost:15672)

  * username: `guest`
  * password: `guest`

###  Stop RabbitMQ (Bash)

```bash
Scripts/rabbitmq/bash-rabbitmq-down.sh
```

###  Stop RabbitMQ (PowerShell)

```powershell
.\Scripts\rabbitmq\powerShell-rabbitmq-down.ps1
```

---

## 3. How to Run the System

There are three main execution modes:

---

### **A) Parameterized Simulation (choose number of meters + type)**

#### **Bash**

```bash
Scripts/parameters/bash-start-all.sh 5 hydro
Scripts/parameters/bash-stop-all.sh
```

#### **PowerShell**

```powershell
.\Scripts\parameters\powerShell-start-all.ps1 -Simulators 5 -MeterType "hydro"
.\Scripts\parameters\powerShell-stop-all.ps1
```

---

### **B) Demo Simulation (Clock + Aggregator + 3 meters)**

#### **Bash**

```bash
Scripts/demo/bash-start-all.sh
Scripts/demo/bash-stop-all.sh
```

#### **PowerShell**

```powershell
.\Scripts\demo\powerShell-start-all.ps1
.\Scripts\demo\powerShell-stop-all.ps1
```

---

### **C) Load Testing (5, 20, 50 simulators automatically)**

#### **Bash**

```bash
Scripts/tests/load/bash-run-load-tests.sh hydro 120
```

#### **PowerShell**

```powershell
.\Scripts\tests\load\powerShell-run-load-tests.ps1 -DurationSeconds 120
```

---

### **D) Failure Scenarios**

#### Restart the Clock Service

(Bash)

```bash
Scripts/tests/failures/bash-restart-clock.sh
```

(PowerShell)

```powershell
.\Scripts\tests\failures\powerShell-restart-clock.ps1
```

#### Kill a specific simulator

(Bash)

```bash
Scripts/tests/failures/bash-kill-simulator.sh 1
```

(PowerShell)

```powershell
.\Scripts\tests\failures\powerShell-kill-simulator.ps1 -SimulatorIndex 1
```

---

### **E) Dynamic Scaling**

#### Add a new simulator

(Bash)

```bash
Scripts/tests/scaling/bash-add-simulator.sh hydro
```

(PowerShell)

```powershell
.\Scripts\tests\scaling\powerShell-add-simulator.ps1 -MeterType hydro
```

Add a specific one:

```powershell
.\Scripts\tests\scaling\powerShell-add-simulator.ps1 -MeterType wind -MeterId "wind-500" -MeterName "Wind Turbo"
```

#### Remove a simulator

(Bash)

```bash
Scripts/tests/scaling/bash-remove-simulator.sh 1
```

(PowerShell)

```powershell
.\Scripts\tests\scaling\powerShell-remove-simulator.ps1 -SimulatorIndex 1
```

---

## 4. Troubleshooting Guide

### RabbitMQ not starting

* Ensure Docker Desktop is running
* Run:

  ```bash
  docker ps -a
  ```
* If container exists but is stopped:

  ```bash
  docker start energy-rabbitmq
  ```

---

### Scripts are writing logs to the wrong directory

Ensure the project structure is intact:

```
Energy Meter Simulation/
    Scripts/
        parameters/
        demo/
        tests/
        scaling/
        rabbitmq/
    logs/
```

If logs appear inside `Scripts/`, remove old folders and verify `SOLUTION_ROOT` is computed correctly.

---

### Processes fail to stop

If PID file references dead processes:

```bash
rm Scripts/parameters/pids.txt
```

Then restart the system.

---

### "Cannot connect to RabbitMQ"

Check:

1. RabbitMQ is running
2. Port 5672 is not occupied
3. The container is accessible:

```bash
telnet localhost 5672
```

---

### Aggregator receives no messages

Possible causes:

* ClockService not running
* Wrong exchange or routing key
* RabbitMQ queues not created
  → Check UI: [http://localhost:15672](http://localhost:15672)

---

### Having trouble with load tests

* Increase Docker resources (RAM, CPU)
* Reduce simulator count for limited hardware
* Ensure old processes are not still running:

  ```powershell
  Get-Process dotnet
  ```

---

## Summary

This README provides:

* Full prerequisites & installation
* RabbitMQ setup (Docker-based)
* All modes to run the system (parameterized, demo, tests, scaling, failures)
* Troubleshooting for common problems

