import { useEffect, useState } from "react";
import { getAuditLogs } from "../services/api";
import type { AuditLog } from "../types";
import AuditLogTable from "../components/AuditLogTable";

export default function AuditTrailPage() {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [filterJobId, setFilterJobId] = useState("");

  const fetchLogs = async () => {
    try {
      setLoading(true);
      const data = await getAuditLogs(filterJobId || undefined);
      setLogs(data);
    } catch {
      setLogs([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchLogs();
  }, []);

  return (
    <div className="max-w-6xl mx-auto px-6 py-10">
      <div style={{ marginBottom: "24px" }}>
        <h1 style={{
          fontSize: "24px", fontWeight: 800, color: "#0f172a",
          display: "flex", alignItems: "center", gap: "10px",
        }}>
          <span style={{ fontSize: "24px" }}>🔍</span>
          Forensic Audit Trail
        </h1>
        <p style={{ color: "#64748b", fontSize: "13px", marginTop: "6px" }}>
          Tüm bütünlük denetim kayıtları — zaman damgası, karar, forensic detaylar
        </p>
      </div>

      {/* Filter */}
      <div style={{
        display: "flex", gap: "12px", marginBottom: "20px",
        alignItems: "center",
      }}>
        <input
          type="text"
          placeholder="Job ID ile filtrele..."
          value={filterJobId}
          onChange={(e) => setFilterJobId(e.target.value)}
          style={{
            flex: 1, padding: "10px 16px", borderRadius: "12px",
            border: "1px solid rgba(0,0,0,0.08)", fontSize: "13px",
            background: "rgba(255,255,255,0.8)", outline: "none",
            transition: "border-color 0.2s",
          }}
          onFocus={(e) => (e.target.style.borderColor = "rgba(14,165,233,0.4)")}
          onBlur={(e) => (e.target.style.borderColor = "rgba(0,0,0,0.08)")}
        />
        <button
          onClick={fetchLogs}
          style={{
            padding: "10px 20px", borderRadius: "12px", fontSize: "13px",
            fontWeight: 600, border: "none",
            background: "linear-gradient(135deg, rgba(14,165,233,0.9), rgba(20,184,166,0.8))",
            color: "white", cursor: "pointer", transition: "opacity 0.2s",
          }}
          onMouseOver={(e) => (e.currentTarget.style.opacity = "0.85")}
          onMouseOut={(e) => (e.currentTarget.style.opacity = "1")}
        >
          🔎 Ara
        </button>
      </div>

      {/* Results */}
      <div style={{
        padding: "20px", borderRadius: "16px",
        background: "rgba(255,255,255,0.7)", border: "1px solid rgba(0,0,0,0.06)",
        backdropFilter: "blur(8px)",
      }}>
        {loading ? (
          <div style={{ textAlign: "center", padding: "40px", color: "#9ca3af" }}>
            Audit kayıtları yükleniyor...
          </div>
        ) : (
          <>
            <div style={{ marginBottom: "12px", fontSize: "12px", color: "#9ca3af" }}>
              {logs.length} kayıt bulundu
            </div>
            <AuditLogTable logs={logs} />
          </>
        )}
      </div>
    </div>
  );
}
