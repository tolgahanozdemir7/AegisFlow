import type { EpochSeal } from "../types";

export default function EpochTimeline({ seal }: { seal: EpochSeal | null }) {
  if (!seal) {
    return (
      <div style={{
        padding: "16px", borderRadius: "14px",
        background: "rgba(107,114,128,0.04)", border: "1px solid rgba(107,114,128,0.1)",
        color: "#9ca3af", fontSize: "13px", textAlign: "center",
      }}>
        Epoch seal henüz oluşturulmadı.
      </div>
    );
  }

  const verified = seal.lastVerificationResult;

  return (
    <div style={{
      padding: "20px", borderRadius: "16px",
      background: "linear-gradient(135deg, rgba(14,165,233,0.04), rgba(20,184,166,0.03))",
      border: "1px solid rgba(14,165,233,0.12)",
    }}>
      <div style={{ display: "flex", alignItems: "center", gap: "10px", marginBottom: "16px" }}>
        <span style={{ fontSize: "22px" }}>🔐</span>
        <span style={{ fontWeight: 700, fontSize: "15px", color: "#0f172a" }}>Epoch Seal</span>
        {verified !== null && verified !== undefined && (
          <span style={{
            fontSize: "11px", fontWeight: 700, padding: "3px 10px", borderRadius: "9999px",
            color: verified ? "#16a34a" : "#dc2626",
            background: verified ? "rgba(22,163,74,0.08)" : "rgba(220,38,38,0.08)",
          }}>
            {verified ? "DOĞRULANDI" : "BOZUK"}
          </span>
        )}
      </div>

      <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: "12px", fontSize: "13px" }}>
        <div>
          <div style={{ color: "#9ca3af", fontSize: "11px", marginBottom: "4px" }}>İmza</div>
          <code style={{
            fontSize: "11px", background: "rgba(0,0,0,0.03)", padding: "4px 8px",
            borderRadius: "8px", wordBreak: "break-all", display: "block",
          }}>
            {seal.sealSignature.slice(0, 32)}...
          </code>
        </div>
        <div>
          <div style={{ color: "#9ca3af", fontSize: "11px", marginBottom: "4px" }}>Son Chain Hash</div>
          <code style={{
            fontSize: "11px", background: "rgba(0,0,0,0.03)", padding: "4px 8px",
            borderRadius: "8px", wordBreak: "break-all", display: "block",
          }}>
            {seal.finalChainHash.slice(0, 32)}...
          </code>
        </div>
        <div>
          <div style={{ color: "#9ca3af", fontSize: "11px", marginBottom: "4px" }}>Kayıt Sayısı</div>
          <div style={{ fontWeight: 600, color: "#0f172a" }}>{seal.recordCount.toLocaleString()}</div>
        </div>
        <div>
          <div style={{ color: "#9ca3af", fontSize: "11px", marginBottom: "4px" }}>Mühür Zamanı</div>
          <div style={{ fontWeight: 600, color: "#0f172a" }}>
            {new Date(seal.sealedAtUtc).toLocaleString()}
          </div>
        </div>
      </div>
    </div>
  );
}
