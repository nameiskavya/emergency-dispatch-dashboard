import axios from "axios";

export const api = axios.create({
    baseURL: "http://localhost:5000/api"
});

export async function getIncidents() {
  const response = await api.get("/incidents/active");
  return response.data;
}

export async function createIncident(payload) {
  const response = await api.post("/incidents", payload);
  return response.data;
}

export async function updateIncidentStatus(id, status) {
  const response = await api.patch(`/incidents/${id}/status`, { status });
  return response.data;
}

export async function getUnits() {
  const response = await api.get("/units");
  return response.data;
}

export async function updateUnitStatus(id, status) {
  const response = await api.patch(`/units/${id}/status`, { status });
  return response.data;
}

export async function assignNearestUnit(incidentId) {
  const response = await api.post(`/dispatch/assign/${incidentId}`);
  return response.data;
}

export async function getKpis() {
  const response = await api.get("/kpis");
  return response.data;
}

export async function analyzeIncident(payload) {
    const response = await api.post("/ai/analyze-incident", payload);
    return response.data;
}