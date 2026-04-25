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
