import type { QuarantineStatus } from "../types";

interface Props {
  quarantine: QuarantineStatus;
  onRelease?: () => void;
}

export default function QuarantineBanner({ quarantine, onRelease }: Props) {
  return (
    <div
      style={{
        background: "linear-gradient(135deg, rgba(220,38,38,0.06), rgba(234,88,12,0.04))",
        border: "1px solid rgba(220,38,38,0.2)",
        borderRadius: "16px",
        padding: "20px 24px",
        marginBottom: "20px",
      }}
    >
      <div style={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
        <div style={{ display: "flex", alignItems: "center", gap: "12px" }}>
          <span style={{ fontSize: "28px" }}>🔒</span>
          <div>
            <div style={{ fontWeight: 700, color: "#dc2626", fontSize: "15px" }}>
              KARANTİNA AKTİF
            </div>
            <div style={{ fontSize: "13px", color: "#6b7280", marginTop: "4px" }}>
              {quarantine.description}
            </div>
            <div style={{ fontSize: "11px", color: "#9ca3af", marginTop: "2px" }}>
              Gerekçe: {quarantine.reason} · {new Date(quarantine.quarantinedAtUtc).toLocaleString()}
            </div>
          </div>
        </div>
        {onRelease && (
          <button
            onClick={onRelease}
            style={{
              padding: "8px 16px",
              borderRadius: "12px",
              border: "1px solid rgba(220,38,38,0.3)",
              background: "rgba(220,38,38,0.08)",
              color: "#dc2626",
              fontWeight: 600,
              fontSize: "13px",
              cursor: "pointer",
              transition: "all 0.2s",
            }}
            onMouseOver={(e) => (e.currentTarget.style.background = "rgba(220,38,38,0.15)")}
            onMouseOut={(e) => (e.currentTarget.style.background = "rgba(220,38,38,0.08)")}
          >
            Karantinayı Kaldır
          </button>
        )}
      </div>
    </div>
  );
}
