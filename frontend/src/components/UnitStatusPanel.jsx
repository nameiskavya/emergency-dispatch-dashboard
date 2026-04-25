import React from "react";

const statuses = ["Available", "Dispatched", "En Route", "On Scene", "Transporting"];

export default function UnitStatusPanel({ units, onUpdateStatus }) {
  return (
    <div className="unit-list">
      {units.map((unit) => (
        <div className="unit-card" key={unit.id}>
          <div>
            <strong>{unit.unitCode}</strong>
            <p>{unit.unitType} Unit</p>
          </div>

          <select
            value={unit.status}
            onChange={(event) => onUpdateStatus(unit.id, event.target.value)}
          >
            {statuses.map((status) => (
              <option key={status}>{status}</option>
            ))}
          </select>
        </div>
      ))}
    </div>
  );
}
