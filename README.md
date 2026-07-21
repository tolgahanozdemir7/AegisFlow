# 🛡️ AegisFlow: Zero-Trust AI Pipeline

AegisFlow is an enterprise-grade, cryptographically secured data processing pipeline. Built on the principles of **Zero-Trust Architecture**, it ensures that data integrity is constantly verified, immutable, and protected against unauthorized modifications throughout its entire lifecycle.

By combining the power of **Apache PySpark**, **ASP.NET Core**, **MongoDB**, and **React**, AegisFlow offers not just high-performance data processing, but an impenetrable fortress for your data integrity.

---

## 🌟 Killer Features

### 1. Sentinel Audit Engine (Continuous Integrity Verification)
AegisFlow doesn't just trust the database. The background `SentinelAuditService` constantly validates the cryptographic Hash-Chain of the processed data.
- **TrustVerified:** The chain is intact and data is mathematically proven to be unmodified.
- **BreachDetected:** If any data point (e.g., a score or text) is altered directly in the database, the Sentinel immediately detects the exact point of failure.
- **SealMismatch:** Detects if attackers attempt to manipulate the chain by appending or deleting records.

### 2. Auto-Quarantine Protocol
Detection is only the first step. When the Sentinel detects a breach, the **Quarantine Protocol** is instantly triggered:
- The compromised job is locked down automatically.
- Read access and report generation (PDFs) are immediately blocked.
- Administrators are alerted via the Zero-Trust Dashboard and must manually investigate and "Release" the quarantine.

### 3. Epoch Seal (Batch-Level Cryptographic Checkpoint)
After a PySpark batch completes processing, an `EpochSeal` is stamped across the entire dataset using an `HMAC-SHA256` signature. This ensures that the entirety of the batch remains untouched and verifiable forever.

### 4. PII Redaction & Deep Obfuscation
The PySpark worker node automatically scrubs Personally Identifiable Information (PII) such as emails, phone numbers, and identity numbers using RegEx before the data ever reaches the database, ensuring compliance and privacy.

---

## 🏗️ Architecture Stack

- **Backend:** ASP.NET Core 8.0, C#
- **Data Processing (Worker):** Python 3.10, Apache PySpark
- **Database:** MongoDB 7
- **Frontend / Dashboard:** React, TypeScript, Vite, TailwindCSS
- **DevSecOps:** Docker, Docker Compose

---

## 🚀 Getting Started

### Prerequisites
- [Docker](https://www.docker.com/) and [Docker Compose](https://docs.docker.com/compose/) installed on your machine.

### Installation & Run

1. **Clone the repository:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/aegisflow.git
   cd aegisflow
