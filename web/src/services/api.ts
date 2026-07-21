import axios from "axios";
import type {
  Job, JobSummary, AnalysisResult, ChainVerification,
  IntegrityDashboard, AuditLog, EpochSeal, QuarantineStatus,
} from "../types";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:5000",
});

const getDemoUser = (): string =>
  (localStorage.getItem("AF_user") || "demo").trim() || "demo";

api.interceptors.request.use((config) => {
  config.headers = config.headers ?? {};
  (config.headers as Record<string, string>)["X-Demo-User"] = getDemoUser();
  return config;
});

// ── Job & Analiz API ────────────────────────────────────────────

export const uploadFile = async (file: File): Promise<Job> => {
  const form = new FormData();
  form.append("file", file);
  const { data } = await api.post<Job>("/api/uploads", form);
  return data;
};

export const getJobs = async (): Promise<Job[]> => {
  const { data } = await api.get<Job[]>("/api/jobs");
  return data;
};

export const getJob = async (id: string): Promise<Job> => {
  const { data } = await api.get<Job>(`/api/jobs/${id}`);
  return data;
};

export const getJobSummary = async (id: string): Promise<JobSummary> => {
  const { data } = await api.get<JobSummary>(`/api/jobs/${id}/summary`);
  return data;
};

export const getResults = async (id: string): Promise<AnalysisResult[]> => {
  const { data } = await api.get<AnalysisResult[]>(`/api/jobs/${id}/results`);
  return data;
};

export const getTopComments = async (id: string): Promise<AnalysisResult[]> => {
  const { data } = await api.get<AnalysisResult[]>(`/api/jobs/${id}/top-comments`);
  return data;
};

export const verifyChain = async (id: string): Promise<ChainVerification> => {
  const { data } = await api.get<ChainVerification>(`/api/jobs/${id}/verify-chain`);
  return data;
};

export const getReportUrl = (id: string): string =>
  `${api.defaults.baseURL}/api/jobs/${id}/report?user=${encodeURIComponent(getDemoUser())}`;

// ── Zero-Trust Integrity API ────────────────────────────────────

export const getIntegrityDashboard = async (): Promise<IntegrityDashboard> => {
  const { data } = await api.get<IntegrityDashboard>("/api/integrity/dashboard");
  return data;
};

export const getEpochSeal = async (jobId: string): Promise<EpochSeal> => {
  const { data } = await api.get<EpochSeal>(`/api/integrity/seal/${jobId}`);
  return data;
};

export const getQuarantineStatus = async (jobId: string): Promise<QuarantineStatus | null> => {
  const { data } = await api.get(`/api/integrity/quarantine/${jobId}`);
  return data.isQuarantined === false ? null : data;
};

export const releaseQuarantine = async (jobId: string, user: string = "admin"): Promise<void> => {
  await api.post(`/api/integrity/quarantine/${jobId}/release?user=${encodeURIComponent(user)}`);
};

// ── Audit API ───────────────────────────────────────────────────

export const getAuditLogs = async (jobId?: string): Promise<AuditLog[]> => {
  const params = jobId ? `?jobId=${jobId}` : "";
  const { data } = await api.get<AuditLog[]>(`/api/audit/logs${params}`);
  return data;
};

export const triggerAudit = async (jobId: string): Promise<AuditLog> => {
  const { data } = await api.post<AuditLog>(`/api/audit/trigger/${jobId}`);
  return data;
};
