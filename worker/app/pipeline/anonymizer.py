"""
AegisFlow — Veri anonimleştirme modülü.
HMAC-SHA256 tabanlı deterministik maskeleme + genişletilmiş PII tespiti.
"""

import hashlib
import hmac
import re
import base64
from app.config import HMAC_SECRET

# ── Maskeleme hedef alanları ─────────────────────────────────────
_IDENTITY_FIELDS = ["user_name", "email", "user_id", "phone", "name", "username", "ip_address"]

# ── PII regex desenleri ──────────────────────────────────────────
_EMAIL_PATTERN = re.compile(r"[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+")
_PHONE_PATTERN = re.compile(r"\+?\d[\d\-\s()]{8,}\d")
_TC_KIMLIK_PATTERN = re.compile(r"\b\d{11}\b")


def mask_value(value: str) -> str:
    """
    HMAC-SHA256 ile deterministik maskeleme.
    Aynı girdi her zaman aynı çıktıyı üretir (analiz tutarlılığı için).
    """
    if not value:
        return ""
    key = HMAC_SECRET.encode("utf-8")
    msg = value.strip().lower().encode("utf-8")
    digest = hmac.new(key, msg, hashlib.sha256).digest()
    return base64.urlsafe_b64encode(digest).decode("utf-8").rstrip("=")


def anonymize_row(row: dict) -> dict:
    """Satırdaki tüm kimlik alanlarını maskele."""
    result = dict(row)
    for field in _IDENTITY_FIELDS:
        if field in result and result[field]:
            result[field] = mask_value(str(result[field]))
    return result


def get_masked_user(row: dict) -> str:
    """Kullanıcı kimliğini maskelenmiş formatta getir."""
    for field in ["user_name", "username", "email", "user_id", "name"]:
        if field in row and row[field]:
            return mask_value(str(row[field]))
    return "anonymous"


def scrub_pii_from_text(text: str) -> str:
    """
    Serbest metin içindeki PII verilerini tespit et ve maskele.
    E-posta adresleri, telefon numaraları, TC kimlik numaraları.
    """
    if not text:
        return text

    # E-posta adreslerini maskele
    text = _EMAIL_PATTERN.sub("[EMAIL_REDACTED]", text)

    # Telefon numaralarını maskele
    text = _PHONE_PATTERN.sub("[PHONE_REDACTED]", text)

    # TC Kimlik numaralarını maskele (11 haneli sayılar)
    text = _TC_KIMLIK_PATTERN.sub("[ID_REDACTED]", text)

    return text
