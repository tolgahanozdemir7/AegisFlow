import os
from dotenv import load_dotenv

load_dotenv()

# ── MongoDB ──────────────────────────────────────────────────────
MONGO_URI = os.getenv("MONGO_URI", "")
MONGO_DB = os.getenv("MONGO_DB", "")

if not MONGO_URI:
    raise EnvironmentError("MONGO_URI environment variable is required.")
if not MONGO_DB:
    raise EnvironmentError("MONGO_DB environment variable is required.")

# ── Kriptografik Güvenlik ────────────────────────────────────────
HMAC_SECRET = os.getenv("HMAC_SECRET", "")
if not HMAC_SECRET or len(HMAC_SECRET) < 32:
    raise EnvironmentError(
        "HMAC_SECRET environment variable is required and must be at least 32 characters."
    )

EPOCH_SEAL_SALT = os.getenv("EPOCH_SEAL_SALT", HMAC_SECRET)

# ── Worker ───────────────────────────────────────────────────────
WORKER_PORT = int(os.getenv("WORKER_PORT", "8000"))
GENESIS_HASH = "GENESIS"

# ── Sentinel ─────────────────────────────────────────────────────
SENTINEL_CALLBACK_URL = os.getenv("SENTINEL_CALLBACK_URL", "")
EPOCH_SEAL_ENABLED = os.getenv("EPOCH_SEAL_ENABLED", "true").lower() == "true"

# ── PySpark ──────────────────────────────────────────────────────
SPARK_DRIVER_MEMORY = os.getenv("SPARK_DRIVER_MEMORY", "1g")
SPARK_SHUFFLE_PARTITIONS = os.getenv("SPARK_SHUFFLE_PARTITIONS", "4")
