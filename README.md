
# Emergency Dispatch Simulation Dashboard

A full-stack portfolio project inspired by EMS dispatch workflows used in healthcare emergency operations.

## Tech Stack

- Frontend: React + Vite
- Backend: C# ASP.NET Core Web API
- Database: SQL Server / SSMS
- Real-time: SignalR
- API Style: REST
- Map: Leaflet
- Architecture: Layered production-style structure

> Note: The original requirement mentioned Socket.IO, but because the backend is C# .NET, this project uses SignalR. SignalR is the Microsoft-native real-time communication library and is the best match for ASP.NET Core.

## Features

- Create emergency incidents
- Track EMS units
- Suggest nearest available unit
- Prevent assigning busy units
- Match ALS/BLS unit types to incident priority
- Real-time incident and unit updates
- KPI dashboard
- Map view
- Audit logs
- Basic dispatcher login simulation

## Folder Structure

```text
emergency-dispatch-dashboard/
├── backend/
│   └── Dispatch.Api/
├── frontend/
│   └── src/
├── database/
└── docs/
```

## How to Run

### 1. Database

Open SQL Server Management Studio and run:

```sql
database/schema.sql
database/seed.sql
```

Create a database named:

```sql
DispatchDashboardDb
```

### 2. Backend

```bash
cd backend/Dispatch.Api
dotnet restore
dotnet run
```

Backend runs on:

```text
https://localhost:7001
http://localhost:5000
```

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on:

```text
http://localhost:5173
```

## Demo Login

```text
Username: dispatcher
Password: dispatch123
```

## Portfolio Talking Points

This project demonstrates:

- Real-time healthcare-style operations dashboard
- REST API design
- SQL Server relational database modelling
- Dispatch logic and business rules
- Audit logging
- Incident lifecycle management
- Unit availability tracking
- Frontend state management
- Map-based operational visibility

# 🚑 Emergency Dispatch Dashboard (EMS Simulation)

A full-stack emergency dispatch simulation system inspired by healthcare EMS operations, built with modern web technologies and AI-assisted decision support.

---

## 🔧 Tech Stack

- Frontend: React (Vite)
- Backend: ASP.NET Core Web API (.NET)
- Database: SQL Server (SSMS)
- Real-time: SignalR (scaffolded)
- AI: Custom incident analysis engine

---

## ⚡ Features

### 🚨 Incident Management
- Create and track emergency incidents
- Assign priority levels (Low → Critical)
- Manage lifecycle (Open → Assigned → Closed)

### 🚑 Unit Dispatch System
- Track EMS units (ALS / BLS)
- Prevent double assignment
- Status tracking (Available → En Route → On Scene)

### 🧠 AI-Assisted Dispatch (NEW)
- Analyze incident descriptions
- Suggest priority levels
- Recommend unit type (ALS/BLS)
- Generate dispatcher-ready summaries

### 📊 Dashboard
- Active incidents
- Available units
- Response time KPIs

### 🗺️ Map View
- Real-time incident + unit locations

---

## 🧠 AI Feature Example

Input:

> "Elderly male has chest pain and difficulty breathing"

Output:

- Priority: **High**
- Recommended Unit: **ALS**
- Summary + dispatcher note

---

## 🚀 How to Run

### Backend

```bash
cd backend/Dispatch.Api
dotnet run

