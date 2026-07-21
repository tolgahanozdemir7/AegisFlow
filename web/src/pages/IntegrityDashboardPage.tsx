import { useEffect, useState } from "react";
import { getIntegrityDashboard, triggerAudit } from "../services/api";
import type { IntegrityDashboard } from "../types";
import IntegrityBadge from "../components/IntegrityBadge";
import AuditLogTable from "../components/AuditLogTable";
import { useI18n } from "../i18n/I18nProvider";

export default function IntegrityDashboardPage() {
  const { t } = useI18n();
  const [dashboard, setDashboard] = useState<IntegrityDashboard | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchDashboard = async () => {
    try {
      setLoading(true);
      const data = await getIntegrityDashboard();
      setDashboard(data);
      setError(null);
    } catch {
      setError("Dashboard verileri yüklenemedi.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchDashboard();
    const interval = setInterval(fetchDashboard, 30000);
    return () => clearInterval(interval);
  }, []);

  if (loading && !dashboard) {
    return (
      <div className="max-w-6xl mx-auto px-6 py-16 text-center text-slate-500">
        Zero-Trust Dashboard yükleniyor...
      </div>
    );
  }

  if (error) {
    return (
      <div className="max-w-6xl mx-auto px-6 py-16 text-center text-red-500">{error}</div>
    );
  }

  if (!dashboard) return null;

  const metrics = [
    {
      label: "Toplam Job", value: dashboard.totalJobs,
      icon: "📊", gradient: "linear-gradient(135deg, rgba(14,165,233,0.08), rgba(14,165,233,0.02))",
      border: "rgba(14,165,233,0.15)", color: "#0284c7",
    },
    {
      label: "Doğrulanmış", value: dashboard.verifiedJobs,
      icon: "✅", gradient: "linear-gradient(135deg, rgba(22,163,74,0.08), rgba(22,163,74,0.02))",
      border: "rgba(22,163,74,0.15)", color: "#16a34a",
    },
    {
      label: "Karantinada", value: dashboard.quarantinedJobs,
      icon: "🔒", gradient: "linear-gradient(135deg, rgba(220,38,38,0.08), rgba(220,38,38,0.02))",
      border: "rgba(220,38,38,0.15)", color: "#dc2626",
    },
    {
      label: "Audit Bekliyor", value: dashboard.pendingAuditJobs,
      icon: "⏳", gradient: "linear-gradient(135deg, rgba(234,88,12,0.08), rgba(234,88,12,0.02))",
      border: "rgba(234,88,12,0.15)", color: "#ea580c",
    },
  ];

  return (
    <div className="max-w-6xl mx-auto px-6 py-10">
      {/* Header */}
      <div style={{ marginBottom: "32px" }}>
        <h1 style={{
          fontSize: "28px", fontWeight: 800, color: "#0f172a",
          display: "flex", alignItems: "center", gap: "12px",
        }}>
          <span style={{
            width: "44px", height: "44px", borderRadius: "14px",
            background: "linear-gradient(135deg, rgba(14,165,233,0.95), rgba(20,184,166,0.85))",
            display: "flex", alignItems: "center", justifyContent: "center",
            fontSize: "22px", boxShadow: "0 8px 20px rgba(14,165,233,0.2)",
          }}>
            🛡️
          </span>
          Zero-Trust Integrity Dashboard
        </h1>
        <p style={{ color: "#64748b", fontSize: "14px", marginTop: "8px" }}>
          Veri bütünlüğü durumu, audit kayıtları ve karantina yönetimi
        </p>
      </div>

      {/* Metrics Grid */}
      <div style={{
        display: "grid", gridTemplateColumns: "repeat(4, 1fr)", gap: "16px",
        marginBottom: "32px",
      }}>
        {metrics.map(m => (
          <div key={m.label} style={{
            padding: "20px", borderRadius: "16px",
            background: m.gradient, border: `1px solid ${m.border}`,
            transition: "transform 0.2s, box-shadow 0.2s",
          }}
            onMouseOver={(e) => {
              e.currentTarget.style.transform = "translateY(-2px)";
              e.currentTarget.style.boxShadow = "0 8px 24px rgba(0,0,0,0.06)";
            }}
            onMouseOut={(e) => {
              e.currentTarget.style.transform = "translateY(0)";
              e.currentTarget.style.boxShadow = "none";
            }}
          >
            <div style={{ display: "flex", alignItems: "center", gap: "8px", marginBottom: "8px" }}>
              <span style={{ fontSize: "20px" }}>{m.icon}</span>
              <span style={{ fontSize: "12px", color: "#64748b", fontWeight: 600 }}>{m.label}</span>
            </div>
            <div style={{ fontSize: "32px", fontWeight: 800, color: m.color }}>
              {m.value}
            </div>
          </div>
        ))}
      </div>

      {/* Active Quarantines */}
      {dashboard.activeQuarantines.length > 0 && (
        <div style={{
          marginBottom: "32px", padding: "20px", borderRadius: "16px",
          background: "linear-gradient(135deg, rgba(220,38,38,0.04), rgba(234,88,12,0.02))",
          border: "1px solid rgba(220,38,38,0.12)",
        }}>
          <h2 style={{
            fontSize: "17px", fontWeight: 700, color: "#dc2626",
            display: "flex", alignItems: "center", gap: "8px", marginBottom: "16px",
          }}>
            🚨 Aktif Karantinalar ({dashboard.activeQuarantines.length})
          </h2>
          {dashboard.activeQuarantines.map(q => (
            <div key={q.id} style={{
              padding: "12px 16px", borderRadius: "12px",
              background: "rgba(220,38,38,0.04)", marginBottom: "8px",
              display: "flex", justifyContent: "space-between", alignItems: "center",
            }}>
              <div>
                <code style={{ fontSize: "12px", fontWeight: 600 }}>{q.jobId.slice(0, 12)}...</code>
                <span style={{ marginLeft: "12px", fontSize: "12px", color: "#6b7280" }}>
                  {q.reason} · {new Date(q.quarantinedAtUtc).toLocaleString()}
                </span>
              </div>
              <IntegrityBadge verdict="BreachDetected" />
            </div>
          ))}
        </div>
      )}

      {/* Recent Audits */}
      <div style={{
        padding: "24px", borderRadius: "16px",
        background: "rgba(255,255,255,0.7)", border: "1px solid rgba(0,0,0,0.06)",
        backdropFilter: "blur(8px)",
      }}>
        <div style={{
          display: "flex", justifyContent: "space-between", alignItems: "center",
          marginBottom: "16px",
        }}>
          <h2 style={{ fontSize: "17px", fontWeight: 700, color: "#0f172a" }}>
            📋 Son Audit Kayıtları
          </h2>
          <button
            onClick={fetchDashboard}
            style={{
              padding: "6px 14px", borderRadius: "10px", fontSize: "12px",
              fontWeight: 600, border: "1px solid rgba(14,165,233,0.2)",
              background: "rgba(14,165,233,0.06)", color: "#0284c7",
              cursor: "pointer", transition: "all 0.2s",
            }}
            onMouseOver={(e) => (e.currentTarget.style.background = "rgba(14,165,233,0.12)")}
            onMouseOut={(e) => (e.currentTarget.style.background = "rgba(14,165,233,0.06)")}
          >
            🔄 Yenile
          </button>
        </div>
        <AuditLogTable logs={dashboard.recentAudits} />
      </div>
    </div>
  );
}
