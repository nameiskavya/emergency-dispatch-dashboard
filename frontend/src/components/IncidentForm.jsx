import React from "react";
import { useState } from "react";
import { analyzeIncident } from "../services/api";

const initialForm = {
  address: "Royal Alexandra Hospital, Edmonton",
  latitude: 53.5572,
  longitude: -113.4967,
  priority: "High",
  description: ""
};

export default function IncidentForm({ onSubmit }) {
    const [form, setForm] = useState(initialForm);
    const [aiResult, setAiResult] = useState(null);
    const [isAnalyzing, setIsAnalyzing] = useState(false);

  function updateField(field, value) {
    setForm((current) => ({ ...current, [field]: value }));
  }
    async function handleAnalyzeIncident() {
        setIsAnalyzing(true);

        try {
            const result = await analyzeIncident({
                description: form.description,
                address: form.address
            });

            setAiResult(result);

            setForm((current) => ({
                ...current,
                priority: result.suggestedPriority
            }));
        } finally {
            setIsAnalyzing(false);
        }
    }

  async function handleSubmit(event) {
    event.preventDefault();

    await onSubmit({
      ...form,
      latitude: Number(form.latitude),
      longitude: Number(form.longitude)
    });

    setForm(initialForm);
  }

  return (
    <form className="incident-form" onSubmit={handleSubmit}>
      <label>
        Address
        <input
          value={form.address}
          onChange={(event) => updateField("address", event.target.value)}
          required
        />
      </label>

      <div className="form-row">
        <label>
          Latitude
          <input
            type="number"
            step="any"
            value={form.latitude}
            onChange={(event) => updateField("latitude", event.target.value)}
            required
          />
        </label>

        <label>
          Longitude
          <input
            type="number"
            step="any"
            value={form.longitude}
            onChange={(event) => updateField("longitude", event.target.value)}
            required
          />
        </label>
      </div>

      <label>
        Priority
        <select
          value={form.priority}
          onChange={(event) => updateField("priority", event.target.value)}
        >
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
          <option>Critical</option>
        </select>
      </label>

      <label>
        Description
        <textarea
          value={form.description}
          onChange={(event) => updateField("description", event.target.value)}
          placeholder="Describe the emergency call..."
          required
        />
      </label>

    <button type="button" className="ghost-button" onClick={handleAnalyzeIncident}>
        {isAnalyzing ? "Analyzing..." : "Analyze with AI"}
    </button>

    {aiResult && (
        <div className="ai-result-card">
            <strong>AI Dispatch Recommendation</strong>
            <p><b>Priority:</b> {aiResult.suggestedPriority}</p>
            <p><b>Unit Type:</b> {aiResult.recommendedUnitType}</p>
            <p><b>Summary:</b> {aiResult.summary}</p>
            <p><b>Note:</b> {aiResult.dispatcherNote}</p>
        </div>
    )}

      <button type="submit">Create Incident</button>
    </form>
  );
}
