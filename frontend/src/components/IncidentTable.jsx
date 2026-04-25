import React from "react";

export default function IncidentTable({ incidents, onAssign, onClose }) {
  return (
    <div className="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Priority</th>
            <th>Address</th>
            <th>Status</th>
            <th>Created</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {incidents.map((incident) => (
            <tr key={incident.id}>
              <td>#{incident.id}</td>
              <td>
                <span className={`priority ${incident.priority.toLowerCase()}`}>
                  {incident.priority}
                </span>
              </td>
              <td>
                <strong>{incident.address}</strong>
                <small>{incident.description}</small>
              </td>
              <td>{incident.status}</td>
              <td>{new Date(incident.createdAt).toLocaleTimeString()}</td>
              <td className="action-cell">
                {incident.status === "Open" && (
                  <button onClick={() => onAssign(incident.id)}>Assign</button>
                )}
                <button className="ghost-button" onClick={() => onClose(incident.id)}>
                  Close
                </button>
              </td>
            </tr>
          ))}

          {incidents.length === 0 && (
            <tr>
              <td colSpan="6" className="empty-state">
                No active incidents.
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}
