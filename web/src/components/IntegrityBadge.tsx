import type { AuditLog } from "../types";

const verdictConfig: Record<string, { color: string; bg: string; icon: string; label: string }> = {
  TrustVerified: { color: "#16a34a", bg: "rgba(22,163,74,0.08)", icon: "✅", label: "GÜVEN DOĞRULANDI" },
  BreachDetected: { color: "#dc2626", bg: "rgba(220,38,38,0.08)", icon: "🚨", label: "İHLAL TESPİT EDİLDİ" },
  SealMismatch: { color: "#ea580c", bg: "rgba(234,88,12,0.08)", icon: "⚠️", label: "SEAL UYUMSUZ" },
  AuditFaulted: { color: "#6b7280", bg: "rgba(107,114,128,0.08)", icon: "❌", label: "AUDIT HATASI" },
};

export default function IntegrityBadge({ verdict }: { verdict: AuditLog["verdict"] | string }) {
  const config = verdictConfig[verdict] || verdictConfig.AuditFaulted;

  return (
    <span
      style={{
        display: "inline-flex",
        alignItems: "center",
        gap: "6px",
        padding: "4px 12px",
        borderRadius: "9999px",
        fontSize: "12px",
        fontWeight: 700,
        letterSpacing: "0.02em",
        color: config.color,
        backgroundColor: config.bg,
        border: `1px solid ${config.color}20`,
      }}
    >
      <span>{config.icon}</span>
      <span>{config.label}</span>
    </span>
  );
}
