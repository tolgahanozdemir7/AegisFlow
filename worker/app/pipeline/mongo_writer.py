"""
AegisFlow — MongoDB sonuç yazıcı.
HMAC-SHA256 tabanlı hash-chain ile veri bütünlüğü koruması.
"""

import uuid
from datetime import datetime, timezone
from pymongo import MongoClient
from app.config import MONGO_URI, MONGO_DB, GENESIS_HASH
from app.utils.crypto_utils import (
    build_canonical_payload,
    compute_chain_hash,
    compute_record_hmac_signature,
)


def _get_db():
    client = MongoClient(MONGO_URI)
    return client[MONGO_DB]


def write_results(job_id: str, rows: list[dict]) -> str:
    """
    Analiz sonuçlarını HMAC-SHA256 hash-chain ile MongoDB'ye yazar.
    Her kayıt hem chain hash'i hem de bağımsız HMAC imzası içerir.

    Returns: Son kaydın hash değeri (chain tail).
    """
    db = _get_db()
    prev_hash = GENESIS_HASH

    docs = []
    for row in rows:
        masked_user = row.get("masked_user", "anonymous")
        comment = row.get("original_comment", "")
        sentiment = row.get("sentiment", "Neutral")
        category = row.get("category", "Other")
        score = float(row.get("score", 0.0))

        # Kanonik payload oluştur (C# backend ile birebir uyumlu)
        canonical = build_canonical_payload(
            job_id, masked_user, comment, sentiment, category, score
        )

        # HMAC-SHA256 chain hash
        current_hash = compute_chain_hash(canonical, prev_hash)

        # Bağımsız kayıt HMAC imzası
        hmac_signature = compute_record_hmac_signature(
            job_id, masked_user, comment, sentiment, category, score
        )

        doc = {
            "_id": str(uuid.uuid4()),
            "jobId": job_id,
            "maskedUser": masked_user,
            "originalComment": comment,
            "sentiment": sentiment,
            "category": category,
            "score": score,
            "prevHash": prev_hash,
            "currentHash": current_hash,
            "hmacSignature": hmac_signature,
            "createdAt": datetime.now(timezone.utc),
        }
        docs.append(doc)
        prev_hash = current_hash

    if docs:
        db["analysis_results"].insert_many(docs)

    return prev_hash


def update_job_status(job_id: str, status: str, total: int = 0,
                      processed: int = 0, error: str | None = None):
    """Job durumunu güncelle."""
    db = _get_db()
    fields: dict = {"status": status}
    if status == "Running":
        fields["startedAt"] = datetime.now(timezone.utc)
    if status in ("Completed", "Failed"):
        fields["completedAt"] = datetime.now(timezone.utc)
    if total:
        fields["totalRecords"] = total
    if processed:
        fields["processedRecords"] = processed
    if error:
        fields["errorMessage"] = error

    db["analysis_jobs"].update_one({"_id": job_id}, {"$set": fields})
