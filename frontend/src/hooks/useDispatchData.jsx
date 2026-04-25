import React, { useEffect, useState } from "react";
import {
    assignNearestUnit,
    createIncident,
    getIncidents,
    getKpis,
    getUnits,
    updateIncidentStatus,
    updateUnitStatus
} from "../services/api";
import { createDispatchConnection } from "../services/realtime";

export function useDispatchData() {
    const [incidents, setIncidents] = useState([]);
    const [units, setUnits] = useState([]);
    const [kpis, setKpis] = useState({
        activeIncidents: 0,
        availableUnits: 0,
        avgResponseTimeSeconds: 0
    });
    const [toast, setToast] = useState("");

    async function refreshAll() {
        const [incidentData, unitData, kpiData] = await Promise.all([
            getIncidents(),
            getUnits(),
            getKpis()
        ]);

        setIncidents(incidentData);
        setUnits(unitData);
        setKpis(kpiData);
    }

    useEffect(() => {
        refreshAll();

        const connection = createDispatchConnection();

        connection.on("IncidentCreated", refreshAll);
        connection.on("IncidentUpdated", refreshAll);
        connection.on("UnitUpdated", refreshAll);

        connection.on("DispatchAssignmentCompleted", (result) => {
            setToast(`${result.unitCode} assigned to incident #${result.incidentId}`);
            refreshAll();
        });

        connection
            .start()
            .then(() => connection.invoke("JoinDashboard"))
            .catch((error) => {
                console.warn("SignalR failed, continuing without live updates:", error);
            });

        return () => {
            if (connection && connection.stop) {
                connection.stop();
            }
        };
    }, []);

    async function handleCreateIncident(payload) {
        await createIncident(payload);
        await refreshAll();
    }

    async function handleAssignUnit(incidentId) {
        const result = await assignNearestUnit(incidentId);
        setToast(result.message);
        await refreshAll();
    }

    async function handleCloseIncident(incidentId) {
        await updateIncidentStatus(incidentId, "Closed");
        await refreshAll();
    }

    async function handleUpdateUnitStatus(unitId, status) {
        await updateUnitStatus(unitId, status);
        await refreshAll();
    }

    return {
        incidents,
        units,
        kpis,
        toast,
        setToast,
        handleCreateIncident,
        handleAssignUnit,
        handleCloseIncident,
        handleUpdateUnitStatus
    };
}