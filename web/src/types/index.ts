export interface Job {
  id: string;
  fileName: string;
  status: "Pending" | "Running" | "Completed" | "Failed" | "Quarantined";
  createdAt: string;
  startedAt?: string;
  completedAt?: string;
  totalRecords: number;
  processedRecords: number;
  errorMessage?: string;
  epochSealId?: string;
  isQuarantined: boolean;
}

export interface JobSummary {
  jobId: string;
  totalRecords: number;
  positiveCount: number;
  negativeCount: number;
  neutralCount: number;
  complaintCount: number;
  praiseCount: number;
  questionCount: number;
  disappointmentCount: number;
  finalHash: string;
  chainValid: boolean;
}

export interface AnalysisResult {
  id: string;
  jobId: string;
  maskedUser: string;
  originalComment: string;
  sentiment: "Positive" | "Negative" | "Neutral";
  category?: string;
  score: number;
  prevHash: string;
  currentHash: string;
  hmacSignature: string;
  createdAt: string;
}

export interface ChainVerification {
  jobId: string;
  isValid: boolean;
  brokenAtIndex?: number;
  message: string;
  sealValid: boolean;
  sealSignature?: string;
  scannedRecordCount: number;
}

// ── Zero-Trust Tipleri ──────────────────────────────────────────

export interface EpochSeal {
  id: string;
  jobId: string;
  finalChainHash: string;
  recordCount: number;
  sealSignature: string;
  sealedAtUtc: string;
  lastVerificationResult?: boolean;
  lastVerifiedAtUtc?: string;
}

export interface AuditLog {
  id: string;
  jobId: string;
  verdict: "TrustVerified" | "BreachDetected" | "SealMismatch" | "AuditFaulted";
  brokenAtIndex?: number;
  expectedHash?: string;
  actualHash?: string;
  sealValid: boolean;
  scannedRecordCount: number;
  auditDurationMs: number;
  message: string;
  triggerSource: string;
  auditedAtUtc: string;
}

export interface QuarantineStatus {
  id: string;
  jobId: string;
  reason: "ChainBroken" | "SealTampered" | "ManualLock" | "RecordCountMismatch";
  isActive: boolean;
  quarantinedAtUtc: string;
  releasedAtUtc?: string;
  releasedBy?: string;
  description: string;
}

export interface IntegrityDashboard {
  totalJobs: number;
  verifiedJobs: number;
  quarantinedJobs: number;
  pendingAuditJobs: number;
  recentAudits: AuditLog[];
  activeQuarantines: QuarantineStatus[];
}
