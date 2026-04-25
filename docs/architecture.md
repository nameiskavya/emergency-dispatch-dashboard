# Architecture Overview

## High-Level Flow

```text
Dispatcher UI
    ↓ REST API
ASP.NET Core Web API
    ↓
Dispatch Service Layer
    ↓
SQL Server Database
    ↓
SignalR Hub
    ↓
Live Dashboard Updates
```

## Main Modules

### 1. Incident Management

Responsible for:

- Creating incidents
- Updating status
- Viewing active incidents
- Storing priority, location, and timestamps

### 2. EMS Unit Management

Responsible for:

- Tracking ALS/BLS units
- Updating unit status
- Tracking location
- Preventing double assignment

### 3. Dispatch Logic

Rules:

- Critical and High priority incidents prefer ALS units
- Medium and Low priority incidents can use BLS units
- Busy units cannot be assigned
- Nearest available unit is recommended using Haversine distance
- Response time starts when incident is created and ends when unit is assigned

### 4. Real-Time Layer

SignalR broadcasts:

- Incident created
- Incident updated
- Unit updated
- Dispatch assignment completed

### 5. Audit Logs

Tracks:

- Incident creation
- Unit assignment
- Status changes
- Dispatcher actions
