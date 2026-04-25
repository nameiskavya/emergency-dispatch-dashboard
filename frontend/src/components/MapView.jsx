import React from "react";
import { MapContainer, Marker, Popup, TileLayer } from "react-leaflet";

export default function MapView({ incidents, units }) {
  return (
    <div className="map-container">
      <MapContainer center={[53.5461, -113.4938]} zoom={11} scrollWheelZoom={false}>
        <TileLayer
          attribution="&copy; OpenStreetMap contributors"
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />

        {incidents.map((incident) => (
          <Marker key={`incident-${incident.id}`} position={[incident.latitude, incident.longitude]}>
            <Popup>
              <strong>Incident #{incident.id}</strong>
              <br />
              {incident.priority} - {incident.address}
            </Popup>
          </Marker>
        ))}

        {units.map((unit) => (
          <Marker key={`unit-${unit.id}`} position={[unit.latitude, unit.longitude]}>
            <Popup>
              <strong>{unit.unitCode}</strong>
              <br />
              {unit.unitType} - {unit.status}
            </Popup>
          </Marker>
        ))}
      </MapContainer>
    </div>
  );
}
