"""
AegisFlow — Kriptografik yardımcı modül.
HMAC-SHA256 hash hesaplama, epoch seal imza oluşturma ve doğrulama.
"""

import hashlib
import hmac
from app.config import HMAC_SECRET, EPOCH_SEAL_SALT


def compute_hmac_hash(payload: str) -> str:
    """
    HMAC-SHA256 ile hash hesapla.
    Düz SHA256'dan yükseltildi — tüm hash'ler secret key ile imzalı.
    """
    key = HMAC_SECRET.encode("utf-8")
    msg = payload.encode("utf-8")
    return hmac.new(key, msg, hashlib.sha256).hexdigest()


def build_canonical_payload(
    job_id: str, masked_user: str, comment: str,
    sentiment: str, category: str, score: float
) -> str:
    """
    Kanonik veri formatı — C# backend ile birebir uyumlu olmalıdır.
    """
    return (
        f"jobId={job_id}|maskedUser={masked_user}|comment={comment}"
        f"|sentiment={sentiment}|category={category}|score={score:.4f}"
    )


def compute_chain_hash(canonical: str, prev_hash: str) -> str:
    """Hash-chain'deki bir halkanın HMAC hash'ini hesapla."""
    return compute_hmac_hash(canonical + "|" + prev_hash)


def compute_epoch_seal_signature(
    final_hash: str, job_id: str,
    sealed_at_iso: str, record_count: int
) -> str:
    """
    Epoch seal imzası hesapla.
    Format: HMAC-SHA256(finalHash|jobId|sealedAtIso|recordCount)
    C# EpochSealService ile birebir uyumlu.
    """
    payload = f"{final_hash}|{job_id}|{sealed_at_iso}|{record_count}"
    key = EPOCH_SEAL_SALT.encode("utf-8")
    msg = payload.encode("utf-8")
    return hmac.new(key, msg, hashlib.sha256).hexdigest()


def compute_record_hmac_signature(
    job_id: str, masked_user: str, comment: str,
    sentiment: str, category: str, score: float
) -> str:
    """
    Her kayıt için bağımsız HMAC imzası.
    Hash-chain'den ayrı olarak kayıt seviyesinde bütünlük kanıtı.
    """
    payload = build_canonical_payload(
        job_id, masked_user, comment, sentiment, category, score
    )
    return compute_hmac_hash(payload)
