import type { AuditLog } from "../types";
import IntegrityBadge from "./IntegrityBadge";

export default function AuditLogTable({ logs }: { logs: AuditLog[] }) {
  if (logs.length === 0) {
    return (
      <div style={{
        padding: "24px", textAlign: "center", color: "#9ca3af",
        fontSize: "13px", borderRadius: "14px",
        background: "rgba(107,114,128,0.03)", border: "1px solid rgba(107,114,128,0.08)",
      }}>
        Henüz audit kaydı bulunmuyor.
      </div>
    );
  }

  return (
    <div style={{ overflowX: "auto" }}>
      <table style={{
        width: "100%", borderCollapse: "separate", borderSpacing: "0",
        fontSize: "13px",
      }}>
        <thead>
          <tr style={{ textAlign: "left" }}>
            {["Zaman", "Job ID", "Karar", "Seal", "Kırılma Nokt.", "Süre", "Kaynak"].map(h => (
              <th key={h} style={{
                padding: "10px 12px", fontWeight: 600, color: "#64748b",
                fontSize: "11px", textTransform: "uppercase", letterSpacing: "0.05em",
                borderBottom: "1px solid rgba(0,0,0,0.06)",
              }}>
                {h}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {logs.map(log => (
            <tr key={log.id} style={{
              borderBottom: "1px solid rgba(0,0,0,0.04)",
              transition: "background 0.15s",
            }}
              onMouseOver={(e) => (e.currentTarget.style.background = "rgba(0,0,0,0.01)")}
              onMouseOut={(e) => (e.currentTarget.style.background = "transparent")}
            >
              <td style={{ padding: "10px 12px", color: "#6b7280", whiteSpace: "nowrap" }}>
                {new Date(log.auditedAtUtc).toLocaleString()}
              </td>
              <td style={{ padding: "10px 12px" }}>
                <code style={{
                  fontSize: "11px", background: "rgba(0,0,0,0.03)",
                  padding: "2px 6px", borderRadius: "6px",
                }}>
                  {log.jobId.slice(0, 8)}...
                </code>
              </td>
              <td style={{ padding: "10px 12px" }}>
                <IntegrityBadge verdict={log.verdict} />
              </td>
              <td style={{ padding: "10px 12px" }}>
                <span style={{
                  fontSize: "12px", fontWeight: 700,
                  color: log.sealValid ? "#16a34a" : "#dc2626",
                }}>
                  {log.sealValid ? "✓" : "✗"}
                </span>
              </td>
              <td style={{ padding: "10px 12px", color: "#6b7280" }}>
                {log.brokenAtIndex !== null && log.brokenAtIndex !== undefined
                  ? `#${log.brokenAtIndex}`
                  : "—"}
              </td>
              <td style={{ padding: "10px 12px", color: "#6b7280" }}>
                {log.auditDurationMs}ms
              </td>
              <td style={{ padding: "10px 12px" }}>
                <span style={{
                  fontSize: "11px", padding: "2px 8px", borderRadius: "8px",
                  background: "rgba(14,165,233,0.06)", color: "#0284c7", fontWeight: 600,
                }}>
                  {log.triggerSource}
                </span>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
