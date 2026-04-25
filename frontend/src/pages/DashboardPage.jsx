import React from "react";
import { Activity, Ambulance, Clock, Radio } from "lucide-react";
import IncidentForm from "../components/IncidentForm";
import IncidentTable from "../components/IncidentTable";
import KpiCard from "../components/KpiCard";
import MapView from "../components/MapView";
import UnitStatusPanel from "../components/UnitStatusPanel";
import { useDispatchData } from "../hooks/useDispatchData";

export default function DashboardPage() {
  const {
    incidents,
    units,
    kpis,
    toast,
    setToast,
    handleCreateIncident,
    handleAssignUnit,
    handleCloseIncident,
    handleUpdateUnitStatus
  } = useDispatchData();

  return (
    <main className="app-shell">
      <header className="topbar">
        <div>
          <p className="eyebrow">EMS Operations Simulation</p>
          <h1>Emergency Dispatch Dashboard</h1>
          <p className="subtext">
            Real-time incident tracking, EMS unit assignment, and operational visibility.
          </p>
        </div>
        <div className="status-pill">
          <Radio size={18} />
          Live Dispatch Mode
        </div>
      </header>

      {toast && (
        <div className="toast" onClick={() => setToast("")}>
          {toast}
        </div>
      )}

      <section className="kpi-grid">
        <KpiCard title="Active Incidents" value={kpis.activeIncidents} icon={<Activity />} />
        <KpiCard title="Available Units" value={kpis.availableUnits} icon={<Ambulance />} />
        <KpiCard
          title="Avg Response Time"
          value={`${kpis.avgResponseTimeSeconds}s`}
          icon={<Clock />}
        />
      </section>

      <section className="dashboard-grid">
        <div className="panel large-panel">
          <div className="panel-header">
            <h2>Incident Board</h2>
            <p>Open and assigned emergency calls</p>
          </div>
          <IncidentTable
            incidents={incidents}
            onAssign={handleAssignUnit}
            onClose={handleCloseIncident}
          />
        </div>

        <div className="panel">
          <div className="panel-header">
            <h2>Create Incident</h2>
            <p>Simulate emergency intake</p>
          </div>
          <IncidentForm onSubmit={handleCreateIncident} />
        </div>
      </section>

      <section className="dashboard-grid">
        <div className="panel">
          <div className="panel-header">
            <h2>Unit Status</h2>
            <p>EMS fleet availability</p>
          </div>
          <UnitStatusPanel units={units} onUpdateStatus={handleUpdateUnitStatus} />
        </div>

        <div className="panel large-panel">
          <div className="panel-header">
            <h2>Operational Map</h2>
            <p>Incident and unit locations around Edmonton</p>
          </div>
          <MapView incidents={incidents} units={units} />
        </div>
      </section>
    </main>
  );
}
