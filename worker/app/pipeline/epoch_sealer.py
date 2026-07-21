"""
AegisFlow — Epoch Seal modülü.
Batch analiz sonunda kriptografik mühür oluşturur ve MongoDB'ye yazar.
"""

import uuid
from datetime import datetime, timezone
from pymongo import MongoClient
from app.config import MONGO_URI, MONGO_DB, EPOCH_SEAL_ENABLED
from app.utils.crypto_utils import compute_epoch_seal_signature


def _get_db():
    client = MongoClient(MONGO_URI)
    return client[MONGO_DB]


def forge_epoch_seal(job_id: str, final_hash: str, record_count: int) -> dict | None:
    """
    Batch analiz tamamlandığında epoch seal oluştur ve kaydet.
    Seal = HMAC-SHA256(finalHash | jobId | sealedAt | recordCount)
    """
    if not EPOCH_SEAL_ENABLED:
        return None

    db = _get_db()
    sealed_at = datetime.now(timezone.utc)
    sealed_at_iso = sealed_at.isoformat()

    seal_signature = compute_epoch_seal_signature(
        final_hash, job_id, sealed_at_iso, record_count
    )

    seal_doc = {
        "_id": str(uuid.uuid4()),
        "jobId": job_id,
        "finalChainHash": final_hash,
        "recordCount": record_count,
        "sealSignature": seal_signature,
        "sealedAtUtc": sealed_at,
        "lastVerificationResult": None,
        "lastVerifiedAtUtc": None,
    }

    db["epoch_seals"].insert_one(seal_doc)

    # Job'a seal referansını ekle
    db["analysis_jobs"].update_one(
        {"_id": job_id},
        {"$set": {"epochSealId": seal_doc["_id"]}}
    )

    return seal_doc
